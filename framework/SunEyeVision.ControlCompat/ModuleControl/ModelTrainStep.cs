namespace SunEyeVision.ModuleControl;

/// <summary>
/// 训练向导步骤（原厂 <c>VM.ModuleControl.ModelTrainStep</c>，VM.ModuleControl.dll）。
/// 证据：decompiled/ModuleControls 所用原件 myLibs\VM.ModuleControl.dll → ModelTrainStep.cs:1-16。
///
/// 取值与别名按原厂逐项保留（原厂用别名让不同面板共用同一套步骤序号）：
/// LocationModel=0 / TrainRegion=1（DetectTarget 别名）/ TrainTarget=2（BatchTrain、FinePositioning 别名）
/// / StatisticsTrain=3（AddMask 别名）/ StatisticsTrain2=4。
/// 被 ModelTrainDialog.xaml:128-138 的 GuideButton.ModelTrainStep 与 CurTrainStep 依赖属性使用。
/// </summary>
public enum ModelTrainStep
{
	LocationModel = 0,

	TrainRegion = 1,

	DetectTarget = TrainRegion,

	TrainTarget = 2,

	BatchTrain = TrainTarget,

	FinePositioning = TrainTarget,

	StatisticsTrain = 3,

	AddMask = StatisticsTrain,

	StatisticsTrain2 = 4
}
