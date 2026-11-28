using System.Drawing.Drawing2D;

namespace FlappyBird
{
    // Label sınıfından türeyen (kalıtım), yazıyı kenarlıklı çizen kontrol
    public class OutlineLabel : Label
    {
        private readonly Color _outlineColor; // Kenar rengi
        private readonly float _outlineWidth; // Kenar kalınlığı

        public OutlineLabel(Color outlineColor, float outlineWidth)
        {
            _outlineColor = outlineColor;
            _outlineWidth = outlineWidth;
            AutoSize = false;
            BackColor = Color.Transparent;
            DoubleBuffered = true;
        }

        // Label'ın kendi çizimini eziyoruz (override): önce kenarı, sonra içini çiziyoruz
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using StringFormat format = new StringFormat
            {
                Alignment = GetHorizontalAlignment(),
                LineAlignment = StringAlignment.Center
            };
            using GraphicsPath path = new GraphicsPath();
            float emSize = e.Graphics.DpiY * Font.SizeInPoints / 72f;
            path.AddString(Text, Font.FontFamily, (int)Font.Style, emSize, ClientRectangle, format);

            using Pen pen = new Pen(_outlineColor, _outlineWidth) { LineJoin = LineJoin.Round };
            using SolidBrush brush = new SolidBrush(ForeColor);
            e.Graphics.DrawPath(pen, path);
            e.Graphics.FillPath(brush, path);
        }

        private StringAlignment GetHorizontalAlignment()
        {
            return TextAlign switch
            {
                ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft
                    => StringAlignment.Near,
                ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight
                    => StringAlignment.Far,
                _ => StringAlignment.Center
            };
        }
    }
}