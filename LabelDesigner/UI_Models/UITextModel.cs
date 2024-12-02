using LabelDesigner.Entities;
using System.ComponentModel;
using System.Diagnostics;
namespace LabelDesigner.UI_Models
{

    public class UITextModel : 
        INotifyPropertyChanged,
        IBindableComponent,
        IComponent
    {
        private IEventBroker? _eventBroker { get; }
        public Action? EnableAction { get; set; }
        public Action? DisableAction { get; set; }

        private Color _fontColor = Color.Black;
        private bool _fontBold;
        private bool _fontItalic;
        private bool _underLine;
        private int _fontSize = 12;
        private string? _fontFamily = "Arial";
        private bool _leftAlignment;
        private bool _rightAlignment;
        private bool _centerAlignment;
        private bool _justifyAlignment;
        private StringAlignment _stringAlignment;

        private bool _fontSetting;
        //private cText _txt = new cText();
        public UITextModel(IEventBroker? eventBroker )
        {
            _eventBroker = eventBroker;
            _bindingContext = new BindingContext();
            _dataBindings = new(this);
            InitEvent();
        }

        private void InitEvent()
        {
            _eventBroker!.TextGraphic_Selected += (s, e) =>
            {
                var _s = (IText?)s ?? null;
                this.DataBindings.Clear();
                if (_s is not null)
                {
                    var _txt = _s;
                    UpdateAlignmentBasedOnSelectedElement(_txt.StringAlignment);
                    this.DataBindings.Add(nameof(this.FontFamily), _txt, nameof(_txt.FontFamily), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.FontColor), _txt, nameof(_txt.Color), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.FontSize), _txt, nameof(_txt.FontSize), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.FontBold), _txt, nameof(_txt.Bold), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.FontItalic), _txt, nameof(_txt.Italic), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.UnderLine), _txt, nameof(_txt.UnderLine), true, DataSourceUpdateMode.OnPropertyChanged);
                    this.DataBindings.Add(nameof(this.StringAlignment), _txt, nameof(_txt.StringAlignment), true, DataSourceUpdateMode.OnPropertyChanged);
                }
            };
        }

        public StringAlignment StringAlignment 
        {
            get => _stringAlignment;
            set
            {
                if (_stringAlignment != value)
                {
                    _stringAlignment = value;
                    OnPropertyChanged(nameof(StringAlignment));
                }
            }
        }

        public Color FontColor
        {
            get => _fontColor;
            set
            {
                if (_fontColor != value)
                {
                    _fontColor = value;
                    OnPropertyChanged(nameof(FontColor));
                }
            }
        }

        public bool FontBold
        {
            get => _fontBold;
            set
            {
                if (_fontBold != value)
                {
                    _fontBold = value;
                    Debug.WriteLine($"Font Bold into ViewModel: {_fontBold}"); 
                    OnPropertyChanged(nameof(FontBold));
                }
            }
        }

        public bool FontItalic
        {
            get => _fontItalic;
            set
            {
                if (_fontItalic != value)
                {
                    _fontItalic = value;
                    OnPropertyChanged(nameof(FontItalic));
                }
            }
        }

        public bool UnderLine
        {
            get => _underLine;
            set
            {
                if (_underLine != value)
                {
                    _underLine = value;
                    OnPropertyChanged(nameof(UnderLine));
                }
            }
        }

        public int FontSize
        {
            get => _fontSize;
            set
            {
                if (_fontSize != value)
                {
                    _fontSize = value;
                    OnPropertyChanged(nameof(FontSize));
                }
            }
        }

        public string? FontFamily
        {
            get => _fontFamily;
            set
            {
                if (_fontFamily != value)
                {
                    _fontFamily = value;
                    OnPropertyChanged(nameof(FontFamily));
                }
            }
        }

        public bool LeftAlignment
        {
            get => _leftAlignment;
            set
            {
                if (_leftAlignment != value)
                {
                    _leftAlignment = value;
                    StringAlignment = StringAlignment.Far;
                    SelectedTextSettings.StringAlignment = StringAlignment.Far;
                    OnPropertyChanged(nameof(LeftAlignment));
                }
            }
        }

        public bool RightAlignment
        {
            get => _rightAlignment;
            set
            {
                if (_rightAlignment != value)
                {
                    _rightAlignment = value;
                    StringAlignment = StringAlignment.Near;
                    SelectedTextSettings.StringAlignment = StringAlignment.Near;
                    OnPropertyChanged(nameof(RightAlignment));
                }
            }
        }

        public bool CenterAlignment
        {
            get => _centerAlignment;
            set
            {
                if (_centerAlignment != value)
                {
                    _centerAlignment = value;
                    StringAlignment = StringAlignment.Center;
                    SelectedTextSettings.StringAlignment = StringAlignment.Center;
                    OnPropertyChanged(nameof(CenterAlignment));
                }
            }
        }

        public bool JustifyAlignment
        {
            get => _justifyAlignment;
            set
            {
                if (_justifyAlignment != value)
                {
                    _justifyAlignment = value;
                    OnPropertyChanged(nameof(JustifyAlignment));
                }
            }
        }

        public bool FontSetting
        {
            get => _fontSetting;
            set
            {
                if (_fontSetting != value) 
                {
                    _fontSetting = value; 
                    OnPropertyChanged(nameof(FontSetting)); 
                }
            }
        }


        private void UpdateAlignmentBasedOnSelectedElement(StringAlignment stringAlignment)
        {
            switch (stringAlignment)
            {
                case StringAlignment.Near:
                    RightAlignment = true;
                    LeftAlignment = false;
                    CenterAlignment = false;
                    break;
                case StringAlignment.Center:
                    RightAlignment = false;
                    LeftAlignment = false;
                    CenterAlignment = true;
                    break;
                case StringAlignment.Far:
                    RightAlignment = false;
                    LeftAlignment = true;
                    CenterAlignment = false;
                    break;
                default:
                    break;
            }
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

        public void IncreaseFontSize() => FontSize += 1;
        public void DecreaseFontSize() => FontSize -= 1;

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? Disposed;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName == nameof(FontSetting)) 
            {
                if (FontSetting)
                {
                    EnableAction?.Invoke();
                }
                else
                {
                    DisableAction?.Invoke();
                }
            }
        }
        private bool _isDisposed = false; 
        public void Dispose()
        {
            _isDisposed = true;
        }
    }
    public class SelectedTextSettings
    {
        public static Symbol Symbol { get; set; } = Symbol.EAN128;
        public static int ModelSize { get; set; } = 1;
        public static StringAlignment StringAlignment { get; set; } = StringAlignment.Near;
    }

}
