using System;

namespace SunEyeVision.SourceCommon.Controls.Core.Media.Animation;

public delegate T IterativeAnimationEquationDelegate<T>(TimeSpan currentTime, T from, T to, TimeSpan duration);
