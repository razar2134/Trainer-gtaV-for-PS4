namespace trainer1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtIP = new System.Windows.Forms.TextBox();
            this.cmbVersion = new System.Windows.Forms.ComboBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.chkMunicion = new System.Windows.Forms.CheckBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.chkSinPolicia = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbLugares = new System.Windows.Forms.ComboBox();
            this.chkVidaInfinita = new System.Windows.Forms.CheckBox();
            this.chkChaleco = new System.Windows.Forms.CheckBox();
            this.chkSuperSalto = new System.Windows.Forms.CheckBox();
            this.chkVolar = new System.Windows.Forms.CheckBox();
            this.btnSnacks = new System.Windows.Forms.Button();
            this.btnDinero = new System.Windows.Forms.Button();
            this.btnTeletransportar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(6, 22);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(155, 20);
            this.txtIP.TabIndex = 0;
            this.txtIP.Text = "192.168.x.x";
            // 
            // cmbVersion
            // 
            this.cmbVersion.FormattingEnabled = true;
            this.cmbVersion.Location = new System.Drawing.Point(6, 43);
            this.cmbVersion.Name = "cmbVersion";
            this.cmbVersion.Size = new System.Drawing.Size(121, 21);
            this.cmbVersion.TabIndex = 1;
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(167, 22);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(75, 23);
            this.btnConectar.TabIndex = 2;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // chkMunicion
            // 
            this.chkMunicion.AutoSize = true;
            this.chkMunicion.Location = new System.Drawing.Point(172, 106);
            this.chkMunicion.Name = "chkMunicion";
            this.chkMunicion.Size = new System.Drawing.Size(82, 17);
            this.chkMunicion.TabIndex = 3;
            this.chkMunicion.Text = "inf municion";
            this.chkMunicion.UseVisualStyleBackColor = true;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(153, 48);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(101, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "PS4: No conectado";
            this.lblEstado.Click += new System.EventHandler(this.lblEstado_Click);
            // 
            // chkSinPolicia
            // 
            this.chkSinPolicia.AutoSize = true;
            this.chkSinPolicia.Location = new System.Drawing.Point(172, 129);
            this.chkSinPolicia.Name = "chkSinPolicia";
            this.chkSinPolicia.Size = new System.Drawing.Size(77, 17);
            this.chkSinPolicia.TabIndex = 5;
            this.chkSinPolicia.Text = "sin policias";
            this.chkSinPolicia.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnConectar);
            this.groupBox1.Controls.Add(this.txtIP);
            this.groupBox1.Controls.Add(this.lblEstado);
            this.groupBox1.Controls.Add(this.cmbVersion);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(260, 70);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "connect to ps4";
            // 
            // cmbLugares
            // 
            this.cmbLugares.FormattingEnabled = true;
            this.cmbLugares.Location = new System.Drawing.Point(18, 102);
            this.cmbLugares.Name = "cmbLugares";
            this.cmbLugares.Size = new System.Drawing.Size(121, 21);
            this.cmbLugares.TabIndex = 7;
            // 
            // chkVidaInfinita
            // 
            this.chkVidaInfinita.AutoSize = true;
            this.chkVidaInfinita.Location = new System.Drawing.Point(172, 152);
            this.chkVidaInfinita.Name = "chkVidaInfinita";
            this.chkVidaInfinita.Size = new System.Drawing.Size(60, 17);
            this.chkVidaInfinita.TabIndex = 8;
            this.chkVidaInfinita.Text = "vida inf";
            this.chkVidaInfinita.UseVisualStyleBackColor = true;
            // 
            // chkChaleco
            // 
            this.chkChaleco.AutoSize = true;
            this.chkChaleco.Location = new System.Drawing.Point(172, 175);
            this.chkChaleco.Name = "chkChaleco";
            this.chkChaleco.Size = new System.Drawing.Size(78, 17);
            this.chkChaleco.TabIndex = 9;
            this.chkChaleco.Text = "chaleco inf";
            this.chkChaleco.UseVisualStyleBackColor = true;
            // 
            // chkSuperSalto
            // 
            this.chkSuperSalto.AutoSize = true;
            this.chkSuperSalto.Location = new System.Drawing.Point(172, 199);
            this.chkSuperSalto.Name = "chkSuperSalto";
            this.chkSuperSalto.Size = new System.Drawing.Size(77, 17);
            this.chkSuperSalto.TabIndex = 10;
            this.chkSuperSalto.Text = "super salto";
            this.chkSuperSalto.UseVisualStyleBackColor = true;
            // 
            // chkVolar
            // 
            this.chkVolar.AutoSize = true;
            this.chkVolar.Location = new System.Drawing.Point(172, 223);
            this.chkVolar.Name = "chkVolar";
            this.chkVolar.Size = new System.Drawing.Size(49, 17);
            this.chkVolar.TabIndex = 11;
            this.chkVolar.Text = "volar";
            this.chkVolar.UseVisualStyleBackColor = true;
            // 
            // btnSnacks
            // 
            this.btnSnacks.Location = new System.Drawing.Point(18, 146);
            this.btnSnacks.Name = "btnSnacks";
            this.btnSnacks.Size = new System.Drawing.Size(115, 23);
            this.btnSnacks.TabIndex = 12;
            this.btnSnacks.Text = "llenar snacks";
            this.btnSnacks.UseVisualStyleBackColor = true;
            // 
            // btnDinero
            // 
            this.btnDinero.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDinero.Location = new System.Drawing.Point(18, 175);
            this.btnDinero.Name = "btnDinero";
            this.btnDinero.Size = new System.Drawing.Size(115, 23);
            this.btnDinero.TabIndex = 13;
            this.btnDinero.Text = "añadir $10M";
            this.btnDinero.UseVisualStyleBackColor = true;
            // 
            // btnTeletransportar
            // 
            this.btnTeletransportar.Location = new System.Drawing.Point(18, 204);
            this.btnTeletransportar.Name = "btnTeletransportar";
            this.btnTeletransportar.Size = new System.Drawing.Size(115, 23);
            this.btnTeletransportar.TabIndex = 14;
            this.btnTeletransportar.Text = "teleport";
            this.btnTeletransportar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(282, 250);
            this.Controls.Add(this.btnTeletransportar);
            this.Controls.Add(this.btnDinero);
            this.Controls.Add(this.btnSnacks);
            this.Controls.Add(this.chkVolar);
            this.Controls.Add(this.chkSuperSalto);
            this.Controls.Add(this.chkChaleco);
            this.Controls.Add(this.chkVidaInfinita);
            this.Controls.Add(this.cmbLugares);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkSinPolicia);
            this.Controls.Add(this.chkMunicion);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "gtaV trainer for ps4";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.ComboBox cmbVersion;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.CheckBox chkMunicion;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.CheckBox chkSinPolicia;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cmbLugares;
        private System.Windows.Forms.CheckBox chkVidaInfinita;
        private System.Windows.Forms.CheckBox chkChaleco;
        private System.Windows.Forms.CheckBox chkSuperSalto;
        private System.Windows.Forms.CheckBox chkVolar;
        private System.Windows.Forms.Button btnSnacks;
        private System.Windows.Forms.Button btnDinero;
        private System.Windows.Forms.Button btnTeletransportar;
    }
}

