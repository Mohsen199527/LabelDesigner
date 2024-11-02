using LabelDesigner.Entities;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace LabelDesigner.UI_Models
{
    public class UIShapeModel :
        INotifyPropertyChanged,
        IBindableComponent,
        IComponent
    {
        private int _posX;
        private int _posY;

        public int PosX
        {
            get => _posX;
            set
            {
                if (_posX != value)
                {
                    _posX = value;
                    Debug.WriteLine($"UIShape X : {_posX}");
                    OnPropertyChanged();
                }
            }
        }

        public int PosY
        {
            get => _posY;
            set
            {
                if (_posY != value)
                {
                    _posY = value;
                    OnPropertyChanged();
                }
            }
        }
        public UIShapeModel(IEventBroker eventBroker)
        {
            _eventBroker = eventBroker;
            _dataBindings = new(this);
            _bindingContext = new BindingContext();
            _eventBroker.GraphicPosition_Selected += _eventBroker_TextGraphic_Selected;
        }

        private void _eventBroker_TextGraphic_Selected(object? sender, EventArgs e)
        {
            var _s = (IGraphic?)sender ?? null;
            this.DataBindings.Clear();
            if (_s is not null)
            {
                Debug.WriteLine($"HashCode in UIShapeModel : {_s.GetHashCode()}");
                this.DataBindings.Add(nameof(PosX), _s, nameof(_s.X), true, DataSourceUpdateMode.OnPropertyChanged);
                this.DataBindings.Add(nameof(PosY), _s, nameof(_s.Y), true, DataSourceUpdateMode.OnPropertyChanged);
            }
        }

        private IEventBroker _eventBroker { get; }

        private ControlBindingsCollection _dataBindings;
        public ControlBindingsCollection DataBindings => _dataBindings;
        private BindingContext? _bindingContext;
        public BindingContext? BindingContext { get => _bindingContext; set => _bindingContext = value; }
        public ISite? Site { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? Disposed;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool _isDisposed = false;
        public void Dispose()
        {
            _isDisposed = true;
        }
    }
}
