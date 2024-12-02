using DevExpress.Mvvm.Native;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using LabelDesigner.Entities;
using LabelDesigner.GraphicManager.Events;
using LabelDesigner.UI_Models;
namespace LabelDesigner
{
    public partial class Main_frm : DevExpress.XtraBars.Ribbon.RibbonForm 
    {
        public ViewModel ViewModel { get; }

        public Main_frm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            SetDoubleBuffered(Bord);
            ViewModel = new ViewModel(Bord,
                                      this);
            InitEvent();
            InitBinding();
            LoadPrinters();
            LoadBarCodeTypes();
            LoadBarCodeSizes();
            chkBold.DownChanged += ChkBold_DownChanged;
            //chkBold.CheckedChanged += (s, e) => 
            //{ 
            //    ViewModel.UITextModel.FontBold = true; 
            //};
        }

        private void ChkBold_DownChanged(object sender, ItemClickEventArgs e)
        {
           // ViewModel.UITextModel.FontBold = chkBold.Down;
        }

        private void InitBinding()
        {
            cbFont.DataBindings.Add(nameof(cbFont.EditValue), ViewModel.UITextModel, nameof(ViewModel.UITextModel.FontFamily), true, DataSourceUpdateMode.OnPropertyChanged);
            cbFontSize.DataBindings.Add(nameof(cbFontSize.EditValue), ViewModel.UITextModel, nameof(ViewModel.UITextModel.FontSize), true, DataSourceUpdateMode.OnPropertyChanged);
            cbFontColor.DataBindings.Add(nameof(cbFontColor.EditValue), ViewModel.UITextModel, nameof(ViewModel.UITextModel.FontColor), true, DataSourceUpdateMode.OnPropertyChanged);
            chkBold.DataBindings.Add(nameof(chkBold.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.FontBold), true, DataSourceUpdateMode.OnPropertyChanged);
            chkItalic.DataBindings.Add(nameof(chkItalic.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.FontItalic), true, DataSourceUpdateMode.OnPropertyChanged);
            chkUnderline.DataBindings.Add(nameof(chkUnderline.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.UnderLine), true, DataSourceUpdateMode.OnPropertyChanged);
            chkCenterAlign.DataBindings.Add(nameof(chkCenterAlign.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.CenterAlignment), true, DataSourceUpdateMode.OnPropertyChanged);
            chkJustifyAlign.DataBindings.Add(nameof(chkJustifyAlign.Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.JustifyAlignment), true, DataSourceUpdateMode.OnPropertyChanged);
            chkLeftAlign.DataBindings.Add(nameof(chkLeftAlign.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.LeftAlignment), true, DataSourceUpdateMode.OnPropertyChanged);
            chkRightAlign.DataBindings.Add(nameof(chkRightAlign.Custom_Checked), ViewModel.UITextModel, nameof(ViewModel.UITextModel.RightAlignment), true, DataSourceUpdateMode.OnPropertyChanged);
            trkZoom.DataBindings.Add(nameof(trkZoom.EditValue), ViewModel.UIZoomPanModel, nameof(ViewModel.UIZoomPanModel.ZoomTracker), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPosX.DataBindings.Add(nameof(txtPosX.EditValue), ViewModel.UIShapeModel, nameof(ViewModel.UIShapeModel.PosX), true, DataSourceUpdateMode.OnPropertyChanged);
            txtPosY.DataBindings.Add(nameof(txtPosY.EditValue), ViewModel.UIShapeModel, nameof(ViewModel.UIShapeModel.PosY), true, DataSourceUpdateMode.OnPropertyChanged);
        }
        private void LoadPrinters()
        {
            ((DevExpress.XtraEditors.Repository.RepositoryItemComboBox)barEditItem3.Edit).Items.AddRange(ViewModel.UIPrinterModel.Printers.ToReadOnlyCollection());
            barEditItem3.EditValue = ViewModel.UIPrinterModel.DefualtPrinterName;
        }
        private void LoadBarCodeTypes()
        {
            LoadBarCodeTypesToComboBox();
            LoadBarCodeTypesToGallery();
        }
        private void LoadBarCodeTypesToComboBox() => repoCbBarcodeType.Items.AddRange(new string[]
        {
            "EAN128",
            "EAN13"
        });
        private void LoadBarCodeTypesToGallery()
        {
            galleryDropDown2.ShowCaption = false;
            GalleryItemGroup galleryItemGroup = new GalleryItemGroup();
            galleryDropDown2.Gallery.Groups.Add(galleryItemGroup);
            BarCodeTypeCollections.
                GetBarcodeTypies().ForEach(brc =>
                {
                    GalleryItem galleryItem = new();
                    galleryItem.Caption = brc.TypeName;
                    galleryItem.Tag = brc.Symbol;
                    galleryItem.ImageOptions.Image = brc.Image;
                    galleryItemGroup.Items.Add(galleryItem);
                    galleryItem.ItemClick += (s, e) =>
                    {
                        SelectedBarcodeSettings.Symbol = (Symbol)((GalleryItem)s).Tag;
                        //ViewModel.UIBarcodeModel.UpdateBarCodeType((Symbol)((GalleryItem)s).Tag);
                        Bord.Invalidate();
                        ViewModel.UICommandsModel.CreateBarCode();
                    };
                });
        }
        private void LoadBarCodeSizes() => repoCbBarcodeSize.Items.AddRange(new int[]
        {
            1,
            2,
            3,
            4,
            5,
        });
        private void InitEvent()
        {
            SetupCheckBoxes();
            ViewModel.UITextModel.EnableAction = () =>
            {
                FontGroupRibbon.Enabled = true;
                FontGroupAlignmentRibbon.Enabled = true;
            };
            ViewModel.UITextModel.DisableAction = () =>
            {
                FontGroupRibbon.Enabled = false;
                FontGroupAlignmentRibbon.Enabled = false;
            };
            Bord.MouseMove += (s, e) => { lblMouseLocation.Caption = $"X : {e.Location.X / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.X} Y : {e.Location.Y / PanAndZoomManager.Zoom - PanAndZoomManager.FocusPoint.Y}"; };
            btnLine.ItemClick += (s, e) => ViewModel.UICommandsModel.CreateLine();
            btnRectangle.ItemClick += (s, e) => ViewModel.UICommandsModel.CreateRectangle();
            btnText.ItemClick += (s, e) => ViewModel.UICommandsModel.CreateText();
            btnBarCode.ItemClick += (s, e) => ViewModel.UICommandsModel.CreateBarCode();
            btnBarcode2.ItemClick += (s, e) => ViewModel.UICommandsModel.CreateBarCode();
            btnPrint.ItemClick += (s, e) => ViewModel.UICommandsModel.Print();
            btnIncFont.ItemClick += (s, e) => { ViewModel.UITextModel.IncreaseFontSize(); Bord.Invalidate(); };
            btnDecFont.ItemClick += (s, e) => { ViewModel.UITextModel.DecreaseFontSize(); Bord.Invalidate(); };
            txtPosX.EditValueChanged += (s, e) => Bord.Invalidate();
            txtPosY.EditValueChanged += (s, e) => Bord.Invalidate();
            ViewModel.EventBroker.BarcodeGraphic_Selected += (s, e) =>
            {
                var _brcode = ((IBarCode)s!);
                switch (_brcode.Symbolog)
                {
                    case Symbol.EAN128:
                        cbBarcodeType.EditValue = "EAN128";
                        break;
                    case Symbol.EAN13:
                        cbBarcodeType.EditValue = "EAN13";
                        break;
                    default:
                        break;
                }
                cbBarcodeSize.EditValue = _brcode.ModelSize;
            };
            cbBarcodeType.EditValueChanged += (s, e) =>
            {
                switch ((string)cbBarcodeType.EditValue)
                {
                    case "EAN13":
                        ViewModel.UIBarcodeModel.UpdateBarCodeType(Symbol.EAN13);
                        break;
                    case "EAN128":
                        ViewModel.UIBarcodeModel.UpdateBarCodeType(Symbol.EAN128);
                        break;
                    default:
                        break;
                }
            };
            cbBarcodeSize.EditValueChanged += (s, e) =>
            {
                ViewModel.UIBarcodeModel.UpdateBarcodeSize(int.Parse(cbBarcodeSize.EditValue.ToString()??"1"));
            };
        }
        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo aProp =
                typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance)!;
            aProp.SetValue(control, true, null);

        }
        private void SetupCheckBoxes()
        {
            // Subscribe all checkboxes to the same event handler
            chkCenterAlign.CheckedChanged += OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged += OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged += OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged += OnAlignCheckedChanged;
        }
        private void OnAlignCheckedChanged(object? sender, EventArgs e)
        {
            // Prevent further changes while this handler is running
            chkCenterAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged -= OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged -= OnAlignCheckedChanged;

            // Cast sender to CheckBox
            BarCheckItem? current = sender as BarCheckItem;

            // Uncheck others based on the currently checked one
            if (current != null && current.Checked)
            {
                if (current != chkCenterAlign) chkCenterAlign.Checked = false;
                if (current != chkJustifyAlign) chkJustifyAlign.Checked = false;
                if (current != chkLeftAlign) chkLeftAlign.Checked = false;
                if (current != chkRightAlign) chkRightAlign.Checked = false;
            }

            // Re-attach the event handlers
            chkCenterAlign.CheckedChanged += OnAlignCheckedChanged;
            chkJustifyAlign.CheckedChanged += OnAlignCheckedChanged;
            chkLeftAlign.CheckedChanged += OnAlignCheckedChanged;
            chkRightAlign.CheckedChanged += OnAlignCheckedChanged;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            ViewModel?.DeleteAction?.Invoke(keyData);
            ViewModel?.DirectionalAction?.Invoke(keyData);
            ViewModel?.CancelDrawAction?.Invoke(keyData);
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}