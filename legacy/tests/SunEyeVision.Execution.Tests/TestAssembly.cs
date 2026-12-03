using Xunit;

// 运行态存活计数是进程级静态量：并行执行时别的用例的批次/引擎会让"归零/回到基线"断言随机失败。
// 本工程用例总量小（33 条、合计约 0.2 秒），串行执行的代价可以忽略。
[assembly: CollectionBehavior(DisableTestParallelization = true)]
