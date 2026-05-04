using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace نظام_ادارة_مدرسة
{
    public class RoundedPanel : Panel
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 16;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = Theme.CardBorderColor;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int BorderThickness { get; set; } = 1;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool ShowShadow { get; set; } = true;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int ShadowDepth { get; set; } = 6;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color ShadowColor { get; set; } = Color.FromArgb(12, 0, 0, 0);

        public RoundedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int sDepth = ShowShadow ? ShadowDepth : 0;
            if (this.Width <= sDepth * 2 || this.Height <= sDepth * 2)
            {
                return;
            }

            Rectangle shadowRect = new Rectangle(0, 0, this.Width - sDepth - 1, this.Height - sDepth - 1);
            Rectangle rect = new Rectangle(0, 0, this.Width - sDepth - 1, this.Height - sDepth - 1);

            if (ShowShadow)
            {
                for (int i = 0; i < ShadowDepth; i++)
                {
                    Rectangle currentRect = new Rectangle(
                        i,
                        i + 1,
                        shadowRect.Width,
                        shadowRect.Height);

                    using GraphicsPath sPath = CreateRoundedPath(currentRect, Radius);
                    int alpha = ShadowColor.A / (ShadowDepth - i + 1);
                    using SolidBrush sBrush = new SolidBrush(Color.FromArgb(alpha, ShadowColor.R, ShadowColor.G, ShadowColor.B));
                    e.Graphics.FillPath(sBrush, sPath);
                }
            }

            using GraphicsPath path = CreateRoundedPath(rect, Radius);
            Color surfaceColor = this.BackColor == Color.Transparent ? Theme.SurfaceColor : this.BackColor;
            using SolidBrush brush = new SolidBrush(surfaceColor);
            e.Graphics.FillPath(brush, path);

            if (BorderThickness > 0)
            {
                using Pen pen = new Pen(BorderColor, BorderThickness);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int diameter = Math.Max(1, radius * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}



