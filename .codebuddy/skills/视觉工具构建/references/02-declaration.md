# 02 声明包：`modules/<分类>/<工具>/` 六个文件

> 声明包 = 工具对框架的全部"接口"。**工具程序集里没有 UI，也没有端口定义**；
> 端口、参数默认值、参数页、结果显示、工具箱条目全在这里。
> 目录名、文件名、内部 `ModuleName` 三者必须一致（框架按同名规则拼路径）。

## 1 文件清单与职责

| 文件 | 根元素 | 决定 |
|---|---|---|
| `<工具>.xml` | `ParamRoot` | 端口（Input/Output）+ 模块基础信息 |
| `<工具>Algorithm.xml` | `AlgorithmParamList` | 参数默认值 |
| `<工具>AlgorithmTab.xml` | `AlgorithmTabRoot` | 参数页页签/分组/控件/底栏按钮 |
| `<工具>Display.xml` | `ParamRoot` | 结果树与图像叠加的呈现映射 |
| `ToolItemInfo.xml` | `ToolBoxItemData` | 工具箱条目与实例化类型 |
| `Librarys.Config` | — | 模块级加载配置：内容为工具 dll 文件名（每行一个，如 `SunEyeVision.Tool.Binary.dll`）；**宿主目录**的同名文件才是冻结文件，改前沟通 |

图标：`<工具>_NormalLogo.png`、`<工具>_StateLogo.png`、`<工具>ImageEnable.png`（节点与工具箱）。

**分类根目录（新建分类时必带）**：`modules/<分类>/ToolGroup.xml`（`name` + `priority`）以及
`<分类>ImageEnable.png` / `<分类>ImageHover.png`。缺 `ToolGroup.xml` 时整类不会出现在工具箱（`ToolBoxData.LoadData` 只认带该文件的目录）。

**模块路径登记（漏了节点必坏）**：在 `host/SunEyeVision.Host/ModulePathGenerate.txt` 增加一行
`<工具> # Modules\<分类>\<工具> # NORMAL`（图像源类用 `# IMAGE`）。该文件是 `SevModule.ModuleDir` 的唯一来源
（`SevSolution` 静态构造按行读入）；漏登记会表现为：节点无图标、状态条红色、参数页弹「模块XML缺失」。

## 2 `<工具>.xml` — 端口声明

```xml
<ParamRoot>
  <Categorys>
    <Category Name="Base">
      <Items>
        <String Name="ModuleName"><CurValue>ContourMatch</CurValue></String>
        <Bool Name="IsLoalModule"><CurValue>0</CurValue></Bool>
        <!-- ModuleViewMode / ModuleDisplayName / ModuleHelp / IsSaveTabXml … -->
      </Items>
    </Category>
    <Category Name="Input">
      <Items>
        <Filters>
          <Filter Name="InputImage">…
            <Combination Name="InImage">…</Combination>
          </Filter>
        </Filters>
      </Items>
    </Category>
    <Category Name="Output">…同理…</Category>
    <Category Name="TransmitInfo">…</Category>
  </Categorys>
</ParamRoot>
```

规则：

1. **端口名一个都不能改**：`ExecuteModule()` 按 `Inputs["InputImage"].Children["InImage"]` 取值的字符串就是这里。
2. `Combination` 可递归嵌套；代码里 `Children[名]` 逐层取到叶子。
3. 新增端口 = 改这个文件 + 改代码取值 + 改 `Display.xml`（三处同批改，否则结果不显示）。

## 3 `<工具>Algorithm.xml` — 参数默认值

```xml
<AlgorithmParamList>
  <ParamItem><Name>MinScore</Name><DefaultValue>0.5</DefaultValue></ParamItem>
</AlgorithmParamList>
```

规则：

1. 这里是**默认值唯一来源**（`SevModuleDeclaration.GetDefaultParams`）。
2. 代码里读参数用 `Params["MinScore"]`；**不要**在代码里另写一套默认值，否则声明缺失被掩盖。
3. `AlgorithmTab.xml` 里带 `Name` + `DefaultValue` 的元素、以及 `Group.xml` 里公共分组的默认值，
   框架会在创建时补齐（`SevModuleDeclaration.cs:81` `GetDeclaredDefaults`）；同名时以哪份为准需按实际现象验证，不要拍脑袋。

## 4 `<工具>AlgorithmTab.xml` — 参数页

结构：

```xml
<AlgorithmTabRoot>
  <Tabs>
    <Tab Name="Tab_Basic Params">
      <Categorys>
        <GroupLinkItem Name="ImageSourceGroup"><LinkName>ImageSourceGroup</LinkName></GroupLinkItem>
        <Category Name="Tab_ROI Area" CanTriggerRun="TRUE"><Items>…</Items></Category>
      </Categorys>
    </Tab>
    <Tab Name="Tab_Run Params">…</Tab>
    <Tab Name="ResultShow">…</Tab>
  </Tabs>
  <BottomExcuteButtons>…</BottomExcuteButtons>
</AlgorithmTabRoot>
```

规则：

1. **页签集合以原厂为准**：图像处理类通常 3 个页签（`Tab_Basic Params`/`Tab_Run Params`/`ResultShow`）；
   测量类在原厂基础上多 `DataSource`、`Tab_Line 1 Input`、`Tab_Line 2 Input` 等分组；匹配类多 `Tab_Feature Template`。
   照原厂抄，不要按"本方习惯"合并页签。
2. **分组复用走 `GroupLinkItem`<br>`LinkName`**：公共分组定义在 `Modules/Group.xml`（`GroupsRoot.cs:36` 加载），
   工具里不要复制一份分组内容——复制会造成两处不一致。
3. **控件元素类型必须有对应行类**：`framework/SunEyeVision.XmlParser/Apps.XmlParser.ParamTab/` 下每个行类负责一种元素
   （`Enumeration`/`Integer`/`Float`/`Boolean`/`RadioSelecterEx2`/`ROISelecter`/`SelectType`/`BottomExcuteButtons`…）。
   要用的元素类型在目录里没有对应实现 → 属框架层缺口，先补框架，**不许**在工具里自造控件。
4. 元素上的 `CurValue` 只是界面初值；语义默认值以 `Algorithm.xml` 为准，两者不一致会表现为"界面上是一个值、算法里是另一个值"。

## 5 `<工具>Display.xml` — 结果呈现

```xml
<ParamRoot>
  <Categorys>
    <Category Name="Display" okcolor="#7cfc00" ngcolor="#ff0000">
      <Items>
        <Object Name="Feature Match Result" Type="rect" …>
          <Features>
            <Feature Name="CenterX" Mapping="MatchBoxCenterX" ArrayMatch="true"/>
          </Features>
        </Object>
      </Items>
    </Category>
  </Categorys>
</ParamRoot>
```

规则：

1. `Mapping` 必须等于 `<工具>.xml` 里的**输出端口叶子名**（`MatchBoxCenterX`），否则订阅不到、图不显示。
2. `Type` 决定渲染方式（`image`/`rect`/`outlinepoint`/`line`/`circle`…）；`ArrayMatch="true"` 表示对应数组结果。
3. `okcolor`/`ngcolor` 保留原厂值；工具层不自定义颜色。
4. 结果树列与分组也来自这里，不要另建结果类。

## 6 `ToolItemInfo.xml` — 工具箱条目

```xml
<ToolBoxItemData>
  <name>ContourMatch</name>
  <priority>0</priority>
  <toolTip>ContourMatch</toolTip>
  <helpUrl>GUID-…</helpUrl>
  <customInstanceFullName>SunEyeVision.Tool.ContourMatch.ContourMatchModule</customInstanceFullName>
</ToolBoxItemData>
```

规则：

1. `customInstanceFullName` 可省略：省略时框架按 `{Info}Cs` 程序集找第一个 `ISevModule` 类型，用 **单参构造** `(object param)` 创建（`ToolBoxItemData.cs:281-315`）；写了该字段则用 `(object param, string typeName)` 两参构造。当前三个已迁移工具都走省略分支，构造函数写 `(object param)`，不要加可选参数。
2. `name` 与目录名、`ModuleName` 参数值保持一致。
3. 分类归属由**父目录名**决定（`modules/Location/ContourMatch/` → 工具箱 Location 分类）。

## 7 声明包验收（静态，不需要启动程序）

```powershell
$t = "modules\Location\ContourMatch"
# 1 六个文件齐全
Get-ChildItem $t | Select-Object Name
# 2 端口名与代码取值一致（人工核对 ExecuteModule 里的字符串）
Select-String -Path "$t\ContourMatch.xml" -Pattern 'Name="(Input|Output)\w*"'
# 3 Display.Mapping 全部能在 <工具>.xml 的输出叶子名里找到
[xml]$d = Get-Content "$t\ContourMatchDisplay.xml"
$d.SelectNodes('//Feature[@Mapping]') | ForEach-Object { $_.Mapping }
```
