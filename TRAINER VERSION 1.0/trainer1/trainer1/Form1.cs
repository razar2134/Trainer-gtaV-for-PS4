using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using libdebug;

namespace trainer1
{
    public partial class Form1 : Form
    {
        string versionActual = "1.0.0";
        string githubUsuario = "razar2134";
        string githubRepo = "Trainer-gtaV-for-PS4";

        PS4DBG ps4;
        int gamePid = 0;
        ulong baseAddress = 0;

        Dictionary<string, Dictionary<string, ModPatch>> perfilesOffsets = new Dictionary<string, Dictionary<string, ModPatch>>()
        {
            {
                "CUSA00419_01.57", new Dictionary<string, ModPatch>()
                {
                    { "Municion", new ModPatch(0x0000000, "83E90090", "41894F1C") },
                    { "SinPolicia", new ModPatch(0x0000000, "909090909090", "898368080000") },
                    { "VidaInfinita", new ModPatch(0x0000000, "9090909090909090", "C5FA118380020000") },
                    { "Chaleco", new ModPatch(0x0000000, "9090909090909090", "C5FA1183B4140000") },
                    { "SuperSalto", new ModPatch(0x0000000, "818B1802000000400000", "898B18020000") },
                    { "Volar", new ModPatch(0x0000000, "9090909090", "C5FA114358") }
                }
            },
            {
                "CUSA00419_01.56", new Dictionary<string, ModPatch>()
                {
                    { "Municion", new ModPatch(0x0000000, "83E90090", "41894F1C") },
                    { "SinPolicia", new ModPatch(0x0000000, "909090909090", "898368080000") },
                    { "VidaInfinita", new ModPatch(0x0000000, "9090909090909090", "C5FA118380020000") },
                    { "Chaleco", new ModPatch(0x0000000, "9090909090909090", "C5FA1183B4140000") },
                    { "SuperSalto", new ModPatch(0x0000000, "818B1802000000400000", "898B18020000") },
                    { "Volar", new ModPatch(0x0000000, "9090909090", "C5FA114358") }
                }
            }
        };

        Dictionary<string, float[]> ubicaciones = new Dictionary<string, float[]>()
        {
            { "Aeropuerto LS", new float[] { -1336.0f, -3044.0f, 13.9f } },
            { "Monte Chiliad", new float[] { 501.8f, 5604.5f, 797.9f } },
            { "Torre Maze Bank", new float[] { -75.0f, -818.0f, 326.2f } },
            { "Base Militar", new float[] { -2047.0f, 3132.0f, 32.8f } }
        };

        Dictionary<string, ModPatch> perfilActivo = null;

        public Form1()
        {
            InitializeComponent();
            lblEstado.Text = "PS4: No conectado";
            lblEstado.ForeColor = Color.Red;

            var versiones = perfilesOffsets.Keys
                .Select(k => k.Replace("CUSA00419_", ""))
                .OrderByDescending(v => v)
                .ToArray();

            cmbVersion.Items.Clear();
            cmbVersion.Items.AddRange(versiones);
            if (cmbVersion.Items.Count > 0)
                cmbVersion.SelectedIndex = 0;

            cmbLugares.Items.Clear();
            cmbLugares.Items.AddRange(ubicaciones.Keys.ToArray());
            if (cmbLugares.Items.Count > 0)
                cmbLugares.SelectedIndex = 0;

            VerificarActualizaciones();
        }

        private void VerificarActualizaciones()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "GTA5-PS4-Trainer-Updater");

                    string apiUrl = string.Format("https://api.github.com/repos/{0}/{1}/releases/latest", githubUsuario, githubRepo);
                    string jsonRespuesta = client.DownloadString(apiUrl);

                    Match matchTag = Regex.Match(jsonRespuesta, @"""tag_name""\s*:\s*""v?([^""]+)""");
                    if (!matchTag.Success) return;

                    string ultimaVersion = matchTag.Groups[1].Value;

                    if (ultimaVersion != versionActual)
                    {
                        DialogResult respuesta = MessageBox.Show(
                            string.Format("Hay una nueva versión disponible (v{0}).\n¿Deseas actualizar automáticamente ahora?", ultimaVersion),
                            "Actualización disponible",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information
                        );

                        if (respuesta == DialogResult.Yes)
                        {
                            string urlDescarga = string.Format(
                                "https://github.com/{0}/{1}/releases/latest/download/trainer1.exe",
                                githubUsuario, githubRepo
                            );

                            AplicarActualizacion(client, urlDescarga);
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void AplicarActualizacion(WebClient client, string urlDescarga)
        {
            string exeActual = Application.ExecutablePath;
            string exeNuevo = exeActual + ".new";

            client.DownloadFile(urlDescarga, exeNuevo);

            string comando = string.Format(
                "/C timeout /t 1 /nobreak > NUL && move /Y \"{0}\" \"{1}\" && start \"\" \"{1}\"",
                exeNuevo, exeActual
            );

            ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", comando);
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            psi.CreateNoWindow = true;
            System.Diagnostics.Process.Start(psi);

            Application.Exit();
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                ps4 = new PS4DBG(txtIP.Text.Trim());
                ps4.Connect();

                if (ps4.IsConnected)
                {
                    lblEstado.Text = "PS4: Conectado";
                    lblEstado.ForeColor = Color.Green;
                }
                else
                {
                    lblEstado.Text = "PS4: No conectado";
                    lblEstado.ForeColor = Color.Red;
                }

                var game = ps4.GetProcessList().FindProcess("eboot.bin");
                if (game == null)
                {
                    MessageBox.Show("Abre GTA V antes de conectar.");
                    return;
                }

                gamePid = game.pid;

                var maps = ps4.GetProcessMaps(gamePid);
                foreach (var entry in maps.entries)
                {
                    if (entry.name == "executable" || entry.prot == 5)
                    {
                        baseAddress = entry.start;
                        break;
                    }
                }

                string titleId = ps4.GetProcessInfo(gamePid).titleid;
                string clavePerfil = string.Format("{0}_{1}", titleId, cmbVersion.Text);

                if (perfilesOffsets.ContainsKey(clavePerfil))
                {
                    perfilActivo = perfilesOffsets[clavePerfil];
                    ps4.Notify(222, string.Format("GTA V ({0}) listo!", clavePerfil));
                }
                else
                {
                    ps4.Notify(222, "Version nueva: iniciando escaneo AOB...");
                    CargarOffsetsPorAOB();
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "PS4: No conectado";
                lblEstado.ForeColor = Color.Red;
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private ulong GetPointerAddress(ulong baseAddr, params ulong[] offsets)
        {
            ulong addr = baseAddr;
            foreach (ulong offset in offsets)
            {
                byte[] buffer = ps4.ReadMemory(gamePid, addr, 8);
                addr = BitConverter.ToUInt64(buffer, 0) + offset;
            }
            return addr;
        }

        private void AplicarMod(string nombreMod, bool activar)
        {
            if (ps4 == null || !ps4.IsConnected || perfilActivo == null) return;
            if (!perfilActivo.ContainsKey(nombreMod)) return;

            ModPatch mod = perfilActivo[nombreMod];
            if (mod.Offset == 0) return;

            byte[] bytesAEscribir = activar ? mod.OnBytes : mod.OffBytes;
            ps4.WriteMemory(gamePid, baseAddress + mod.Offset, bytesAEscribir);
        }

        private void chkMunicion_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("Municion", chkMunicion.Checked);
        }

        private void chkSinPolicia_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("SinPolicia", chkSinPolicia.Checked);
        }

        private void chkVidaInfinita_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("VidaInfinita", chkVidaInfinita.Checked);
        }

        private void chkChaleco_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("Chaleco", chkChaleco.Checked);
        }

        private void chkSuperSalto_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("SuperSalto", chkSuperSalto.Checked);
        }

        private void chkVolar_CheckedChanged(object sender, EventArgs e)
        {
            AplicarMod("Volar", chkVolar.Checked);
        }

        private void btnSnacks_Click(object sender, EventArgs e)
        {
            if (ps4 == null || !ps4.IsConnected) return;

            ulong offsetSnacksBase = 0x0000000;
            if (offsetSnacksBase == 0) return;

            byte[] maxSnacks = BitConverter.GetBytes(99);
            for (ulong i = 0; i < 4; i++)
            {
                ps4.WriteMemory(gamePid, baseAddress + offsetSnacksBase + (i * 4), maxSnacks);
            }
            ps4.Notify(222, "Snacks al maximo!");
        }

        private void btnDinero_Click(object sender, EventArgs e)
        {
            if (ps4 == null || !ps4.IsConnected) return;

            ulong offsetDinero = 0x0000000;
            if (offsetDinero == 0) return;

            byte[] dineroActualBytes = ps4.ReadMemory(gamePid, baseAddress + offsetDinero, 4);
            int dineroActual = BitConverter.ToInt32(dineroActualBytes, 0);
            int nuevoDinero = dineroActual + 10000000;

            ps4.WriteMemory(gamePid, baseAddress + offsetDinero, BitConverter.GetBytes(nuevoDinero));
            ps4.Notify(222, "+$10,000,000 añadidos!");
        }

        private void btnTeletransportar_Click(object sender, EventArgs e)
        {
            if (ps4 == null || !ps4.IsConnected) return;
            if (!ubicaciones.ContainsKey(cmbLugares.Text)) return;

            ulong worldPtrOffset = 0x0000000;
            if (worldPtrOffset == 0) return;

            float[] coords = ubicaciones[cmbLugares.Text];
            ulong posXAddr = GetPointerAddress(baseAddress + worldPtrOffset, 0x8, 0x30, 0x50);

            ps4.WriteMemory(gamePid, posXAddr, BitConverter.GetBytes(coords[0]));
            ps4.WriteMemory(gamePid, posXAddr + 4, BitConverter.GetBytes(coords[1]));
            ps4.WriteMemory(gamePid, posXAddr + 8, BitConverter.GetBytes(coords[2]));

            ps4.Notify(222, "Teletransportado a " + cmbLugares.Text);
        }

        private void CargarOffsetsPorAOB()
        {
            perfilActivo = new Dictionary<string, ModPatch>();
        }

        private void lblEstado_Click(object sender, EventArgs e)
        {
        }
    }
}
