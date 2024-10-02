using DevExpress.XtraEditors;
using DevExpress.XtraSpellChecker;
using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabelDesigner.Forms
{
    public partial class LabelSettingsFrm : DevExpress.XtraEditors.XtraForm
    {
    //    public LabelSettingsFrm()
    //    {
    //        InitializeComponent();
    //        this.AllowFormSkin = true;
    //        this.LookAndFeel.SetSkinStyle(DevExpress.LookAndFeel.SkinStyle.Office2019White);
    //        panelControl1.Dock = DockStyle.Fill;
    //        panelControl1.BackColor = Color.Gray;
    //        SetDoubleBuffered(panelControl1);
    //        panelControl1.Paint += (s, e) =>
    //        {
    //            var g = e.Graphics;
    //            g.SmoothingMode = SmoothingMode.HighQuality;
    //            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
    //            g.CompositingQuality = CompositingQuality.HighQuality;
    //            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    //            if ((int)radioGroup1.EditValue == 1)
    //            {
    //                cLabel.DrawCircle(g, panelControl1.Width, panelControl1.Height);
    //            }
    //            else
    //            {
    //                cLabel.DrawRect(g,panelControl1.Width ,panelControl1.Height);
    //            }
    //        };
    //    }

    //    private void SetDoubleBuffered(Control control)
    //    {
    //        System.Reflection.PropertyInfo aProp =
    //            typeof(Control).GetProperty("DoubleBuffered",
    //            System.Reflection.BindingFlags.NonPublic |
    //            System.Reflection.BindingFlags.Instance)!;
    //        aProp.SetValue(control, true, null);

    //    }

    //    protected override void OnLoad(EventArgs e)
    //    {
    //        txtWidth.Text = cLabel.Width.ToString();
    //        txtHeight.Text = cLabel.Height.ToString();
    //        txtRounded.Text = cLabel.Rounded.ToString();


    //        txtHeight.TextChanged += (s, e) => {
    //            cLabel.Height = string.IsNullOrWhiteSpace(txtHeight.Text) ? 1 : Convert.ToInt32(txtHeight.Text);
    //            panelControl1.Invalidate();

    //        };
    //        txtWidth.TextChanged += (s, e) => {
    //            cLabel.Width = string.IsNullOrWhiteSpace(txtWidth.Text) ? 1: Convert.ToInt32(txtWidth.Text);
    //            panelControl1.Invalidate();
    //        };
    //        txtRounded.TextChanged += (s, e) => {
    //            cLabel.Rounded = string.IsNullOrWhiteSpace(txtRounded.Text) ? 1 : Convert.ToInt32(txtRounded.Text);
    //            panelControl1.Invalidate();
    //        };

    //        radioGroup1.EditValueChanged += (s, e) =>
    //        {
    //            panelControl1.Invalidate();
    //        };

    //        base.OnLoad(e);
    //    }
    //    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    //    {
    //        if (keyData == Keys.Escape) 
    //        { 
    //            cLabel.Width = Convert.ToInt32(txtWidth.Text);
    //            cLabel.Height = Convert.ToInt32(txtHeight.Text);
    //            cLabel.Rounded = Convert.ToInt32(txtRounded.Text);
    //            this.Close(); 
    //        }
    //        return base.ProcessCmdKey(ref msg, keyData);
    //
    //}
    }
}