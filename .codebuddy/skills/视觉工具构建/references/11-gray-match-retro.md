# 11 灰度匹配七连坑复盘（2026-12-15 完整案例）

> 这是 SKILL.md §14 的详细版。§14 是速查表，本文保留**证据链、判断逻辑、走过的弯路**，
> 供下次遇到"照搬原厂后出问题""多工具同类症状""改了不生效"时对照。
> 全部结论均有反编译文件:行号或运行时日志支撑，不凭印象。

## 背景

灰度匹配 VA 工具从"参数页按钮显示英文 Confirm"开始，一路修到"结果面板状态变 1;1"，
连续七个问题，横跨**工具层声明/资源**与**框架层输入读取/结果回灌**。
七个都经历过"先静态猜错方向 → 运行时日志或反编译定位 → 对照原厂 → 修复"的过程。

## 七连坑全景

| # | 现象 | 真因（证据） | 层 | 修复 |
|---|---|---|---|---|
| 1 | 底部按钮显示 "Confirm" 而非"确定" | `GMVABottomCommand` 无 DataTemplate，落 Default 直绑 DisplayNameA 显示 XML 原文 | 工具层资源 | 在 FeatureMatchUI 那份 ParamUserControlDataTemplate.xaml 补模板 |
| 2 | 新建未训练模板整行红框 | 缺 PointsNums 分支本仓 `throw NotSupportedException`；原厂 `FeaturepatMatchConfigPanalDataBase.cs:112` 降级空集返回成功 | 工具层 | 降级空集合，真损坏仍报错 |
| 3 | 训练成功但运行报"没有模型数据"，红节点 | 原厂方案只存界面条目(BasicData+CurImageData)无 CandidateData；轮廓有 `ContourTemplateModelRebuilder` 兜底，灰度缺 | 工具层 | 新增 `GrayMatchTemplateModelRebuilder`，执行期重建 NCC 模型+缓存 |
| 4 | 图像源正常出图，灰度VA 报"未取到输入图像" | 只读 `as ImageData`；上游走 chunk(共享内存)时 null。原厂平台层 `VmModule.cs:4631 GetVmIOImageValue` 统一还原 chunk | 框架层 | 基类 `SevModule.ReadInputImageValue` 一处实现，35 工具改一行调用 |
| 5 | 匹配框旋转方向与物体相反 | HALCON `find_ncc_model` 角度 Y 下/逆时针为正；渲染层顺时针为正，直接透传即反。轮廓 `ContourMatchAlgorithm.cs:532 MinimumAreaBox` 注释明写此结论 | 工具层 | `BoxAngleDeg = -AngleDeg`，框中心偏移同取反角 |
| 6 | 模块执行失败 `input string 'true' was not in a correct format` | SubPixel 从 bool 改 0/1/2，代码改 `ParseInt`，`IMVSGrayMatchModuVAAlgorithm.xml` 默认值还是 `true` | 工具层声明 | 默认值改 `1` |
| 7 | 单节点正常，加下游后上游"状态/耗时"变 `1;1` | 下游取输入触发上游 `RefreshResult()` 二次回灌；静态 `SevIO.SetValueFromServer(SevIO io,..)` 未清 `_valueList`，走 Add 累积。原厂靠 `VmSolution.SetValue:4255` 清空判据 | 框架层 | 静态版写前 `io.ClearValueList()` |

## 逐个判断逻辑（为什么这样定位）

### 坑1 Confirm 英文 — "改了不生效 = 走了另一条路径"
- 反复改 Lang 字典/en-us.xaml 无效；在 `Lang:ResourceBinding.Convert` 加全局探针，
  发现轮廓按钮触发、灰度按钮**不触发** → 灰度按钮根本不走 ResourceBinding。
- 真相：ParamUserControl 按**内容对象所在程序集**加载 DataTemplate。
  XmlUi 里有 GMVABottomCommand 模板也没用，运行时加载的是 FeatureMatchUI 那份字典，
  里面缺这个 key → 落 Default 模板直绑 DisplayNameA → 显示 XML 原文 "Confirm"。
- 教训：探针不触发本身就是根因线索；字典加载看对象程序集，不是全局搜名字。

### 坑2 红框 — 同一份 XAML，差异在数据源
- 本仓与原厂 featurematchconfigpanal.xaml 逐行一致（231行，仅命名空间差异），
  红框来自 `IsCorrect=false` 的 DataTrigger（:194）。
- 差异在 `GetModelUIDataByModelName` 缺 PointsNums 分支：原厂降级空集，本仓 throw。
- 教训：XAML 一致但表现不同 → 查绑定的数据，别改 XAML。

### 坑3 无结果 — 轮廓早有答案，灰度照搬即可
- 日志显示模型缩略图生成但 CandidateData 无写入证据。
- 轮廓 `ContourTemplateModelRebuilder` 已从 BasicData+CurImageData 重建形状模型。
- 灰度照此实现 NCC 版：模板图+ROI+建模参数 → `HalconNccMatchModel.Create` → NCC 容器，缓存。
- 参数解析做容错（缺失回退 auto/-45~45/2°），模板图/ROI 缺失才返回 null。

### 坑4 传图 — 用户直觉"传图有问题"是对的，但我最初归错了层
- 日志铁证：图像源成功解码缩略图，灰度VA 仍 null。
- 原厂：`VmModule.GetVmIOImageValue:4631` 框架层统一还原 chunk。
- **走过的弯路**：先逐工具给 35 个补 chunk 兼容（4 个 agent 并行复制 40 行/工具）。
  用户质疑"每个工具写一遍？原厂不可能这么傻逼" → 立即停掉 agent、git checkout 回退 26 个文件，
  改为基类一处 `ReadInputImageValue` + 35 工具各一行。140/140 工具继承 SevModule，零摩擦调用。
- 教训："很多工具都有这问题"≠逐工具修，先问能否框架层一处解决。

### 坑5 框转向 — 坐标系转换的权威结论在原厂注释里
- 用户提示"轮廓匹配遇到过同样问题" → 查轮廓 `MinimumAreaBox` 注释：
  "HALCON 的角度按其坐标系定义，与渲染侧是否同号取决于其轴方向，直接透传会出现框转向反了"。
- 灰度VA/GrayMatch 正是 `BoxAngleDeg = match.AngleDeg` 直接透传 → 取反修复。
- 区别：轮廓有轮廓点可算最小外接框角度；NCC 无轮廓点只能取反位姿角。两个量口径不同。

### 坑6 SubPixel — 参数类型改了，声明没跟上
- 日志 `The input string 'true' was not in a correct format` + 堆栈指向 Publish 前。
- 全局搜发现 `ParseInt("SubPixel")`，而 XML 默认值 `true` → int.Parse 抛异常。
- 教训：bool↔int 变更必须全链路核对（声明默认值 ↔ 解析函数）。

### 坑7 结果 1;1 — "改了不生效"的又一个典型
- 用户纠正我跑偏："是图像源节点有两个值，跟匹配有毛的关系" → 回到图像源本身。
- 现象：图像宽度单值(走 GetLatestResult 读端口当前值)，状态/耗时双值(走结果回调)。
- 原厂对照：`VmSolution.SetValue:4255` 清空判据 + `VmIO.SetValueFromServer`(不清，靠判据)。
  本仓：有实例版和静态版两个同名 `SetValueFromServer`，之前只在**实例版**加了 `_valueList.Clear()`，
  但回调实际走**静态版** `SevSolution.cs:5052 → SevIO.SetValueFromServer(io,..)` → 兜底没生效。
- 修复：静态版写前 `io.ClearValueList()`。用户验证"现在只有一个了"。

## 三条方法论（本次最大收获）

1. **先判断层，再动手**。多工具同类症状 → 框架层；单工具特有 → 工具层。说不 clear 就加日志。
2. **"对标原厂"必须有反编译证据**。本次曾误称 Confirm 是"对标原厂"，
   实际原厂工具是 C++ 不可见；正确说法是"还原逻辑对标原厂平台层 GetVmIOImageValue"。
   任何"原厂也这样"的判断都要给 decompiled 文件:行号。
3. **改了不生效 = 走的是另一条路径**。加全局探针放最上层公共入口，一次覆盖所有调用方。
   定位后用 `git diff` 确认只留真修复、清掉所有试验改动（本次试错回退了 26 个文件）。

## 遗留隐患（未修，等触发）

- **33 个历史自带 chunk 副本工具**（Caliper/CircleFind/LineFind/RectFind/MarkFind/AngleBisectorFind...）
  的 `ReadLeafInt` 仍用 `ExecuteCount`，与 BlobFind 修前同款轮次错位隐患
  （日志：`请求轮=0 端口轮=15 上游轮=14 → GetValue 计数拒绝 → null`）。
  BlobFind 已单独修（主图加 uint.MaxValue 兜底 + ReadLeafInt 改 uint.MaxValue）。
  其余哪个爆了按 BlobFind 同款修，或统一批量处理。
- 更彻底的方案：让这 33 个也改用基类 `ReadInputImageValue`（但它们有掩膜/多输入变体，需逐个评估）。
