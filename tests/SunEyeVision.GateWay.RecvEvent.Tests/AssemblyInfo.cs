using Xunit;

// 网关运行时是进程级单例（Init/DeInit 会重建模块表与传输），用例并行会互相清掉对方的状态，这里统一串行。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
