namespace LabelDesigner
{
    partial class LD_frm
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
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            backstageViewControl1 = new DevExpress.XtraBars.Ribbon.BackstageViewControl();
            backstageViewClientControl1 = new DevExpress.XtraBars.Ribbon.BackstageViewClientControl();
            backstageViewTabItem1 = new DevExpress.XtraBars.Ribbon.BackstageViewTabItem();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)backstageViewControl1).BeginInit();
            backstageViewControl1.SuspendLayout();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.ApplicationButtonDropDownControl = backstageViewControl1;
            ribbonControl1.CommandLayout = DevExpress.XtraBars.Ribbon.CommandLayout.Simplified;
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, ribbonControl1.SearchEditItem });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 1;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            ribbonControl1.Size = new Size(474, 81);
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "ribbonPage1";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "ribbonPageGroup1";
            // 
            // backstageViewControl1
            // 
            backstageViewControl1.Controls.Add(backstageViewClientControl1);
            backstageViewControl1.Dock = DockStyle.Fill;
            backstageViewControl1.Items.Add(backstageViewTabItem1);
            backstageViewControl1.Location = new Point(0, 81);
            backstageViewControl1.Name = "backstageViewControl1";
            backstageViewControl1.OwnerControl = ribbonControl1;
            backstageViewControl1.SelectedTab = backstageViewTabItem1;
            backstageViewControl1.SelectedTabIndex = 0;
            backstageViewControl1.Size = new Size(474, 284);
            backstageViewControl1.TabIndex = 1;
            backstageViewControl1.VisibleInDesignTime = true;
            // 
            // backstageViewClientControl1
            // 
            backstageViewClientControl1.Location = new Point(208, 63);
            backstageViewClientControl1.Name = "backstageViewClientControl1";
            backstageViewClientControl1.Size = new Size(265, 220);
            backstageViewClientControl1.TabIndex = 1;
            // 
            // backstageViewTabItem1
            // 
            backstageViewTabItem1.Caption = "backstageViewTabItem1";
            backstageViewTabItem1.ContentControl = backstageViewClientControl1;
            backstageViewTabItem1.Name = "backstageViewTabItem1";
            backstageViewTabItem1.Selected = true;
            // 
            // LD_frm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 365);
            Controls.Add(backstageViewControl1);
            Controls.Add(ribbonControl1);
            Name = "LD_frm";
            Text = "LD_frm";
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)backstageViewControl1).EndInit();
            backstageViewControl1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.BackstageViewControl backstageViewControl1;
        private DevExpress.XtraBars.Ribbon.BackstageViewClientControl backstageViewClientControl1;
        private DevExpress.XtraBars.Ribbon.BackstageViewTabItem backstageViewTabItem1;
    }
}