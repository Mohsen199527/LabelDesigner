using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.Entities
{
    public class cLabel
    {
        public int BordWidth { get; set; }
        public int BordHeight { get; set; }
        public int Width { get; set; } = 950;
        public int Height { get; set; } = 500;
        public int Rounded { get; set; } = 1;

        public void DrawRect(Graphics g)
        {
            Rectangle rect = new Rectangle((BordWidth / 2) - (Width / 2), (BordHeight / 2) - (Height / 2), Width,Height);
            GraphicsPath path = RoundedRectanglePath.Get(rect, Rounded);

            // Draw the shadow
            Rectangle shadowRect = new Rectangle(rect.X + 10, rect.Y + 10, rect.Width + 2 , rect.Height + 2);
            GraphicsPath shadowPath = RoundedRectanglePath.Get(shadowRect, Rounded);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // Draw the rectangle
            using (Brush brush = new SolidBrush(Color.White))
            {
                g.FillPath(brush, path);
            }

            // Draw the border of the rounded rectangle
            using (Pen pen = new Pen(Color.FromArgb(220, 0, 0, 0), 1))
            {
                g.DrawPath(pen, path);
            }
        }

        public void DrawRect(Graphics g , int X , int y)
        {

            Rectangle rect = new Rectangle((X / 2) - (Width / 2), (y / 2) - (Height / 2), Width, Height);
            GraphicsPath path = RoundedRectanglePath.Get(rect, Rounded);

            // Draw the shadow
            Rectangle shadowRect = new Rectangle(rect.X + 10, rect.Y + 10, rect.Width + 2, rect.Height + 2);
            GraphicsPath shadowPath = RoundedRectanglePath.Get(shadowRect, Rounded);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // Draw the rectangle
            using (Brush brush = new SolidBrush(Color.White))
            {
                g.FillPath(brush, path);
            }

            // Draw the border of the rounded rectangle
            using (Pen pen = new Pen(Color.FromArgb(220, 0, 0, 0), 0.5f))
            {
                g.DrawPath(pen, path);
            }
        }


        public void DrawCircle(Graphics g, int X, int y)
        {

            Rectangle rect = new Rectangle((X / 2) - (Width / 2), (y / 2) - (Height / 2), Width, Height);
            GraphicsPath path = RoundedRectanglePath.Get(rect, Rounded);

            // Draw the shadow
            Rectangle shadowRect = new Rectangle(rect.X + 10, rect.Y + 10, rect.Width + 2, rect.Height + 2);
            GraphicsPath shadowPath = RoundedRectanglePath.Get(shadowRect, Rounded);
            using (Brush shadowBrush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillEllipse(shadowBrush, shadowRect);
            }

            // Draw the rectangle
            using (Brush brush = new SolidBrush(Color.FromArgb(220, 0, 0, 0)))
            {
                g.FillEllipse(brush, rect);
            }

            //Draw the border of the rounded rectangle
            using (Pen pen = new Pen(Color.Gray, 1))
            {
                g.DrawPath(pen, path);
            }
        }

        //singleton
        private static cLabel? _instance;
        public static cLabel GetInstance()
        {
            if (_instance is null)
            {
                _instance =  new cLabel();
            }
            return _instance;
        }

    }

}
