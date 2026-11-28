# CadBridger

> 面向 AutoCAD 的桥梁构件参数化三维建模插件：参数驱动、块级复用、实时改型。

CadBridger 是一个基于 **.NET 10 + WPF + AutoCAD .NET API** 的桥梁建模工具。它把常见的桥梁构件封装成可视化参数模型，在 AutoCAD 中一键生成三维实体，并通过项目树、属性编辑器和日志面板完成构件的集中管理与联动修改。

当前已实现 **T 梁** 与 **柱式墩** 两类构件的参数化建模，并提供可复用的 CAD 二次开发工具层，便于继续扩展其他桥梁构件。

---

## 功能特性

### 参数化构件建模

- **T 梁**
  - 梁体：支点段、变截面过渡段、跨中段
  - 翼缘板、承托、腹板、马蹄
  - 中横隔板、端横隔板
  - 顶面湿接缝、横隔板湿接缝
  - 支持多片梁布置与变截面参数控制
- **柱式墩**
  - 盖梁及倒角
  - 抗震挡块
  - 支座、垫石、橡胶垫
  - 墩柱、系梁
  - 承台、桩基
- **交互式放置**：确定参数后通过 Jig 实时预览，在绘图区点选插入位置。
- **块定义复用**：每个构件对应一个块定义，放置出的每个实例都是块参照；修改构件参数会重建块定义，所有实例同步更新。

### 可视化管理

- **项目管理器**：树形展示柱式墩、T 梁及其实例，构件与实例均提供右键菜单。
- **属性编辑器**：选中图形中的块参照，或点击项目树中的构件节点，即可查看并修改参数；无有效选中时显示空面板。
- **日志面板**：记录初始化、命令执行、模型更新和异常信息，方便定位问题。
- **构造图绘制**：T 梁支持一键绘制支点 / 跨中位置的截面构造图，自动生成中心线、轮廓、填充和尺寸标注。

### CAD 基础设施

- 自动初始化常用图层、线型和标注样式。
- 提供几何、实体、块表记录、数据库、Jig、视图等通用 CAD 工具方法。
- 通过块定义扩展字典持久化构件类型与参数，数据随 DWG 文件保存。

---

## 技术栈

| 类别 | 说明 |
| --- | --- |
| 运行平台 | AutoCAD 2026（x64） |
| 目标框架 | `net10.0-windows` |
| UI 技术 | WPF + WinForms `ElementHost` + AutoCAD `PaletteSet` |
| MVVM | CommunityToolkit.Mvvm 8.4.2 |
| CAD API | `accoremgd.dll`、`acdbmgd.dll`、`acmgd.dll` |
| 解决方案 | `CadBridger.slnx`，仅 x64 平台 |
| 构建输出 | `Output\x64\Debug\net10.0-windows\` |

---

## 解决方案结构

```text
CadBridger/
├─ CadBridger.slnx                  # 解决方案入口
├─ Core/                            # 宿主与入口层（CadBridger.Core）
│  ├─ Main.cs                       # IExtensionApplication：注册 CAD 事件、创建面板
│  ├─ CommandManager/               # CAD 命令声明、命令处理器接口
│  ├─ EventManager/                 # CAD 事件分发、事件处理器接口
│  └─ ElementHostManager/           # PaletteSet + ElementHost 面板管理
├─ Tool/                            # 业务实现层（CadBridger.Tool）
│  ├─ Main.cs                       # IExtensionApplication：装配业务、初始化面板
│  ├─ Bridge/
│  │  ├─ Base/                      # 构件基类、构造图数据容器
│  │  ├─ Beam/Tbeam/                # T 梁模型、几何生成、命令、增改界面
│  │  └─ Pier/ColumnPier/           # 柱式墩模型、几何生成、命令、增改界面
│  ├─ BridgeManager/                # 项目树、节点右键菜单、实例管理
│  ├─ PropertiesEditor/             # 属性编辑器宿主与空视图
│  ├─ Loger/                        # 日志面板
│  ├─ CommandManager/               # ICommandManagerHandler 实现
│  ├─ EventManager/                 # IEventManagerHandler 实现
│  ├─ Tool/CadTool/                 # 通用 CAD 工具（几何 / 实体 / 配置 / 交互）
│  └─ Styles.xaml                   # 全局 WPF 样式
├─ TestTool/                        # 开发辅助（CadBridger.TestTool）
│  └─ TestTool.cs                   # LOAD_DLL：按字节加载 Core/Tool 并重新初始化
└─ Output/                           # 构建产物目录
```

### 分层关系

```text
AutoCAD
   │
   ├─ CadBridger.Core
   │    ├─ Main（IExtensionApplication）
   │    ├─ CommandManager ── 命令入口 + ICommandManagerHandler
   │    ├─ EventManager   ── CAD 事件桥接 + IEventManagerHandler
   │    └─ ElementHostManager ── PaletteSet / ElementHost
   │
   ├─ CadBridger.Tool（引用 Core）
   │    ├─ Main（IExtensionApplication）
   │    ├─ Bridge/          构件模型与建模算法
   │    ├─ BridgeManager/   项目树
   │    ├─ PropertiesEditor/
   │    └─ Loger/
   │
   └─ CadBridger.TestTool（不引用 Core/Tool）
        └─ LOAD_DLL
```

`Core` 只定义命令与事件的处理器接口，不直接依赖 `Tool`；`Tool` 实现接口并在初始化时注册。这样宿主层与业务层解耦，新增业务功能时无需改动命令入口。

---

## 环境要求

- Windows 10 / 11 x64
- AutoCAD 2026（需要其 .NET 托管程序集）
- .NET 10 SDK
- 支持 `.slnx` 的 Visual Studio（推荐使用最新版本）或 .NET CLI
- 已安装 .NET 桌面开发工作负载（WPF / WinForms）

> 项目目标框架为 `net10.0-windows`，请确保实际加载插件的 AutoCAD / .NET 运行环境能够加载该框架的程序集。

---

## 构建

### 1. 配置 AutoCAD API 引用

三个项目均以相对路径引用 AutoCAD 托管程序集：

```xml
<HintPath>..\..\..\..\Learning\modeling\AutoCAD\AutoCAD 2026\accoremgd.dll</HintPath>
```

该路径是开发机上的本地目录结构。克隆仓库后，请把以下文件中的 `HintPath` 改为本机 AutoCAD 2026 安装目录：

- `Core/CadBridger.Core.csproj`
- `Tool/CadBridger.Tool.csproj`
- `TestTool/CadBridger.TestTool.csproj`

AutoCAD 2026 的托管程序集通常位于类似 `C:\Program Files\Autodesk\AutoCAD 2026\` 的目录下。

### 2. 编译

使用 Visual Studio 打开 `CadBridger.slnx`，选择 `Debug | x64` 构建；或使用命令行：

```powershell
dotnet build CadBridger.slnx -c Debug -p:Platform=x64
```

### 3. 构建产物

```text
Output\x64\Debug\net10.0-windows\
├─ CadBridger.Core.dll
├─ CadBridger.Tool.dll
├─ CadBridger.TestTool.dll
└─ ...（依赖程序集）
```

`Output/` 为构建产物目录，不建议提交到版本库。

---

## 加载到 AutoCAD

### 常规加载（完整功能）

在 AutoCAD 命令行中依次执行 `NETLOAD`，先加载 `Core`，再加载 `Tool`：

```text
命令: NETLOAD
选择程序集: ...\Output\x64\Debug\net10.0-windows\CadBridger.Core.dll

命令: NETLOAD
选择程序集: ...\Output\x64\Debug\net10.0-windows\CadBridger.Tool.dll
```

两个程序集都实现了 `IExtensionApplication`：

- `CadBridger.Core.Main`：注册文档事件、创建三个面板容器。
- `CadBridger.Tool.Main`：注册命令与事件处理器、填充面板内容、初始化图层 / 线型 / 标注样式。

### 开发期热加载（可选）

修改 `Tool` 代码后，可借助 `CadBridger.TestTool` 避免反复重启 AutoCAD：

```text
命令: NETLOAD
选择程序集: ...\Output\x64\Debug\net10.0-windows\CadBridger.TestTool.dll

命令: LOAD_DLL
```

`LOAD_DLL` 会从 `TestTool` 所在目录读取 `CadBridger.Core.dll` 和 `CadBridger.Tool.dll`，终止上一次加载的 `Tool` 应用实例，然后重新创建并初始化 `CadBridger.Tool.Main`。

> `TestTool` 按自身所在目录解析依赖，因此三个 DLL 必须位于同一输出目录。

---

## 快速上手

### 1. 创建柱式墩

```text
命令: ADD_COLUMN_PIER
```

1. 在弹出的参数对话框中填写盖梁、挡块、支座、墩柱、系梁、承台、桩基等参数。
2. 点击“确定”。
3. 在绘图区移动鼠标预览，点选插入位置。

### 2. 创建 T 梁

```text
命令: ADD_TBEAM
```

1. 在参数对话框中设置跨径、梁高、梁片数、翼缘板、腹板、马蹄、横隔板等参数。
2. 点击“确定”。
3. 在绘图区点选插入位置。

### 3. 管理构件与实例

- 左侧“项目管理器”按 **柱式墩 / T 梁 / 桥梁** 分组展示构件。
- 每个构件下列出已插入的块参照实例。
- 构件节点右键菜单：
  - **添加实例**：复用当前块定义，再放置一个实例。
  - **绘制 T 梁构造图**（仅 T 梁）：生成支点 / 跨中截面构造图，包含中心线、轮廓、填充与尺寸标注。
- 实例节点右键菜单：
  - **定位实例**：选中并缩放至该实例。
  - **删除实例**：从图形中删除块参照。
- “桥梁”节点为后续桥梁级组织预留。

### 4. 修改参数

- 在图形中选中一个构件块参照，或点击项目树中的构件节点。
- 右侧“属性编辑器”会加载对应参数面板。
- 修改数值并让输入框失去焦点后，构件几何会自动重建。
- 由于修改的是块定义，同一构件的所有实例会同步更新；构件类型与最新参数会写回 DWG。

### 5. 查看日志

底部“日志”面板会记录：

- 插件初始化与配置初始化
- 命令执行结果
- 构件更新过程
- 捕获到的异常及堆栈信息

---

## 命令一览

| 命令 | 所在程序集 | 说明 |
| --- | --- | --- |
| `SHOW_VIEWS` | CadBridger.Core | 显示项目管理器、属性编辑器、日志面板 |
| `ADD_COLUMN_PIER` | CadBridger.Core | 新建柱式墩：参数对话框 → Jig 预览 → 放置 |
| `ADD_TBEAM` | CadBridger.Core | 新建 T 梁：参数对话框 → Jig 预览 → 放置 |
| `LOAD_DLL` | CadBridger.TestTool | 开发期重新加载 Core/Tool 并初始化 Tool 主程序 |

---

## 设计说明

### 参数化建模流程

```text
参数模型（TbeamModel / ColumnPierModel）
        │
        ▼
几何生成（TbeamModelingTool / ColumnPierTool）
        │  生成 Solid3d、Polyline、Region、Dimension
        ▼
Jig 预览与定位（DrawJigInMove）
        │
        ▼
创建块定义（BlockTableRecord）
        │  写入 TYPE / INFO 扩展字典
        ▼
插入块参照（BlockReference）──▶ 项目树 / 属性编辑器
        │
        ▼
修改参数 ──▶ 重建块定义实体 ──▶ 所有实例同步更新
```

### 数据存储

构件信息保存在 DWG 的块定义扩展字典中，不依赖外部数据库：

| 存储位置 | 键 | 内容 |
| --- | --- | --- |
| 块定义扩展字典 | `TYPE` | 构件类型：`TBEAM` 或 `COLUMN_PIER` |
| 块定义扩展字典 | `INFO` | 按固定顺序序列化的构件参数（`ResultBuffer`） |

项目树每次刷新时遍历块表，读取 `TYPE` 判断构件类型，再由对应工具类还原参数模型。重新打开或切换图纸时，视图会基于当前文档重新初始化。

### 图层与样式

插件初始化时会确保以下 CAD 资源存在：

- 线型：`CONTINUOUS`、`CENTER`、`DASHED`
- 图层：`MODEL_SPACE_3D`、`STRUCTURE_CONTINUOUS`、`STRUCTURE_DASHED`、`STRUCTURE_FILL`、`CENTER`、`DIM`
- 标注样式：`标注样式`

构造图中的中心线、轮廓线、虚线、填充和尺寸会分别放入对应图层。

---


