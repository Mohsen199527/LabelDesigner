namespace LabelDesigner.Forms
{
    partial class LabelSettingsFrm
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
            txtWidth = new DevExpress.XtraEditors.TextEdit();
            layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            radioGroup1 = new DevExpress.XtraEditors.RadioGroup();
            panelControl1 = new DevExpress.XtraEditors.PanelControl();
            txtRounded = new DevExpress.XtraEditors.TextEdit();
            txtHeight = new DevExpress.XtraEditors.TextEdit();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)txtWidth.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).BeginInit();
            layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)radioGroup1.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtRounded.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtHeight.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).BeginInit();
            SuspendLayout();
            // 
            // txtWidth
            // 
            txtWidth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtWidth.Location = new Point(12, 12);
            txtWidth.Name = "txtWidth";
            txtWidth.Properties.Appearance.Font = new Font("Tahoma", 14.25F);
            txtWidth.Properties.Appearance.Options.UseFont = true;
            txtWidth.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtWidth.Properties.UseMaskAsDisplayFormat = true;
            txtWidth.Size = new Size(379, 30);
            txtWidth.StyleController = layoutControl1;
            txtWidth.TabIndex = 0;
            // 
            // layoutControl1
            // 
            layoutControl1.Appearance.Control.BackColor = Color.White;
            layoutControl1.Appearance.Control.Options.UseBackColor = true;
            layoutControl1.Appearance.DisabledLayoutItem.BackColor = Color.White;
            layoutControl1.Appearance.DisabledLayoutItem.Options.UseBackColor = true;
            layoutControl1.Controls.Add(radioGroup1);
            layoutControl1.Controls.Add(panelControl1);
            layoutControl1.Controls.Add(txtRounded);
            layoutControl1.Controls.Add(txtHeight);
            layoutControl1.Controls.Add(txtWidth);
            layoutControl1.Dock = DockStyle.Fill;
            layoutControl1.Location = new Point(0, 0);
            layoutControl1.Name = "layoutControl1";
            layoutControl1.OptionsView.RightToLeftMirroringApplied = true;
            layoutControl1.Root = Root;
            layoutControl1.Size = new Size(505, 479);
            layoutControl1.TabIndex = 2;
            layoutControl1.Text = "layoutControl1";
            // 
            // radioGroup1
            // 
            radioGroup1.EditValue = 1;
            radioGroup1.Location = new Point(12, 114);
            radioGroup1.Name = "radioGroup1";
            radioGroup1.Properties.Appearance.Font = new Font("Tahoma", 14.25F);
            radioGroup1.Properties.Appearance.Options.UseFont = true;
            radioGroup1.Properties.Columns = 4;
            radioGroup1.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "دائرة"), new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "مربع") });
            radioGroup1.Size = new Size(379, 44);
            radioGroup1.StyleController = layoutControl1;
            radioGroup1.TabIndex = 5;
            // 
            // panelControl1
            // 
            panelControl1.Location = new Point(12, 162);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new Size(481, 305);
            panelControl1.TabIndex = 4;
            // 
            // txtRounded
            // 
            txtRounded.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtRounded.Location = new Point(12, 80);
            txtRounded.Name = "txtRounded";
            txtRounded.Properties.Appearance.Font = new Font("Tahoma", 14.25F);
            txtRounded.Properties.Appearance.Options.UseFont = true;
            txtRounded.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtRounded.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtRounded.Properties.UseMaskAsDisplayFormat = true;
            txtRounded.Size = new Size(379, 30);
            txtRounded.StyleController = layoutControl1;
            txtRounded.TabIndex = 0;
            // 
            // txtHeight
            // 
            txtHeight.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtHeight.Location = new Point(12, 46);
            txtHeight.Name = "txtHeight";
            txtHeight.Properties.Appearance.Font = new Font("Tahoma", 14.25F);
            txtHeight.Properties.Appearance.Options.UseFont = true;
            txtHeight.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtHeight.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            txtHeight.Properties.UseMaskAsDisplayFormat = true;
            txtHeight.Size = new Size(379, 30);
            txtHeight.StyleController = layoutControl1;
            txtHeight.TabIndex = 0;
            // 
            // Root
            // 
            Root.AppearanceGroup.BackColor = Color.White;
            Root.AppearanceGroup.Options.UseBackColor = true;
            Root.AppearanceItemCaption.BackColor = Color.White;
            Root.AppearanceItemCaption.Options.UseBackColor = true;
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.FlowDirection = FlowDirection.RightToLeft;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlItem1, layoutControlItem3, layoutControlItem4, layoutControlItem2, layoutControlItem5 });
            Root.Name = "Root";
            Root.Size = new Size(505, 479);
            Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.AppearanceItemCaption.Font = new Font("Tahoma", 14.25F);
            layoutControlItem1.AppearanceItemCaption.Options.UseFont = true;
            layoutControlItem1.Control = txtWidth;
            layoutControlItem1.Location = new Point(0, 0);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(485, 34);
            layoutControlItem1.Text = "العرض";
            layoutControlItem1.TextSize = new Size(90, 23);
            // 
            // layoutControlItem3
            // 
            layoutControlItem3.AppearanceItemCaption.Font = new Font("Tahoma", 14.25F);
            layoutControlItem3.AppearanceItemCaption.Options.UseFont = true;
            layoutControlItem3.Control = txtHeight;
            layoutControlItem3.Location = new Point(0, 34);
            layoutControlItem3.Name = "layoutControlItem3";
            layoutControlItem3.Size = new Size(485, 34);
            layoutControlItem3.Text = "الارتفاع";
            layoutControlItem3.TextSize = new Size(90, 23);
            // 
            // layoutControlItem4
            // 
            layoutControlItem4.AppearanceItemCaption.BackColor = Color.White;
            layoutControlItem4.AppearanceItemCaption.Font = new Font("Tahoma", 14.25F);
            layoutControlItem4.AppearanceItemCaption.Options.UseBackColor = true;
            layoutControlItem4.AppearanceItemCaption.Options.UseFont = true;
            layoutControlItem4.Control = txtRounded;
            layoutControlItem4.Location = new Point(0, 68);
            layoutControlItem4.Name = "layoutControlItem4";
            layoutControlItem4.Size = new Size(485, 34);
            layoutControlItem4.Text = "الحواف";
            layoutControlItem4.TextSize = new Size(90, 23);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = panelControl1;
            layoutControlItem2.Location = new Point(0, 150);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(485, 309);
            layoutControlItem2.TextSize = new Size(0, 0);
            layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            layoutControlItem5.AppearanceItemCaption.Font = new Font("Tahoma", 14.25F);
            layoutControlItem5.AppearanceItemCaption.Options.UseFont = true;
            layoutControlItem5.Control = radioGroup1;
            layoutControlItem5.Location = new Point(0, 102);
            layoutControlItem5.Name = "layoutControlItem5";
            layoutControlItem5.Size = new Size(485, 48);
            layoutControlItem5.Text = "نمط الشكل";
            layoutControlItem5.TextSize = new Size(90, 23);
            // 
            // LabelSettingsFrm
            // 
            Appearance.BackColor = Color.White;
            Appearance.Options.UseBackColor = true;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 479);
            ControlBox = false;
            Controls.Add(layoutControl1);
            DoubleBuffered = true;
            FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            Name = "LabelSettingsFrm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            SurfaceMaterial = DevExpress.XtraEditors.SurfaceMaterial.Acrylic;
            ((System.ComponentModel.ISupportInitialize)txtWidth.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControl1).EndInit();
            layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)radioGroup1.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtRounded.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtHeight.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem3).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem4).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtWidth;
        private DevExpress.XtraEditors.TextEdit txtHeight;
        private DevExpress.XtraEditors.TextEdit txtRounded;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraEditors.RadioGroup radioGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
    }
}