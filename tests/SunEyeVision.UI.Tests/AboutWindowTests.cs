using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SunEyeVision.Foundation.Versioning;
using SunEyeVision.UI.Shell.Windows;
using SunEyeVision.UI.Themes.Base;
using Xunit;

namespace SunEyeVision.UI.Tests;

public sealed class AboutWindowTests
{
    [Fact]
    public void Information_uses_running_build_metadata_and_real_environment()
    {
        var info = new AboutSoftwareInformation();
        Assert.Contains(info.Rows, row => row.Label == "产品名称" && row.Value == "SunEyeVision");
        Assert.Contains(info.Rows, row => row.Label == "程序目录" && row.Value == AppContext.BaseDirectory);
        Assert.Contains(info.Rows, row => row.Label == "发布日期" && row.Value == AppVersionInfo.ReleaseDate);
        var version = AppVersionInfo.Channel == "stable" ? AppVersionInfo.Product : AppVersionInfo.Product + "_" + AppVersionInfo.Channel;
        Assert.Contains(info.Rows, row => row.Label == "发布版本" && row.Value == version);
        Assert.All(info.Rows, row => Assert.False(string.IsNullOrWhiteSpace(row.Value)));
        Assert.Contains("代码基线", info.ToDiagnosticText());
        Assert.Contains("未提交修改", info.ToDiagnosticText());
    }
}
