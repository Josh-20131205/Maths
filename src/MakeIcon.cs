using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class MakeIcon {
    static void Main() {
        if (File.Exists("MathApp.ico")) return;
        int size = 256;
        using (Bitmap bmp = new Bitmap(size, size)) {
            using (Graphics g = Graphics.FromImage(bmp)) {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillEllipse(new SolidBrush(Color.FromArgb(255, 204, 0)), 8, 8, size - 16, size - 16);
                using (Pen p = new Pen(Color.FromArgb(255, 111, 97), 24)) {
                    p.StartCap = System.Drawing.Drawing2D.LineCap.Round; p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(p, size/2, 60, size/2, size - 60); g.DrawLine(p, 60, size/2, size - 60, size/2);
                }
            }
            MemoryStream ms = new MemoryStream(); bmp.Save(ms, ImageFormat.Png); byte[] pngBytes = ms.ToArray();
            using (FileStream fs = new FileStream("MathApp.ico", FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs)) {
                bw.Write((short)0); bw.Write((short)1); bw.Write((short)1); bw.Write((byte)0); bw.Write((byte)0); bw.Write((byte)0); bw.Write((byte)0); bw.Write((short)1); bw.Write((short)32); bw.Write(pngBytes.Length); bw.Write(22); bw.Write(pngBytes);
            }
        }
    }
}