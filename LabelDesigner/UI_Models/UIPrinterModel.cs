using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LabelDesigner.UI_Models
{
    public class UIPrinterModel : INotifyPropertyChanged
    {
        public IList<string> Printers { get; set; }
        public UIPrinterModel()
        {
            Printers = new List<string>();
            InitPrinterNames();
        }

        public string DefualtPrinterName { get => Printers[0]; }

        private void InitPrinterNames()
        {
            System.Collections.IEnumerator _Prinetrs_enumerator = System.Drawing.Printing.PrinterSettings.InstalledPrinters.GetEnumerator();
            while (_Prinetrs_enumerator.MoveNext())
            {
                Printers.Add((string)_Prinetrs_enumerator.Current);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
