namespace LabelDesigner.Entities
{
    public interface IBarCode : ISettingFont , ITextField
    {
        Symbol Symbolog { get; set; }
        float BarcodeTextYSpace { get; set; }
        int ModelSize { get; set; }
    }
    public enum Symbol
    {
        EAN13 = 1,
        EAN128 = 2,
    }

    public record BarcodeType(Image Image , Symbol Symbol , string TypeName);

    public class BarCodeTypeCollections
    {
        public static List<BarcodeType> GetBarcodeTypies()
        {
            return new List<BarcodeType>()
            {
                new BarcodeType(Image : Resource.BarCodeEAN13_sm, Symbol : Symbol.EAN13 , TypeName: "EAN13"),
                new BarcodeType(Image : Resource.BarCodeEAN128_sm, Symbol : Symbol.EAN128 , TypeName : "EAN128"),
            };
        }
    }

}
