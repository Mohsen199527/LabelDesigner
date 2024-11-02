using LabelDesigner.Entities;

namespace LabelDesigner.UI_Models
{
    public class UICommandsModel : IDrawRequest
    {
        public UICommandsModel(IEventBroker? eventBroker) 
        {
            _eventBroker = eventBroker ?? throw new ArgumentNullException();
        }

        public void CreateLine() => DrawRequested?.Invoke(this, typeof(cLine));
        public void CreateRectangle() => DrawRequested?.Invoke(this, typeof(cRectangle));
        public void CreateText() => DrawRequested?.Invoke(this, typeof(cText));
        public void CreateBarCode() => DrawRequested?.Invoke(this, typeof(cBarCode));
        public void Print() => MessageBox.Show("Print Done"); 

        private IEventBroker? _eventBroker { get; }

        public event EventHandler<Type>? DrawRequested;
    }
}
