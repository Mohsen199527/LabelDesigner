using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.GraphicManager
{
    public class GraphicMode
    {
        public static void SetGraphicMode(Quality quality , Graphics graphics)
        {
            switch (quality)
            {
                case Quality.Low:
                    graphics.SmoothingMode = SmoothingMode.HighSpeed;
                    graphics.InterpolationMode = InterpolationMode.Low;
                    graphics.CompositingQuality = CompositingQuality.HighSpeed;
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
                    break;
                case Quality.High:
                    graphics.SmoothingMode = SmoothingMode.HighQuality;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    break;
                default:
                    break;
            }
        }

        public enum Quality
        {
            High = 1, Low = 2,
        }
    }
}
