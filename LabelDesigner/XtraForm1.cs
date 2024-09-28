using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace LabelDesigner
{
    public partial class XtraForm1 : DevExpress.XtraEditors.XtraForm
    {
        private  System.Windows.Forms.Timer timer;
        private bool isBackstageVisible;
        private const int targetWidth = 1000; // Target width for showing
        private const int animationStep = 20; // Step size for each timer tick
        private const int animationInterval = 10; // Timer interval in milliseconds

        public XtraForm1()
        {
            InitializeComponent();
            simpleButton1.Click += (s, e) =>
            {
                backstageViewControl1.Show();
            };
            backstageViewControl1.BackButtonClick += (s, e) => 
            {
                backstageViewControl1.Close();
            };
        }


        private void BackstageViewControl1_Showing(object? sender, EventArgs e)
        {
            
        }

        private void backstageViewButtonItem2_ItemClick(object sender, DevExpress.XtraBars.Ribbon.BackstageViewItemEventArgs e)
        {

        }
    }
}