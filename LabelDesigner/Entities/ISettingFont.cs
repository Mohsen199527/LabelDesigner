namespace LabelDesigner.Entities
{
    public interface ISettingFont
    {
        float FontSize { get; set; }
        string FontFamily { get; set; }
        bool Bold { get; set; }
        bool UnderLine { get; set; }
        bool Italic { get; set; }
        Color Color { get; set; }
        StringAlignment StringAlignment { get; set; }
    }

}
