using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.Data.Common;
using SunEyeVision.ErrorCode;
using SunEyeVision.Controls.Interface;
using SunEyeVision.AppInterface;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Core;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.Xml;
using SunEyeVision.XmlUi.ModuleControls;
using SunEyeVision.ModuleControl;
using SunEyeVision.ControlCompat;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Utility;
using SunEyeVision.Controls.BaseInterface;

namespace SunEyeVision.XmlUi.ModuleControls;

public partial class InspectPanel : System.Windows.Controls.UserControl, IParentNode, INotifyPropertyChanged, IComponentConnector
{
	private ISevModule _module;

	private IParamsConfig _param;

	private ModuleTrainData _trainData = new ModuleTrainData();

	private List<string> modelTypeOptions = new List<string>
	{
		AppLocalizationService.GetLang("Lang_DirectCreate"),
		AppLocalizationService.GetLang("RunParam_Inherit")
	};

	private int _modelType = 0;

	private int _oldModelType = 0;

	private bool isChange = false;

	public static readonly DependencyProperty ModelImageProperty = DependencyProperty.Register("ModelImage", typeof(ImageSource), typeof(InspectPanel), new PropertyMetadata(null));

	public static readonly DependencyProperty ParentNodeProperty = DependencyProperty.Register("ParentNode", typeof(object), typeof(InspectPanel), new PropertyMetadata(null));

	public ImageSource ModelImage
	{
		get
		{
			return (ImageSource)GetValue(ModelImageProperty);
		}
		set
		{
			SetValue(ModelImageProperty, value);
		}
	}

	public object ParentNode
	{
		get
		{
			return GetValue(ParentNodeProperty);
		}
		set
		{
			SetValue(ParentNodeProperty, value);
		}
	}

	public ISevModule Module
	{
		get
		{
			if (_module != null)
			{
				return _module;
			}
			object parentNode = ParentNode;
			if (parentNode == null)
			{
				return _module;
			}
			if (!(parentNode is NameValueItem nameValueItem))
			{
				return _module;
			}
			if (nameValueItem.GetTopBaseNode() is AlgorithmTabRoot root)
			{
				_module = root.Owner as ISevModule;
			}
			return _module;
		}
	}

	public IParamsConfig Param
	{
		get
		{
			if (_param != null)
			{
				return _param;
			}
			object parentNode = ParentNode;
			if (parentNode == null)
			{
				return null;
			}
			if (!(parentNode is NameValueItem nameValueItem))
			{
				return null;
			}
			if (nameValueItem.GetTopBaseNode() is AlgorithmTabRoot algorithmTabRoot)
			{
				_param = algorithmTabRoot.UserStringData;
			}
			return _param;
		}
	}

	public ModuleTrainData TrainData => _trainData;

	public List<string> ModelTypeOptions => modelTypeOptions;

	public int ModelType
	{
		get
		{
			return _modelType;
		}
		set
		{
			if (value != _modelType)
			{
				_oldModelType = _modelType;
				_modelType = value;
				if (ParentNode is InspectData inspectData)
				{
					inspectData.CurValueA = value;
				}
				OnPropertyChanged("ModelType");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public InspectPanel()
	{
		InitializeComponent();
		Loaded += (object s, RoutedEventArgs e) =>
		{
			LoadModuleData();
			if (TrainData.IsTrainFinish)
			{
				ImageData modelImageData = GetModelImageData();
				if (modelImageData != null)
				{
					ModelImage = ModuleCommonMethodMgr.ImageTool.BuiltImageSource(modelImageData.ImageBuffer, modelImageData.Width, modelImageData.Height, modelImageData.PixelFormat);
				}
			}
			int num = 0;
			try
			{
				if (Param != null)
				{
					string s2 = ((IUserStringData)Param)["TrainRoiSource"];
					num = int.Parse(s2);
				}
			}
			catch (SevCoreException ex)
			{
				string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + Environment.NewLine;
				text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				LogHelper.moduleLog.Error(text);
			}
			if (_modelType != num)
			{
				ModelType = num;
			}
			else
			{
				isChange = true;
			}
			TrainDataMgr.Instance.ClearAllModelEvent += ClearModel;
		};
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			SaveModuleData();
			TrainDataMgr.Instance.ClearAllModelEvent -= ClearModel;
			_trainData = null;
		};
	}

	private void ModelTrain_Click(object sender, RoutedEventArgs e)
	{
		if (Module == null || Param == null)
		{
			return;
		}
		if ((Module as ISevRun).IsRunning)
		{
			SevMessageBox.Show("Lang_PlzLoopStop", MessageIcons.Warning, isTranslate: true);
			return;
		}
		ModuleCommonMethodMgr.Instance.Param = Param;
		TrainDataMgr.Instance.CurImageData = ModuleCommonMethodMgr.Instance.GetCurImage(Module);
		if (ModelType == 0 && TrainDataMgr.Instance.CurImageData != null && TrainDataMgr.Instance.CurImageData.PixelFormat != PixelFormats.Gray8)
		{
			SevMessageBox.Show(AppLocalizationService.GetLang("Lang_UnsupportFormatWarning"), MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		TrainDataMgr.Instance.Module = Module;
		TrainDataMgr.Instance.Param = Param;
		TrainDataMgr.Instance.IsEnglish = AppLocalizationService.GetLang("Language") == "English";
		ModelTrainDialog modelTrainDialog = new ModelTrainDialog();
		TrainDataMgr.Instance.Owner = modelTrainDialog;
		modelTrainDialog.CurModelType = (ModelType)ModelType;
		modelTrainDialog.ParentNode = ParentNode;
		modelTrainDialog.Init(TrainData);
		CreatModel.Instance.IsCreatingModel = true;
		if (modelTrainDialog.ShowDialog() == true)
		{
			_trainData = TrainDataMgr.Instance.TrainData;
			if (_trainData.IsTrainFinish)
			{
				ImageData modelImageData = GetModelImageData();
				if (modelImageData != null)
				{
					ModelImage = ModuleCommonMethodMgr.ImageTool.BuiltImageSource(modelImageData.ImageBuffer, modelImageData.Width, modelImageData.Height, modelImageData.PixelFormat);
				}
			}
			else
			{
				ModelImage = null;
			}
			(ParentNode as IRunService)?.PreExecuteRunModel();
		}
		CreatModel.Instance.IsCreatingModel = false;
		TrainDataMgr.Instance.ClearTempData();
		GC.Collect();
	}

	private void LoadModel_Click(object sender, RoutedEventArgs e)
	{
		if (Param == null)
		{
			return;
		}
		if ((Module as ISevRun).IsRunning)
		{
			SevMessageBox.Show("Lang_PlzLoopStop", MessageIcons.Warning, isTranslate: true);
			return;
		}
		string text = null;
		using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
		{
			openFileDialog.Title = AppLocalizationService.GetLang("Lang_OpenModelFile");
			openFileDialog.Filter = AppLocalizationService.GetLang("Lang_ModelFile") + "|*.dcm";
			text = ConfigurationHelper.INIGetDefaultOpenPath(Module?.ModuleDir);
			if (text != null)
			{
				openFileDialog.InitialDirectory = text;
			}
			if (openFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
			{
				return;
			}
			text = openFileDialog.FileName;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		ConfigurationHelper.INISetDefaultOpenPath(System.IO.Path.GetDirectoryName(text), Module?.ModuleDir);
		SevCoverRoiParameter trainRoiParam = _trainData.TrainRoiParam;
		byte[] array = null;
		try
		{
			array = EncryptionAndDecryptionHelper.GetLibFile(text);
			if (array == null)
			{
				return;
			}
		}
		catch (SevCoreException ex)
		{
			int errorCode = ex.errorCode;
			string text2 = string.Format("{0}{1}{2}{3}{4}", AppLocalizationService.GetLang("errCode:"), errorCode.ToString("X"), Environment.NewLine, AppLocalizationService.GetLang("errInfo:"), ErrorCodeInfo.GetErrorInfo(errorCode));
			LogHelper.moduleLog.Error(text2);
			SevMessageBox.Show(text2, MessageIcons.Error);
			return;
		}
		catch (Exception ex2)
		{
			string lang = AppLocalizationService.GetLang("读取文件失败");
			if (ex2 is EndOfStreamException)
			{
				lang = AppLocalizationService.GetLang("文件格式异常");
			}
			LogHelper.moduleLog.Error(lang);
			SevMessageBox.Show(lang, MessageIcons.Error);
			return;
		}
		try
		{
			_trainData.TrainRoiParam = null;
			TrainData.loadXml(array);
			if ((((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData == null || ((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData.Count == 0) && TrainData._pointsData != null)
			{
				((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData = (ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>)SerializationUnit.DeserializeObject(TrainData._pointsData);
			}
			try
			{
				if (TrainData._matchModelData != null && !TrainData.FeatureMatchData.IsSameVersion())
				{
					TrainData.FeatureMatchData.CreateModel();
					TrainData._matchModelData = ((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData;
				}
			}
			catch (Exception ex3)
			{
				LogHelper.moduleLog.Error($"Rebuild match model error: {ex3.Message}");
			}
			Param.TimeOut = 2147483647u;
			int modelType = TrainData.ModelType;
			((IUserStringData)Param)["TrainRoiSource"] = modelType.ToString();
			if (TrainData._matchModelData != null)
			{
				((IUserBytesData)Param)["AddMatchModelData"] = TrainData._matchModelData;
			}
			if (modelType == 0)
			{
				((IUserStringData)Param)["SkipHpMatch"] = ((TrainData._matchModelData != null) ? "False" : "True");
			}
			((IUserBytesData)Param)["AddInspModelData"] = TrainData._inspModelData;
			((IUserBytesData)Param)["SetFixPoint"] = TrainDataMgr.Instance.GetPointBuffer((float)((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).FixPointX, (float)((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).FixPointY);
			if (((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).CurImageData != null && modelType == 0)
			{
				((IUserBytesData)Param)["SetROIData"] = ModuleCommonMethodMgr.Instance.GetRoiBuffer(TrainData.TrainRoiParam, (float)((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).CurImageData.Width, (float)((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).CurImageData.Height);
			}
			if (_modelType != modelType)
			{
				isChange = false;
				ModelType = modelType;
			}
			Param.TimeOut = 3000u;
			ImageData modelImageData = GetModelImageData();
			if (modelImageData == null)
			{
				throw new Exception(AppLocalizationService.GetLang("Lang_GetImageDataError"));
			}
			ModelImage = ModuleCommonMethodMgr.ImageTool.BuiltImageSource(modelImageData.ImageBuffer, modelImageData.Width, modelImageData.Height, modelImageData.PixelFormat);
			if (ModelType == 0)
			{
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_LoadSuccess"), MessageIcons.Ok);
			}
			else
			{
				SevMessageBox.Show(string.Format("{0}{1}{2}", AppLocalizationService.GetLang("Lang_LoadSuccess"), Environment.NewLine, AppLocalizationService.GetLang("Lang_LoadInheritModelTips")), MessageIcons.Ok);
			}
		}
		catch (Exception ex4)
		{
			int result = 0;
			string text3 = AppLocalizationService.GetLang("Lang_LoadFail") + "\r\n(";
			text3 += AppLocalizationService.GetLang("errInfo:");
			string text4 = (int.TryParse(ex4.Message, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out result) ? ErrorCodeInfo.GetErrorInfo(result) : ex4.Message);
			text3 += text4;
			text3 += ")";
			SevMessageBox.Show(text3, MessageIcons.Error);
			_trainData.TrainRoiParam = trainRoiParam;
		}
		TrainData.ClearModelData();
		GC.Collect();
	}

	private void ExportModel_Click(object sender, RoutedEventArgs e)
	{
		if (Param == null || Module == null)
		{
			return;
		}
		string text = null;
		using (System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog())
		{
			saveFileDialog.Title = AppLocalizationService.GetLang("Save Model File");
			saveFileDialog.Filter = AppLocalizationService.GetLang("Lang_ModelFile") + "|*.dcm";
			text = ConfigurationHelper.INIGetDefaultOpenPath(Module?.ModuleDir);
			if (text != null)
			{
				saveFileDialog.InitialDirectory = text;
			}
			if (saveFileDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
			{
				return;
			}
			try
			{
				text = saveFileDialog.FileName;
			}
			catch (Exception ex)
			{
				SevMessageBox.Show(ex.Message, MessageIcons.Error);
				return;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				TrainData.PrepareSDKImportData(Param, ModelType == 0);
				string s = TrainData.ToXmlStringWithHead();
				EncryptionAndDecryptionHelper.WriteLibFile(text, Encoding.UTF8.GetBytes(s));
				SevMessageBox.Show(AppLocalizationService.GetLang("Lang_SaveSuccess"), MessageIcons.Ok);
				ConfigurationHelper.INISetDefaultOpenPath(System.IO.Path.GetDirectoryName(text), Module?.ModuleDir);
			}
			catch (SevCoreException ex2)
			{
				string strMsg = string.Format("{0}{1}{2}{3}", AppLocalizationService.GetLang("Savefailed"), Environment.NewLine, AppLocalizationService.GetLang("errInfo:"), ErrorCodeInfo.GetErrorInfo(ex2.errorCode));
				SevMessageBox.Show(strMsg, MessageIcons.Error);
			}
			catch (Exception ex3)
			{
				int result = 0;
				string text2 = AppLocalizationService.GetLang("Savefailed") + Environment.NewLine;
				text2 += AppLocalizationService.GetLang("errInfo:");
				string text3 = (int.TryParse(ex3.Message, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out result) ? ErrorCodeInfo.GetErrorInfo(result) : ex3.Message);
				text2 += text3;
				SevMessageBox.Show(text2, MessageIcons.Error);
			}
			TrainData.ClearModelData();
			GC.Collect();
		}
	}

	private void ClearModel_Click(object sender, RoutedEventArgs e)
	{
		if (Module == null)
		{
			return;
		}
		if ((Module as ISevRun).IsRunning)
		{
			SevMessageBox.Show("Lang_PlzLoopStop", MessageIcons.Warning, isTranslate: true);
		}
		else if (ModelImage != null)
		{
			SunEyeVision.Controls.DialogResult dialogResult = SevMessageBox.Show("Lang_Sure", "是否清空已有的训练数据？", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true);
			if (dialogResult == SunEyeVision.Controls.DialogResult.Yes || dialogResult == SunEyeVision.Controls.DialogResult.SDKModel)
			{
				ClearModel();
			}
		}
		else
		{
			ClearModel();
		}
	}

	private void ModelType_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.ComboBox) || Param == null)
		{
			return;
		}
		if (!isChange)
		{
			isChange = true;
			return;
		}
		if (ModelImage != null)
		{
			SunEyeVision.Controls.DialogResult dialogResult = SevMessageBox.Show("Lang_Sure", "是否清空已有的训练数据？", MessageButtons.YesOrNo, MessageIcons.Question, isTranslate: true);
			if (dialogResult == SunEyeVision.Controls.DialogResult.Yes || dialogResult == SunEyeVision.Controls.DialogResult.SDKModel)
			{
				ClearModel();
			}
			else
			{
				isChange = false;
				ModelType = _oldModelType;
			}
		}
		if (isChange)
		{
			try
			{
				((IUserStringData)Param)["TrainRoiSource"] = ModelType.ToString();
			}
			catch (SevCoreException ex)
			{
				string text = AppLocalizationService.GetLang("errCode:") + $"{ex.errorCode:X}" + Environment.NewLine;
				text = text + AppLocalizationService.GetLang("errInfo:") + ErrorCodeInfo.GetErrorInfo(ex.errorCode);
				SevMessageBox.Show(text, MessageIcons.Error);
			}
		}
	}

	public object GetParentNode()
	{
		throw new NotImplementedException();
	}

	public void SetParentNode(object parentNode)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// 预览图数据（原厂 530-613 用 OpenCV 取训练图并把训练 ROI / 匹配框画上去）。
	/// 差异：本仓控件层不引入 OpenCV，这里直接取训练图（CurImageData）作为预览数据，不画框；
	/// 框的绘制在训练页（TrainRegionPage）的图像画布上完成。已登记为 UI 差异。
	/// </summary>
	private unsafe ImageData GetModelImageData()
	{
		try
		{
			ImageData source = TrainData.FeatureMatchData.CurImageData;
			if (source == null || source.ImageBuffer == null)
			{
				return null;
			}
			// 原厂 InspectPanel.xaml.cs:530-607：ROI/匹配框用 OpenCV 画到模型预览图上再转 Rgb24。
			// 本仓等价设施：ImageSaveOpenCvHelper.bytesToMat + Mat.DrawRect 扩展（SunEyeVision.Data.Common）。
			OpenCvSharp.Mat modelMat = SunEyeVision.Data.Common.ImageSaveOpenCvHelper.bytesToMat(source);
			int width = source.Width;
			int height = source.Height;
			int minSide = ((width < height) ? width : height);
			int strokeThickness = minSide / 100;
			if (strokeThickness < 2)
			{
				strokeThickness = 2;
			}
			SunEyeVision.Data.ShapeDefine.Rect trainRoiRect = ModuleCommonMethodMgr.Instance.RoiToRect(TrainData.TrainRoiParam, "#0F6AFC");
			if (trainRoiRect != null)
			{
				trainRoiRect.StrokeThickness = strokeThickness;
				modelMat.DrawRect(trainRoiRect);
			}
			SunEyeVision.Data.ShapeDefine.Rect matchRect = ModuleCommonMethodMgr.Instance.RoiToRect(TrainData.MatchBox, "#F76900");
			if (matchRect != null)
			{
				matchRect.StrokeThickness = strokeThickness;
				modelMat.DrawRect(matchRect);
			}
			if (TrainData._matchBoxData != null && TrainData._matchBoxData.Length != 0)
			{
				MVBI_BOX_F[] boxes = MVBI_BOX_F.GetBoxesWithNum(TrainData._matchBoxData);
				if (boxes != null && boxes.Length != 0)
				{
					for (int i = 0; i < boxes.Length; i++)
					{
						SunEyeVision.Data.ShapeDefine.Rect boxRect = new SunEyeVision.Data.ShapeDefine.Rect();
						boxRect.WidthA = boxes[i].width;
						boxRect.HeightA = boxes[i].height;
						boxRect.CenterXA = boxes[i].center_x;
						boxRect.CenterYA = boxes[i].center_y;
						boxRect.AngleA = boxes[i].angle;
						boxRect.ColorA = "#F76900";
						boxRect.StrokeThickness = strokeThickness;
						modelMat.DrawRect(boxRect);
					}
				}
			}
			ImageData imageData = new ImageData();
			imageData.Width = width;
			imageData.Height = height;
			imageData.PixelFormat = PixelFormats.Rgb24;
			byte* dataPointer = modelMat.DataPointer;
			if (dataPointer == null)
			{
				return null;
			}
			int pixelCount = imageData.Width * imageData.Height;
			int byteCount = pixelCount * 3;
			imageData.ImageBuffer = new byte[byteCount];
			for (int j = 0; j < pixelCount; j++)
			{
				imageData.ImageBuffer[3 * j] = dataPointer[3 * j + 2];
				imageData.ImageBuffer[3 * j + 1] = dataPointer[3 * j + 1];
				imageData.ImageBuffer[3 * j + 2] = dataPointer[3 * j];
			}
			return imageData;
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.Message);
			return null;
		}
	}

	private void ClearModel()
	{
		if (Param == null)
		{
			return;
		}
		try
		{
			byte[] value = new byte[1];
			((IUserBytesData)Param)["ClearModelData"] = value;
			_trainData = new ModuleTrainData();
			ModelImage = null;
		}
		catch
		{
		}
	}

	private void SaveModuleData()
	{
		if (Module == null)
		{
			return;
		}
		try
		{
			string moduleTypeName = Module.ModuleTypeName;
			string key = moduleTypeName + "_ModelData";
			Module.UserData[key] = null;
			string key2 = moduleTypeName + "_TrainData";
			Module.UserData[key2] = null;
			string key3 = moduleTypeName + "_PointsData";
			Module.UserData[key3] = null;
			if (((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData != null)
			{
				Module.UserData[key] = ((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData;
				((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData = null;
			}
			if (TrainData._imagesData != null)
			{
				TrainData._imagesData = null;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(TrainData.ToXmlStringWithHead(IsShort: true));
			if (bytes != null)
			{
				Module.UserData[key2] = bytes;
			}
			byte[] array = SerializationUnit.SerializeObject(((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData);
			if (array != null)
			{
				Module.UserData[key3] = array;
			}
		}
		catch (Exception ex)
		{
			LogHelper.moduleLog.Error($"SaveModuleData error: {ex.Message}");
		}
	}

	private void LoadModuleData()
	{
		if (Param == null || Module == null)
		{
			return;
		}
		try
		{
			string moduleTypeName = Module.ModuleTypeName;
			string key = moduleTypeName + "_TrainData";
			byte[] array = Module.UserData[key];
			if (array != null)
			{
				TrainData.loadXml(array);
				if (((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData == null)
				{
					string key2 = moduleTypeName + "_ModelData";
					((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).ModelData = Module.UserData[key2];
				}
				if (((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData == null || ((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData.Count == 0)
				{
					string key3 = moduleTypeName + "_PointsData";
					byte[] bytes = Module.UserData[key3];
					((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData = (ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>)SerializationUnit.DeserializeObject(bytes);
				}
				if (((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData == null)
				{
					((FeaturepatMatchDialogDataBase)TrainData.FeatureMatchData).PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.moduleLog.Error($"LoadModuleData error: {ex.Message}");
		}
	}
}
