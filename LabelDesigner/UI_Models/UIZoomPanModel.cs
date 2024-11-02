using LabelDesigner.GraphicManager.Events;
using System.ComponentModel;
namespace LabelDesigner.UI_Models
{
    public class UIZoomPanModel : INotifyPropertyChanged
    {
        private IEventBroker? _eventBroker { get; }
        public UIZoomPanModel(IEventBroker? eventBroker)
        {
            _eventBroker = eventBroker ?? throw new ArgumentNullException();
        }
        public float ZoomTracker
        {
            get => PanAndZoomManager.Zoom;
        }

        public void IncreaseZoom() 
        {
            PanAndZoomManager.ZoomIn();
        }
        public void DecreaseZoom() 
        {
            PanAndZoomManager.ZoomOut();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
