using SunEyeVision.Plugin.Wpf.Native.Display.SourceControls;
using SunEyeVision.Plugin.Wpf.Native.Input.SourceControls;
using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls;
using SunEyeVision.Plugin.Wpf.Native.Numeric.Presentation.Controls;
using SunEyeVision.Plugin.Wpf.Native.Display.PresentationControls.PropertyGrid.Editors;
using SunEyeVision.Plugin.Wpf.Native.Numeric.Presentation.Controls.PropertyGrid.Editors;
using System.Windows;using System.Windows.Controls;using System.Windows.Media;namespace SunEyeVision.Plugin.Wpf.Native.Display.SourceControls;
public partial class SourceColorPalette:UserControl{public event Action<string>? Selected;public SourceColorPalette(){InitializeComponent();AddHandler(Button.ClickEvent,new RoutedEventHandler((s,e)=>{if(e.OriginalSource is Button b&&b.Background is SolidColorBrush c)Selected?.Invoke(c.Color.ToString());}));}}
