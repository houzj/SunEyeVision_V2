using Xunit;

// WPF 的主题字典（themes/generic.xaml）缓存按程序集进程级共享，不允许两个 UI 线程同时实例化
// 同一套主题控件。本项目的用例各自起 STA 线程，因此必须串行执行，否则会在
// Freezable.IsSealed / Freezable.VerifyAccess 处抛"调用线程无法访问此对象"。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
