using System;
using HalconDotNet;

namespace SunEyeVision.HalAdapter
{
    /// <summary>
    /// 区域 → 掩膜图像（原厂「输出掩膜图像」的输出形态）。
    /// <para>
    /// 原件各模块的 <c>OutMask</c> 是同一种记录：<c>data</c>/<c>width</c>/<c>height</c>/<c>pixel-format</c>
    /// （见 <c>IMVSContourMatchModu.xml:152-159</c> 的 <c>&lt;Combination Name="OutputMask" Style="IMAGE"&gt;</c>），
    /// 生成方式就是把区域栅格成 255/0 的单通道 byte 图。
    /// </para>
    /// <para>
    /// 空区域给全黑图：<c>RegionToBin</c> 对空区域会失败，而掩膜输出的语义是"没有命中就是全黑"。
    /// </para>
    /// </summary>
    public static class HalMaskImage
    {
        /// <summary>把区域栅格成与给定尺寸一致的 8 位掩膜图（前景 255、背景 0）。</summary>
        public static HImage FromRegion(HRegion region, int width, int height)
        {
            ArgumentNullException.ThrowIfNull(region);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
            if (region.CountObj() == 0)
            {
                var black = new HImage();
                try { black.GenImageConst("byte", width, height); return black; }
                catch { black.Dispose(); throw; }
            }
            HOperatorSet.RegionToBin(region, out var binary, 255, 0, width, height);
            using (binary) return new HImage(binary);
        }
    }
}
