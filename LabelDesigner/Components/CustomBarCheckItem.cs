using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabelDesigner.Components
{
    public partial class CustomBarCheckItem : DevExpress.XtraBars.BarCheckItem , INotifyPropertyChanged
    {
        public CustomBarCheckItem()
        {
            InitializeComponent();
            this.DownChanged += (s, e) => { Custom_Checked = this.Down; };
            
        }
        private bool __Custom_Checked;
        public bool Custom_Checked 
        {
            get => __Custom_Checked;
            set  
            {
                if (__Custom_Checked != value)
                {
                    __Custom_Checked = value;
                    this.Checked = __Custom_Checked;
                    OnCheckChanged(nameof(Custom_Checked));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnCheckChanged([CallerMemberName] string Prop_Name = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(Prop_Name));
    }
}
