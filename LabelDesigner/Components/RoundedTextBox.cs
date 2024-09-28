using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Components
{
    public class RoundedTextBox : Panel
    {
        private TextBox textBox;

        public RoundedTextBox(IText itext, Size? size = null , int Scale = 1)
        {
            if (itext == null) { throw new ArgumentNullException("Text Component Null"); }
            this.DoubleBuffered = true;
            this.Padding = new Padding(30);
            this.Size = size ?? new Size(0, 0);
            this.MinimumSize = new Size(50, 25);
            this.BackColor = Color.White;
            this.ForeColor = Color.Black; 

            textBox = new TextBox
            {
                Text = itext.Text,
                BorderStyle = BorderStyle.None,
                Location = new Point(10, 4),
                Width = this.Width - 20,
                Height = this.Height - 20,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(20, this.Height - 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            };

            this.Controls.Add(textBox);
            textBox.Multiline = false;


            textBox.TextChanged += TextBox_TextChanged;
            Itext = itext;
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
       {
            this.Width = (int)(textBox.Text.Length * 4) < 40 ? 40 : (int)(textBox.Text.Length * 4) + 80;
            textBox.Width = this.Width - 20;
            Itext.Text = textBox.Text;
            Itext.UpdateSize();
            Parent?.Invalidate();
            Refresh();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using (GraphicsPath path = new GraphicsPath())
            {
                int cornerRadius = 2;
                path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90);
                path.AddArc(this.Width - cornerRadius, 0, cornerRadius, cornerRadius, 270, 90);
                path.AddArc(this.Width - cornerRadius, this.Height - cornerRadius, cornerRadius, cornerRadius, 0, 90);
                path.AddArc(0, this.Height - cornerRadius, cornerRadius, cornerRadius, 90, 90);
                path.CloseFigure();

                Region = new Region(path);

                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    g.FillPath(brush, path);
                }

                using (Pen pen = new Pen(Color.FromArgb(200, this.BackColor), 3))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        public new string Text
        {
            get => textBox.Text;
            set => textBox.Text = value;
        }

        public bool Multiline
        {
            get => textBox.Multiline;
            set => textBox.Multiline = value;
        }
        private IText Itext { get; }
    }
}
