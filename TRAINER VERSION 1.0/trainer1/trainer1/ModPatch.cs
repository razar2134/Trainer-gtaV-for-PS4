using System;

namespace trainer1
{
    public class ModPatch
    {
        public ulong Offset { get; set; }
        public byte[] OnBytes { get; set; }
        public byte[] OffBytes { get; set; }

        public ModPatch(ulong offset, string onHex, string offHex)
        {
            Offset = offset;
            OnBytes = HexToBytes(onHex);
            OffBytes = HexToBytes(offHex);
        }

        private static byte[] HexToBytes(string hex)
        {
            hex = hex.Replace(" ", "");
            byte[] bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
    }
}
