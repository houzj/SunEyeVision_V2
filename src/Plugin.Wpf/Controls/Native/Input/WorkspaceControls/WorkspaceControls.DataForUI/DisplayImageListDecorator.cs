using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Log;
using SunEyeVision.SourceParameter;
using SunEyeVision.SourceParameter.ParamTab;
using SunEyeVision.SourceCommon.UtilSpace;
using SunEyeVision.SourceCommon.Mvvm.Commands;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceModel.Model;
using SunEyeVision.SourceContracts;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.DataForUI;

public class DisplayImageListDecorator : DecoratorBase, IDecorate, IDisposable
{
	private ObservableCollection<ImageViewItem> _imageViewList = new ObservableCollection<ImageViewItem>();

	private ImageViewItem selectedImage;

	private bool isNeedRecordCheckImages = true;

	private List<DynamicObject> groupOfImageDynamicObject = new List<DynamicObject>();

	public ObservableCollection<ImageViewItem> inputImageViewList = new ObservableCollection<ImageViewItem>();

	private ImageViewItem selectedInputImage;

	private object imageDataSourceIn;

	/// <summary>
	/// 选中或去选图像处理
	/// </summary>
	private DelegateCommand<object> selectImageCommand = null;

	public bool isNeedTips = true;

	/// <summary>
	/// 点击图像标识按钮，更换背景图
	/// </summary>
	private DelegateCommand<object> clickImageCommand = null;

	protected IVmModule VMModule => DecorateSource as IVmModule;

	/// <summary>
	/// 暂用属性
	/// </summary>
	public RenderControlBase ParentUI { get; internal set; }

	/// <summary>
	/// 图像视图列表
	/// </summary>
	public ObservableCollection<ImageViewItem> ImageViewList
	{
		get
		{
			return _imageViewList;
		}
		set
		{
			if (_imageViewList != value)
			{
				_imageViewList = value;
				OnPropertyChanged("ImageViewList");
			}
		}
	}

	/// <summary>
	/// 当前选中图像
	/// </summary>
	public ImageViewItem SelectedImage
	{
		get
		{
			return selectedImage;
		}
		set
		{
			if (selectedImage == value)
			{
				return;
			}
			string oldName = selectedImage?.DisplayName;
			if (selectedImage != null && selectedImage.IsCallBackEnable && selectedImage.DisplayObject is SunEyeVision.SourceParameter.Object obj)
			{
				obj.RemoveOutputFilter();
				if (obj != selectedInputImage?.DisplayObject)
				{
					WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				}
				selectedImage.IsCallBackEnable = false;
			}
			selectedImage = value;
			if (selectedImage != null && !selectedImage.IsCallBackEnable && selectedImage.DisplayObject is SunEyeVision.SourceParameter.Object obj2)
			{
				obj2.SetOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.AddHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				selectedImage.IsCallBackEnable = true;
			}
			string newName = selectedImage?.DisplayName;
			OnPropertyChanged("SelectedImage");
			ParentUI.MyOnSelectedImageChanged(new NameChangedEventArgs
			{
				Index = 1,
				OldName = oldName,
				NewName = newName
			});
		}
	}

	public ObservableCollection<ImageViewItem> InputImageViewList
	{
		get
		{
			return inputImageViewList;
		}
		set
		{
			if (inputImageViewList != value)
			{
				inputImageViewList = value;
				OnPropertyChanged("InputImageViewList");
			}
		}
	}

	/// <summary>
	/// 当前选中图像
	/// </summary>
	public ImageViewItem SelectedInputImage
	{
		get
		{
			return selectedInputImage;
		}
		set
		{
			if (selectedInputImage == value)
			{
				return;
			}
			string oldName = selectedImage?.DisplayName;
			if (selectedInputImage != null && selectedInputImage.IsCallBackEnable && selectedInputImage.DisplayObject is SunEyeVision.SourceParameter.Object obj)
			{
				obj.RemoveOutputFilter();
				if (obj != selectedImage?.DisplayObject)
				{
					WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				}
				selectedInputImage.IsCallBackEnable = false;
			}
			selectedInputImage = value;
			if (selectedInputImage != null && !selectedInputImage.IsCallBackEnable && selectedInputImage.DisplayObject is SunEyeVision.SourceParameter.Object obj2)
			{
				obj2.SetOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.AddHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				selectedInputImage.IsCallBackEnable = true;
			}
			string newName = selectedImage?.DisplayName;
			OnPropertyChanged("SelectedInputImage");
			ParentUI.MyOnSelectedImageChanged(new NameChangedEventArgs
			{
				Index = 0,
				OldName = oldName,
				NewName = newName
			});
		}
	}

	public object ImageDataSourceIn
	{
		get
		{
			return imageDataSourceIn;
		}
		set
		{
			if (imageDataSourceIn != value)
			{
				imageDataSourceIn = value;
				OnPropertyChanged("ImageDataSourceIn");
			}
		}
	}

	public ICommand SelectImageCommand => (ICommand)(selectImageCommand ?? (selectImageCommand = new DelegateCommand<object>((Action<object>)SelectImageCommandExecute)));

	public ICommand ClickImageCommand => (ICommand)(clickImageCommand ?? (clickImageCommand = new DelegateCommand<object>((Action<object>)ClickImageCommandExecute)));

	internal virtual void DeInit()
	{
		groupOfImageDynamicObject.ForEach((DynamicObject p) =>
		{
			WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
		});
		groupOfImageDynamicObject.Clear();
		DeInitImageList();
	}

	internal virtual void Init()
	{
		if (DecorateSource is IVmModule)
		{
			RefreshImageList();
		}
	}

	/// <summary>
	/// 刷新图像下拉列表
	/// </summary>
	internal void RefreshImageList()
	{
		try
		{
			DeInitImageList();
			ParentUI.ClearImageLayer();
			List<IVmModule> list = new List<IVmModule>();
			if (!(VMModule is IVmProcedure))
			{
				foreach (IVmModule frontModule in VMModule.FrontModules)
				{
					if (frontModule.IsLoadFailed != true)
					{
						list.Add(frontModule);
					}
				}
			}
			list.Add(VMModule);
			list.Sort((IVmModule p1, IVmModule p2) => string.Compare(p1.Name, p2.Name));
			LogHelper.Info($"Get ModuleList, Count = {list.Count}");
			List<SunEyeVision.SourceParameter.Object> list2 = new List<SunEyeVision.SourceParameter.Object>();
			foreach (VmModule item in list)
			{
				if (!(item["[Display]"] is ParamRoot paramRoot))
				{
					continue;
				}
				IList<object> displayList = paramRoot.GetDisplayList();
				if (displayList == null)
				{
					continue;
				}
				foreach (SunEyeVision.SourceParameter.Object item2 in displayList)
				{
					if (item2.TypeA == "image" || item2.Type == "pixelinfoimage")
					{
						list2.Add(item2);
					}
				}
			}
			LogHelper.Info($"Get Image Object List, Count = {list2.Count}");
			groupOfImageDynamicObject.ForEach((DynamicObject p) =>
			{
				WeakEventManager<DynamicObject, EventArgs>.RemoveHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
			});
			groupOfImageDynamicObject.Clear();
			if ((VMModule is IVmModuleSet) | VMModule.IsDynamicModu)
			{
				groupOfImageDynamicObject = list2.OfType<DynamicObject>().ToList();
				groupOfImageDynamicObject.ForEach((DynamicObject p) =>
				{
					WeakEventManager<DynamicObject, EventArgs>.AddHandler(p, "MappingChanged", ModuleDisplayDecorator_MappingChanged);
				});
			}
			List<SunEyeVision.SourceParameter.Object> list3 = new List<SunEyeVision.SourceParameter.Object>();
			foreach (SunEyeVision.SourceParameter.Object item3 in list2)
			{
				IVmIO directMappingIO = item3.GetDirectMappingIO();
				if (VMModule.Parent != item3.Owner)
				{
					List<VmIO> source = (item3.Owner as IVmModule).GetVmIOByType("Outputs", "IMAGE", "PIXELIMAGE") as List<VmIO>;
					if (source.Contains(directMappingIO))
					{
						list3.Add(item3);
					}
				}
				else
				{
					List<VmIO> source2 = (item3.Owner as IVmModule).GetVmIOByType("Inputs", "IMAGE", "PIXELIMAGE") as List<VmIO>;
					if (source2.Contains(directMappingIO))
					{
						list3.Add(item3);
					}
				}
				if (VMModule == item3.Owner && VMModule is IVmModuleSet)
				{
					List<VmIO> source3 = VMModule.GetVmIOByType("Inputs", "IMAGE", "PIXELIMAGE") as List<VmIO>;
					if (source3.Contains(directMappingIO))
					{
						list3.Add(item3);
					}
				}
			}
			LogHelper.Info($"Select Image Object By MappingIO, Count = {list3.Count}");
			List<VmIO> obj2 = VMModule.GetVmIOByType("Inputs", "IMAGE", "PIXELIMAGE") as List<VmIO>;
			List<VmIO> list4 = ((obj2 == null) ? null : obj2.Select((VmIO p) => p.RelateIO)?.Where((VmIO p) => p != null)?.ToList());
			if (list4 != null && list4.Count > 0)
			{
				for (int num = 0; num < list4.Count; num++)
				{
					if (list4[num].Parent is VmIO { TypeName: "PIXELIMAGE" } vmIO)
					{
						list4[num] = vmIO;
					}
				}
			}
			List<SunEyeVision.SourceParameter.Object> list5 = new List<SunEyeVision.SourceParameter.Object>();
			foreach (SunEyeVision.SourceParameter.Object item4 in list3)
			{
				if (item4.Name != "OutputMask")
				{
					list5.Add(item4);
				}
			}
			foreach (SunEyeVision.SourceParameter.Object item5 in list3)
			{
				if (item5.Name == "OutputMask")
				{
					list5.Add(item5);
				}
			}
			LogHelper.Info($"Sort Image Object By Name, Count = {list5.Count}");
			foreach (SunEyeVision.SourceParameter.Object item6 in list5)
			{
				ImageViewItem imageViewItem = new ImageViewItem();
				imageViewItem.DisplayName = (item6.Owner as IVmModule).Name + "." + AppLocalizationService.GetLang(item6.Name);
				imageViewItem.DisplayValue = item6.GetDirectMappingIO();
				imageViewItem.DisplayObject = item6;
				imageViewItem.IsEnable = true;
				ImageViewItem imageViewItem2 = imageViewItem;
				ImageViewList.Add(imageViewItem2);
				if (list4 != null && list4.Contains(imageViewItem2.DisplayValue))
				{
					InputImageViewList.Add(imageViewItem2.Clone());
				}
			}
			LogHelper.Info($"Create ImageViewList End, Count = {ImageViewList.Count}");
			if (ImageViewList.Count <= 0)
			{
				return;
			}
			try
			{
				isNeedRecordCheckImages = false;
				RecoveryCheckedImages();
			}
			catch
			{
			}
			finally
			{
				isNeedRecordCheckImages = true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error(ex.ToString());
		}
	}

	private void ModuleDisplayDecorator_MappingChanged(object sender, EventArgs e)
	{
		ParentUI.Dispatcher.Invoke(() =>
		{
			RefreshImageList();
		});
	}

	private void DeInitImageList()
	{
		foreach (ImageViewItem imageView in ImageViewList)
		{
			if (imageView.IsCallBackEnable && imageView.DisplayObject is SunEyeVision.SourceParameter.Object obj)
			{
				obj.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				imageView.IsCallBackEnable = false;
			}
		}
		ImageViewList.Clear();
		foreach (ImageViewItem inputImageView in InputImageViewList)
		{
			if (inputImageView.IsCallBackEnable && inputImageView.DisplayObject is SunEyeVision.SourceParameter.Object obj2)
			{
				obj2.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
				inputImageView.IsCallBackEnable = false;
			}
		}
		InputImageViewList.Clear();
	}

	/// <summary>
	/// 恢复图像选项
	/// </summary>
	internal void RecoveryCheckedImages()
	{
		byte[] array = null;
		try
		{
			array = VMModule.UserData["CheckedImages"];
		}
		catch (Exception)
		{
		}
		ImageViewItem imageViewItem = null;
		if (array != null)
		{
			string[] strImages = ByteUtil.GetStringFromByte(array)?.Split(';');
			if (strImages.Length != 0)
			{
				imageViewItem = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName == strImages[0]);
				int num = 0;
				int index;
				for (index = 1; index < strImages.Length; index++)
				{
					if (strImages[index].Contains("BackgroundImage"))
					{
						ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName == strImages[index].Split(':')[1]);
						if (imageViewItem2 != null)
						{
							imageViewItem2.IsBackgroundImage = true;
							imageViewItem2.IsCheck = true;
						}
					}
					else if (strImages[index].Contains("CheckedImage"))
					{
						ImageViewItem imageViewItem3 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName == strImages[index].Split(':')[1]);
						if (imageViewItem3 != null)
						{
							imageViewItem3.IsCheck = true;
							if (!imageViewItem3.IsCallBackEnable && imageViewItem3.DisplayObject is SunEyeVision.SourceParameter.Object obj)
							{
								obj.SetOutputFilter();
								WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
								WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.AddHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
								imageViewItem3.IsCallBackEnable = true;
								ImageData imageData = obj.GetValue(uint.MaxValue) as ImageData;
								ParentUI.AddCheckImage(imageData, imageViewItem3.DisplayName);
							}
						}
					}
					num++;
					if (num > 4)
					{
						break;
					}
				}
			}
		}
		if (imageViewItem != null)
		{
			SelectedImage = imageViewItem;
		}
		else
		{
			ImageViewItem imageViewItem4 = ImageViewList.FirstOrDefault((ImageViewItem p) => (p.DisplayObject as SunEyeVision.SourceParameter.Object)?.Owner == VMModule && (p.DisplayObject as SunEyeVision.SourceParameter.Object)?.NameA != "OutputMask");
			if (imageViewItem4 != null)
			{
				SelectedImage = imageViewItem4;
			}
			else
			{
				List<VmIO> obj2 = VMModule?.GetVmIOByType("Inputs", "IMAGE") as List<VmIO>;
				VmIO relateIO = ((obj2 != null) ? obj2.FirstOrDefault() : null)?.RelateIO;
				ImageViewItem imageViewItem5 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.DisplayValue == relateIO);
				if (imageViewItem5 != null)
				{
					SelectedImage = imageViewItem5;
				}
				else
				{
					SelectedImage = ImageViewList[0];
				}
			}
		}
		if (ParentUI.IsShowDoubleImage && InputImageViewList.Count > 0)
		{
			SelectedInputImage = InputImageViewList[0];
		}
	}

	/// <summary>
	/// 记录图像选项
	/// </summary>
	internal void RecordCheckedImages()
	{
		if (!isNeedRecordCheckImages)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder((SelectedImage?.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName);
			ImageViewItem imageViewItem = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem != null)
			{
				stringBuilder.Append(";BackgroundImage:").Append((imageViewItem.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName);
			}
			foreach (ImageViewItem imageView in ImageViewList)
			{
				if (imageView.IsCheck && imageView != SelectedImage && imageView != imageViewItem)
				{
					stringBuilder.Append(";CheckedImage:").Append((imageView.DisplayObject as SunEyeVision.SourceParameter.Object)?.FullName);
				}
			}
			byte[] bytes = ByteUtil.GetBytes(stringBuilder.ToString());
			VMModule.UserData["CheckedImages"] = bytes;
		}
		catch (Exception)
		{
		}
	}

	private void SelectImageCommandExecute(object param)
	{
		int num = Enumerable.Count(ImageViewList, (ImageViewItem p) => p.IsCheck);
		if (!(param is ImageViewItem imageViewItem))
		{
			return;
		}
		if (((IVMRun)VmSolution.Instance).IsRunning)
		{
			imageViewItem.IsCheck = !imageViewItem.IsCheck;
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Warning);
			return;
		}
		if (num > 4)
		{
			imageViewItem.IsCheck = false;
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_OverlyingImageLimitTip") + " : " + 4, MessageIcons.Warning);
			return;
		}
		if (ParentUI.ImageDataSource == null && num >= 2 && imageViewItem.IsCheck)
		{
			imageViewItem.IsCheck = false;
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_BackgroundImageEmptyTip"), MessageIcons.Warning);
			return;
		}
		if (num > 1 && Enumerable.Count(ImageViewList, (ImageViewItem p) => p.IsBackgroundImage) == 0 && SelectedImage != null)
		{
			SelectedImage.IsBackgroundImage = true;
			SelectedImage.IsEnable = true;
		}
		if (imageViewItem.IsCheck)
		{
			if (!imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.SourceParameter.Object obj)
			{
				obj.SetOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.AddHandler(obj, "ValueChanged", ParentUI.P_ValueChanged);
				imageViewItem.IsCallBackEnable = true;
			}
			ImageData imageData = null;
			if (imageViewItem.DisplayObject != null)
			{
				imageData = (imageViewItem.DisplayObject as SunEyeVision.SourceParameter.Object).GetValue(uint.MaxValue) as ImageData;
			}
			if (imageData == null)
			{
				imageViewItem.IsCheck = false;
				if (imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.SourceParameter.Object obj2)
				{
					obj2.RemoveOutputFilter();
					WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj2, "ValueChanged", ParentUI.P_ValueChanged);
					imageViewItem.IsCallBackEnable = false;
				}
				if (num == 2 && SelectedImage != null)
				{
					SelectedImage.IsBackgroundImage = false;
					SelectedImage.IsEnable = false;
				}
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_CheckImageEmptyTip"), MessageIcons.Warning);
				return;
			}
			ParentUI.AddCheckImage(imageData, imageViewItem.DisplayName);
		}
		else
		{
			if (imageViewItem.IsBackgroundImage)
			{
				ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsCheck);
				if (imageViewItem2 != null)
				{
					ParentUI.RemoveCheckImage(imageViewItem2.DisplayName);
					if (num > 1)
					{
						imageViewItem.IsBackgroundImage = false;
						imageViewItem2.IsBackgroundImage = true;
						if (imageViewItem2 != SelectedImage)
						{
							SelectedImage = imageViewItem2;
						}
						else
						{
							foreach (Image checkImage in ParentUI.checkImageList)
							{
								checkImage.Visibility = Visibility.Visible;
							}
						}
					}
					else if (SelectedImage == imageViewItem)
					{
						imageViewItem2.IsEnable = false;
						SelectedImage = imageViewItem2;
					}
					else
					{
						imageViewItem2.IsCheck = false;
					}
				}
			}
			else
			{
				ParentUI.RemoveCheckImage(imageViewItem.DisplayName);
			}
			if (imageViewItem.IsCallBackEnable && imageViewItem.DisplayObject is SunEyeVision.SourceParameter.Object obj3)
			{
				obj3.RemoveOutputFilter();
				WeakEventManager<SunEyeVision.SourceParameter.Object, EventArgs>.RemoveHandler(obj3, "ValueChanged", ParentUI.P_ValueChanged);
				imageViewItem.IsCallBackEnable = false;
			}
		}
		if (num == 1)
		{
			ImageViewItem imageViewItem3 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem3 != null)
			{
				imageViewItem3.IsBackgroundImage = false;
				if (imageViewItem3 != SelectedImage)
				{
					imageViewItem3.IsCheck = false;
					imageViewItem3.IsEnable = true;
				}
				if (SelectedImage != null)
				{
					SelectedImage.IsCheck = true;
					SelectedImage.IsEnable = false;
				}
			}
		}
		RecordCheckedImages();
	}

	public void TriggerSelectImageChange(object param)
	{
		SelectImageCommandExecute(param);
	}

	private void ClickImageCommandExecute(object param)
	{
		if (param == null)
		{
			return;
		}
		if (((IVMRun)VmSolution.Instance).IsRunning)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("Lang_PlzLoopStop"), MessageIcons.Warning);
		}
		else
		{
			if (!(param is ImageViewItem imageViewItem) || Enumerable.Count(ImageViewList, (ImageViewItem p) => p.IsBackgroundImage) == 0 || !imageViewItem.IsCheck || imageViewItem.IsBackgroundImage)
			{
				return;
			}
			DialogResult dialogResult = ((!isNeedTips) ? DialogResult.Yes : HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ChangeBackgroundImageTip"), MessageButtons.YesOrNo, MessageIcons.Question));
			if (dialogResult != SunEyeVision.SourceCommon.Controls.DialogResult.Yes)
			{
				return;
			}
			ImageViewItem imageViewItem2 = ImageViewList.FirstOrDefault((ImageViewItem p) => p.IsBackgroundImage);
			if (imageViewItem2 != null)
			{
				ParentUI.RemoveCheckImage(imageViewItem.DisplayName);
				ImageData imageData = null;
				imageData = ((imageViewItem2.DisplayObject == null) ? ((imageViewItem2.DisplayValue as IVmIO).GetCombinationValueByType(uint.MaxValue) as ImageData) : ((imageViewItem2.DisplayObject as SunEyeVision.SourceParameter.Object).GetValue(uint.MaxValue) as ImageData));
				ParentUI.AddCheckImage(imageData, imageViewItem2.DisplayName);
				imageViewItem2.IsBackgroundImage = false;
				imageViewItem.IsBackgroundImage = true;
				if (imageViewItem != SelectedImage)
				{
					SelectedImage = imageViewItem;
				}
				else
				{
					foreach (Image checkImage in ParentUI.checkImageList)
					{
						checkImage.Visibility = Visibility.Visible;
					}
				}
			}
			RecordCheckedImages();
		}
	}

	public void SetBackgoundImage(object param)
	{
		ClickImageCommandExecute(param);
	}

	public virtual void Dispose()
	{
		DeInit();
		SelectedImage = null;
		SelectedInputImage = null;
	}
}
