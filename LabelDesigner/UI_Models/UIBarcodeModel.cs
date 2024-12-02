using LabelDesigner.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabelDesigner.UI_Models
{
    public class UIBarcodeModel:
        INotifyPropertyChanged,
        IBindableComponent,
        IComponent
    {
        private Symbol _symbolog;
        private float _barcodeTextYSpace;
        public Symbol Symbolog
        {
            get => _symbolog;
            set
            {
                if (_symbolog != value)
                {
                    _symbolog = value;
                    OnPropertyChanged(nameof(Symbolog));
                }
            }
        }

        public float BarcodeTextYSpace
        {
            get => _barcodeTextYSpace;
            set
            {
                if (_barcodeTextYSpace != value)
                {
                    _barcodeTextYSpace = value;
                    OnPropertyChanged(nameof(BarcodeTextYSpace));
                }
            }
        }


        private int _modelSize = SelectedBarcodeSettings.ModelSize;
        public int ModelSize
        {
            get => _modelSize;
            set
            {
                if (_modelSize != value)
                {
                    _modelSize = value;
                    OnPropertyChanged(nameof(ModelSize));
                }
            }
        }

        public UIBarcodeModel(IEventBroker? eventBroker)
        {
            _bindingContext = new BindingContext();
            _dataBindings = new(this);
            _eventBroker = eventBroker;
            eventBroker!.BarcodeGraphic_Selected += EventBroker_BarcodeGraphic_Selected;
        }

        private ControlBindingsCollection _dataBindings;
        public ControlBindingsCollection DataBindings => _dataBindings;
        private BindingContext? _bindingContext;
        public BindingContext? BindingContext
        {
            get => _bindingContext;
            set => _bindingContext = value;
        }
        public ISite? Site { get; set; }
        private IEventBroker? _eventBroker { get; }

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? Disposed;

        public void UpdateBarCodeType(Symbol symbol)
        {
            Symbolog = symbol;
            SelectedBarcodeSettings.Symbol = symbol;
        }

        public void UpdateBarcodeSize(int modelSize)
        {
            ModelSize = modelSize;
            SelectedBarcodeSettings.ModelSize = modelSize;
        }

        private void EventBroker_BarcodeGraphic_Selected(object? sender, EventArgs e)
        {
            var _s = (cBarCode?)sender ?? null;
            this.DataBindings.Clear();
            if (_s is not null)
            {
                var _txt = _s;
                this.DataBindings.Add(nameof(this.Symbolog), _txt, nameof(_txt.Symbolog), true, DataSourceUpdateMode.OnPropertyChanged);
                this.DataBindings.Add(nameof(this.BarcodeTextYSpace), _txt, nameof(_txt.BarcodeTextYSpace), true, DataSourceUpdateMode.OnPropertyChanged);
                this.DataBindings.Add(nameof(this.ModelSize), _txt, nameof(_txt.ModelSize), true, DataSourceUpdateMode.OnPropertyChanged);
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private bool _isDisposed = false;
        public void Dispose()
        {
            _isDisposed = true;
        }
    }

    public class SelectedBarcodeSettings
    {
        public static Symbol Symbol { get; set; } = Symbol.EAN128;
        public static int ModelSize { get; set; } = 1;
    }
}
