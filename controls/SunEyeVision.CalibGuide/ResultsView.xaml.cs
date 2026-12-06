using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Controls.Wpf.CalibGuide;

namespace SunEyeVision.CalibGuide;

public partial class ResultsView : UserControl, INotifyPropertyChanged, IComponentConnector
{
	private string filePath = string.Empty;

	private float[] _CalibrationMatrix { get; set; } = new float[9];

	public float[] CalibrationMatrix
	{
		get
		{
			return _CalibrationMatrix;
		}
		set
		{
			if (_CalibrationMatrix != value)
			{
				_CalibrationMatrix = value;
				OnPropertyChanged("CalibrationMatrix");
				if (CurrentDiagram != null && CurrentDiagram.CalibrationData != null && CurrentDiagram.CalibrationData is CalibrationGuideData calibrationGuideData)
				{
					calibrationGuideData.CalibrationMatrix = _CalibrationMatrix;
				}
			}
		}
	}

	public ISevProcedure CurrentDiagram { get; set; } = null;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged(string proName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(proName));
		}
	}

	public ResultsView()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		LogHelper.objLog.Info("Try to create calib file.");
		filePath = SaveCalibFile();
		LogHelper.objLog.Info($"Get filename={filePath}.");
		if (!string.IsNullOrWhiteSpace(filePath))
		{
			UpdateCalibMatrix(filePath);
		}
		LogHelper.objLog.Info("Create calib file done.");
	}

	private string SaveCalibFile()
	{
		if (CurrentDiagram == null || CurrentDiagram.CalibrationData == null)
		{
			return string.Empty;
		}
		if (!(CurrentDiagram.CalibrationData is CalibrationGuideData calibrationGuideData))
		{
			return string.Empty;
		}
		string result = string.Empty;
		List<ISevModule> list = null;
		switch (calibrationGuideData.CalibrationType)
		{
		case 0:
			list = GetCurModuleByType("IMVSCalibBoardCalibModu");
			break;
		case 1:
			list = GetCurModuleByType("IMVSNImageCalibModu");
			if (list == null || list.Count == 0)
			{
				list = GetCurModuleByType("IMVSNPointCalibModu");
			}
			break;
		case 2:
			list = GetCurModuleByType("IMVSMapCalibModu");
			break;
		}
		if (list != null && list.Count == 1 && list[0] != null)
		{
			ISevModule vmModule = list[0];
			AlgorithmTabRoot algorithmTabRoot = new AlgorithmTabRoot(vmModule.Params);
			if (algorithmTabRoot != null)
			{
				foreach (Tab tab in algorithmTabRoot.Tabs)
				{
					object obj = tab.FindBaseNodeByName("SaveCalibPath");
					if (obj != null && obj is SaveFileDialog)
					{
						(obj as SaveFileDialog).SaveTypeA = "CalibPath";
						(obj as SaveFileDialog).DoSaveFile();
						break;
					}
				}
				try
				{
					result = ((IUserStringData)vmModule.Params)["SaveCalibPath"];
				}
				catch (Exception ex)
				{
					LogHelper.objLog.Error($"Get savecalibPath error:{ex.Message}.");
					return string.Empty;
				}
			}
		}
		return result;
	}

	public void UpdateCalibrationMatrix()
	{
		UpdateCalibMatrix(filePath);
	}

	private bool UpdateCalibMatrix(string filePath)
	{
		LogHelper.objLog.Info($"Try to update matrix,filePath={filePath}.");
		if (string.IsNullOrWhiteSpace(filePath))
		{
			LogHelper.objLog.Error("Filepath empty.");
			return false;
		}
		if (filePath.EndsWith(".iwcal"))
		{
			float[] array = new float[9];
			byte[] array2 = new byte[0];
			FileStream fileStream = null;
			try
			{
				fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
				if (fileStream.Length <= 0)
				{
					LogHelper.objLog.Error($"FileStream length error,length={fileStream.Length}.");
					return false;
				}
				BinaryReader binaryReader = new BinaryReader(fileStream);
				binaryReader.BaseStream.Seek(0L, SeekOrigin.Begin);
				array2 = binaryReader.ReadBytes((int)binaryReader.BaseStream.Length);
				binaryReader.Close();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error($"Update matrix error:{ex.Message}");
				return false;
			}
			finally
			{
				fileStream?.Close();
			}
			Buffer.BlockCopy(array2, 0, array, 0, array2.Length);
			if (array == null || array.Length != 9)
			{
				LogHelper.objLog.Error("Matrix info error.");
				return false;
			}
			CalibrationMatrix = Array.ConvertAll(array, (float x) => x);
			LogHelper.objLog.Info("Update matrix done.");
			return true;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.Load(filePath);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("CalibFloatListParam");
			float[] array3 = new float[9];
			if (elementsByTagName != null && elementsByTagName.Count == 1)
			{
				XmlNodeList childNodes = elementsByTagName[0].ChildNodes;
				if (childNodes != null && childNodes.Count == 9)
				{
					for (int num = 0; num < elementsByTagName[0].ChildNodes.Count; num++)
					{
						string innerText = elementsByTagName[0].ChildNodes[num].InnerText;
						if (!float.TryParse(innerText, out var result))
						{
							return false;
						}
						array3[num] = result;
					}
					CalibrationMatrix = Array.ConvertAll(array3, (float x) => x);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.objLog.Error($"Update matrix error:{ex2.Message}");
			return false;
		}
		LogHelper.objLog.Info("Update matrix done.");
		return true;
	}

	private List<ISevModule> GetCurModuleByType(string moduType)
	{
		if (CurrentDiagram == null)
		{
			return null;
		}
		return (from a in CurrentDiagram.Children.OfType<ISevModule>()
			where a.ModuleTypeName == moduType
			select a).ToList();
	}
}
