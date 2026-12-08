using Xunit;

// 网关运行时与写服务都是进程级单例（Init/DeInit 会启停服务、改端口文件），
// 用例并行会互相停掉对方依赖的服务，这里统一串行。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
