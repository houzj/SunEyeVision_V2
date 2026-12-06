using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Media;

namespace SunEyeVision.Frontend.Controls;

public class BaseHelpWindow : TransitBaseWindow
{
	public static readonly DependencyProperty HelpPathProperty = DependencyProperty.Register("HelpPath", typeof(string), typeof(BaseHelpWindow), new PropertyMetadata(""));

	public static readonly DependencyProperty HelpDocTypeProperty = DependencyProperty.Register("HelpDocType", typeof(HelpDocType), typeof(BaseHelpWindow), new PropertyMetadata(HelpDocType.DocType_Chm));

	public static Hashtable HtmlGuidTokens => new Hashtable
	{
		{ "法律声明", "GUID-0ACFF632-6AAA-4B04-85F5-D2651FD4CA16" },
		{ "前言", "GUID-F24A19BD-F61B-4E2E-AA94-9CCFE2D77086" },
		{ "符号约定", "GUID-5827F0AA-E968-4853-A982-EC13D7A93F32" },
		{ "更新日志", "GUID-FE71C34F-8AB2-438E-B9B8-2CAF868DC780" },
		{ "产品简介", "GUID-BEF858A7-23F5-4054-A938-9DC0974B199B" },
		{ "文件结构", "GUID-42190FC1-E936-4126-B103-F9B874E3B775" },
		{ "运行环境", "GUID-E2986C69-82D5-4CC3-A291-0B998BC51224" },
		{ "快速入门", "GUID-395C88E7-5834-4EDA-A34B-2FC8A0AE56BA" },
		{ "了解基础信息", "GUID-FCD6E2DD-30FB-41CF-81D9-E3F12CDDDEBE" },
		{ "了解核心术语", "GUID-098F015C-7E1D-4167-9A4A-8DEE6F70B398" },
		{ "了解主要界面", "GUID-F70128F1-EAF5-416B-AA07-1E23A2547C3C" },
		{ "搭建首个方案", "GUID-A2A02E42-74A1-4282-B931-B51FB88AC6A3" },
		{ "新建产品", "GUID-2FC4F22D-EE83-49A2-8515-392670230018" },
		{ "配置硬件", "GUID-187F0AA9-F9D5-41FE-A6C6-88804182EAF9" },
		{ "配置方案", "GUID-C5D73362-1881-4CB6-B7ED-C5393A927834" },
		{ "配置显示", "GUID-09262A39-6B3C-4D12-9F4C-C91410EA15DE" },
		{ "运行首个方案", "GUID-F747DD0E-FAA5-4A63-937C-BF6F19B95D1B" },
		{ "硬件配置", "GUID-E2DB6EAB-8D0D-48B6-A40C-ED5AEF74778D" },
		{ "相机配置", "GUID-D373BD79-6311-4ACC-8CC1-B108A7AB84F1" },
		{ "光源配置", "GUID-AF7C8598-3FFE-4677-AF4E-2731C6EE11EF" },
		{ "通信配置", "GUID-4430E76C-3109-4167-8026-FA774A0D85B8" },
		{ "心跳配置", "GUID-A714A2A0-D09C-458E-9E08-836D710C4706" },
		{ "方案配置", "GUID-2CEF61E9-34C4-4605-AB13-8EB5EB28A8BF" },
		{ "应用配置", "GUID-5C03C53F-FCE3-4246-873F-A0F9D7B5EDC6" },
		{ "检测项配置", "GUID-51EDB896-F21E-4520-B4EA-449F39855456" },
		{ "检测项创建", "GUID-678B45D6-9EFE-49E2-9189-C4300F68A567" },
		{ "视觉流程配置", "GUID-DB23BB80-0A96-4F5E-A856-10DBA222D0F4" },
		{ "输入配置", "GUID-32F1BD7E-E99F-437C-A9BB-73B1443D47A7" },
		{ "添加文本触发", "GUID-770CB92A-6F71-4E86-82F2-BD0E163DC60C" },
		{ "添加PLC触发", "GUID-F8526137-9CA8-468E-A578-F6400EA36E4B" },
		{ "添加硬触发", "GUID-834E17D0-DD16-41B8-BDB4-9CA466AE582F" },
		{ "配置输入", "GUID-C28F0CAB-1139-43EF-B501-189FE4F7082F" },
		{ "操作项配置", "GUID-E3833C29-1189-4C35-B4BF-1D91C4A5EC1C" },
		{ "输出配置", "GUID-FCD4AC65-DE73-4891-969A-4673EA6317E2" },
		{ "添加输出参数", "GUID-8CD45856-BFF6-4C6E-9479-F08229885CFA" },
		{ "配置通信输出", "GUID-376484F9-E868-4B97-B8FE-025A73DC7F94" },
		{ "渲染配置", "GUID-BBBC5A51-0ECA-4921-AC19-519DFD4DEFBA" },
		{ "显示配置", "GUID-E55B6E55-00A1-4F7E-898D-5B223B4BF5AB" },
		{ "显示配置界面", "GUID-BBA916BF-E696-428F-A7E0-DC7B11D777E0" },
		{ "布局设置", "GUID-A83D1234-5EA8-4531-BA19-F53306A164D5" },
		{ "基础设置", "GUID-7295C60B-8465-4218-A682-E16ED4A5EAB0" },
		{ "布局方案", "GUID-65CCE0A4-DDF1-4E20-8133-87CC3F84A2D9" },
		{ "其它配置", "GUID-FECA6D26-67CD-4BE4-8978-40762C56CAF5" },
		{ "视觉调试配置", "GUID-B06A1124-FF64-4ACC-990F-1064B4018FCA" },
		{ "数据查看配置", "GUID-69FE6D13-964B-4DF5-87A7-6658D3FC88E2" },
		{ "用户权限管理", "GUID-58B415C1-213C-4E86-A5EF-9DBF80722AEC" },
		{ "用户管理", "GUID-44E3FAA7-420A-4873-9F7A-602666EE794D" },
		{ "角色管理", "GUID-5B4B4556-74E5-4CBB-907E-893844F8318C" },
		{ "权限管理", "GUID-5E432194-240D-4DC4-85A6-4D1AACAB7F91" },
		{ "运行界面", "GUID-4602BF2A-68B1-44E0-9E82-5E4F059E88B8" },
		{ "图像界面", "GUID-40CBCD7C-4D7A-44F2-B7FE-56AAE29C26B5" },
		{ "测试面板", "GUID-8A3743BA-0814-4C93-BB8B-FA8A176D4919" },
		{ "日志面板", "GUID-A0FE40F6-C2F5-49B4-97AC-5E79B029CC98" },
		{ "菜单栏", "GUID-F6417095-6E9D-4386-9404-E5C4ADECCB00" },
		{ "文件", "GUID-53AA5309-D06C-485F-BDDA-3A9A4A3CB3B8" },
		{ "产品相关", "GUID-7E8CD35A-164B-40E6-87F7-0927BEB92166" },
		{ "示例相关", "GUID-A47FC2D7-DD2F-4015-A963-BE6D2AA700F1" },
		{ "备份管理", "GUID-96E93A18-0760-4AA8-BF48-51662E6BB1B7" },
		{ "参数", "GUID-3B15272D-DAAC-4B9B-928A-5B7327623D71" },
		{ "系统参数", "GUID-7091EF17-B9B9-4A1F-8AEE-82315C53F7E8" },
		{ "其它参数", "GUID-D06BE31F-7E34-4A78-BE04-937160248A4A" },
		{ "工单参数配置", "GUID-60DAC469-CE55-4A6C-8AAF-F3EC5D9F60FA" },
		{ "界面传图配置", "GUID-696E4282-A9A7-4240-983E-A7F63D52B75D" },
		{ "自定义参数", "GUID-066D87C9-C07E-4453-8CA8-FB7CC9A381B8" },
		{ "工具", "GUID-8B8FE8AA-5665-4EE2-B42E-23F2C7950AB1" },
		{ "硬触发工具", "GUID-9ACB5553-FD9F-42C8-9149-D8E3FAFE631F" },
		{ "通讯监控工具", "GUID-6E92EE4F-CE28-4667-8567-2F046FBB2B5C" },
		{ "日志收集工具", "GUID-27ECE744-4C91-4470-B472-F10B3155A555" },
		{ "点检调试工具", "GUID-1F998BE8-C7BA-419E-9A69-B133A0FD05E4" },
		{ "帮助", "GUID-9569AF71-3591-4E26-AFFE-14EC0E57E3BA" },
		{ "工具栏", "GUID-4E0961E2-25B8-4C1F-8A7B-69CDE30AD91A" },
		{ "产品列表", "GUID-FF65ADBC-7333-4A35-991D-3DBE4926765D" },
		{ "方案切换", "GUID-61D7CFE7-4EC3-4AFF-A0D0-2A31BC17B313" },
		{ "模式设置与切换", "GUID-C1825EBC-FBAD-4DA0-8B3F-F77EF31629A7" },
		{ "工艺参数工具", "GUID-049AEE13-CD20-4C52-B952-5A6E7930CF84" },
		{ "测量参数", "GUID-4E845C8A-93EF-4AD7-A5D4-106C6961D444" },
		{ "缺陷参数", "GUID-4F28C045-9A6C-4B09-A437-6BE20A8EE031" },
		{ "通用参数", "GUID-7D1BC9C2-104E-47EF-A2FD-5138FB8ED743" },
		{ "全局变量", "GUID-D2EE04B5-52B2-4BD2-9C72-7A5EC7A14937" }
	};

	public string HelpPath
	{
		get
		{
			return (string)GetValue(HelpPathProperty);
		}
		set
		{
			SetValue(HelpPathProperty, value);
		}
	}

	public HelpDocType HelpDocType
	{
		get
		{
			return (HelpDocType)GetValue(HelpDocTypeProperty);
		}
		set
		{
			SetValue(HelpDocTypeProperty, value);
		}
	}

	public bool IsPopClosingTips { get; set; }

	public BaseHelpWindow()
	{
		Grid grid = new Grid();
		TextBlock textBlock = new TextBlock();
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		textBlock.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
		textBlock.FontSize = 14.0;
		textBlock.FontFamily = new FontFamily("Microsoft YaHei");
		textBlock.SetBinding(TextBlock.TextProperty, "Title");
		textBlock.DataContext = this;
		textBlock.Margin = new Thickness(10.0, 6.0, 0.0, 7.0);
		textBlock.Foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 153, 153, 153));
		FWButton fWButton = new FWButton();
		fWButton.HorizontalAlignment = System.Windows.HorizontalAlignment.Right;
		fWButton.Style = (Style)new ResourceDictionary
		{
			Source = new Uri("/SunEyeVision.Frontend.Controls;component/Themes/Generic.xaml", UriKind.Relative)
		}["FW_WindowHelp_Button_Style"];
		fWButton.Click += Button_Click;
		grid.Children.Add(textBlock);
		grid.Children.Add(fWButton);
		TitleBar = grid;
		AllowsTransparency = false;
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = "";
			switch (HelpDocType)
			{
			case HelpDocType.DocType_Chm:
				text = "Help\\CHM\\GeneralFrameworkHelp.chm";
				Help.ShowHelp(null, text, HelpNavigator.KeywordIndex, HelpPath);
				break;
			case HelpDocType.DocType_Html:
			{
				string path = "Help\\HTML";
				text = ((string.IsNullOrEmpty(HelpPath?.Trim()) || !HtmlGuidTokens.Contains(HelpPath)) ? Path.Combine(path, "index.html") : Path.Combine(path, $"{HtmlGuidTokens[HelpPath]}.html"));
				Process.Start(text);
				break;
			}
			}
		}
		catch
		{
		}
	}
}
