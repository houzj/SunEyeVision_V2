using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using SunEyeVision.ErrorCode;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.PcUi.ImageView;
using SunEyeVision.ModuleControl;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.XmlUi.ModuleControls;

public class FeaturepatMatchCompatible : FeaturepatMatchDialogData
{
	public override void UpdateModuleModel(IUserData userData, IParamsConfig param, string moduleTypeName)
	{
		if (userData == null || param == null)
		{
			LogHelper.moduleLog.Error("UpdateModuleModel param error");
			return;
		}
		LogHelper.moduleLog.Info("InspectModu UpdateModuleModel start");
		try
		{
			string key = moduleTypeName + "_TrainData";
			byte[] array = userData[key];
			if (array != null)
			{
				ModuleTrainData moduleTrainData = new ModuleTrainData();
				moduleTrainData.loadXmlByString(Encoding.UTF8.GetString(array));
				if (((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData == null)
				{
					string key2 = moduleTypeName + "_ModelData";
					((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData = userData[key2];
				}
				if (((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData == null || ((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData.Count == 0)
				{
					string key3 = moduleTypeName + "_PointsData";
					byte[] bytes = userData[key3];
					((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData = (ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>)SerializationUnit.DeserializeObject(bytes);
				}
				if (((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData == null)
				{
					((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData = new ObservableCollection<MVBPATMATCH_EDGEPOINT_OUT>();
				}
				if (!moduleTrainData.FeatureMatchData.IsSameVersion())
				{
					moduleTrainData.FeatureMatchData.CreateModel();
					try
					{
						((IUserBytesData)param)["SetFixPoint"] = TrainDataMgr.Instance.GetPointBuffer((float)((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).FixPointX, (float)((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).FixPointY);
						((IUserBytesData)param)["AddMatchModelData"] = ((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData;
					}
					catch (Exception ex)
					{
						int result = 0;
						string text = (int.TryParse(ex.Message, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out result) ? ErrorCodeInfo.GetErrorInfo(result) : ex.Message);
						LogHelper.moduleLog.Error("CoarsePositioning error: " + text);
					}
					try
					{
						string key4 = moduleTypeName + "_ModelData";
						userData[key4] = null;
						userData[key] = null;
						string key5 = moduleTypeName + "_PointsData";
						userData[key5] = null;
						if (((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData != null)
						{
							userData[key4] = ((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData;
							((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).ModelData = null;
						}
						array = Encoding.UTF8.GetBytes(moduleTrainData.ToXmlStringWithHead(IsShort: true));
						if (array != null)
						{
							userData[key] = array;
						}
						byte[] array2 = SerializationUnit.SerializeObject(((FeaturepatMatchDialogDataBase)moduleTrainData.FeatureMatchData).PointsData);
						if (array2 != null)
						{
							userData[key5] = array2;
						}
					}
					catch (Exception ex2)
					{
						LogHelper.moduleLog.Error($"Save data to server error: {ex2.Message}");
					}
				}
			}
		}
		catch (Exception ex3)
		{
			LogHelper.moduleLog.Error($"UpdateModuleModel error: {ex3.Message}");
		}
		LogHelper.moduleLog.Info("InspectModu UpdateModuleModel end");
	}
}
