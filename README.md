# AIBridger

运行在 AutoCAD 中的 **AI 桥梁建模助手**。通过自然语言对话，调用 AI Agent 自动创建桥梁构件（T 形梁、柱式墩），并提供参数化的构件编辑面板。

- 目标平台：**AutoCAD 2026**（x64）
- 技术栈：**.NET 10**（`net10.0-windows`）、C#、WPF / WinForms、AutoCAD .NET API
- AI 能力：[Microsoft.Agents.AI](https://www.nuget.org/packages/Microsoft.Agents.AI) + OpenAI 兼容接口（当前接入 DeepSeek）

---

## 功能

| 功能 | AutoCAD 命令 | 说明 |
| --- | --- | --- |
| AI 对话建模 | `AI_CHAT` | 输入自然语言，AI 调用建模工具创建构件 |
| 新建 AI 会话 | `NEW_SESSION` | 重置对话上下文 |
| 设置 API Key | `SET_API_KEY` | 设置 AI 服务 API Key 并重新注册 Agent |
| 添加柱式墩 | `ADD_COLUMN_PIER` | 交互式创建柱式墩（盖梁、挡块、支座、墩柱、系梁、承台、桩基） |
| 添加 T 形梁 | `ADD_TBEAM` | 交互式创建 T 形梁（梁体、横隔板、湿接缝） |
| 属性编辑器 | `SHOW_VIEWS` | 显示右侧 WPF 属性编辑面板 |
| 热重载 | `RELOAD` | 重新加载 `AIBridger.Tool.dll`，免重启 AutoCAD 调试 |

所有构件尺寸单位均为 **cm**。`ADD_COLUMN_PIER` / `ADD_TBEAM` 会先弹出参数窗口，确认后在图中通过 Jig 拖拽定位并旋转放置。

### AI 建模

首次使用 AI 功能前，先执行 `SET_API_KEY` 输入 API Key（未设置时 `AI_CHAT` 会提示“请先设置API Key”）。之后执行 `AI_CHAT` 直接输入需求即可，例如：

```text
创建一个柱式墩 P1，中心坐标 (0, 0)，墩顶高程 1000；
然后创建一跨 T 形梁 L1，起点 (0, 0)，梁底高程 1000，跨径 4000
```

Agent 遵循「先规划、后分步执行」的原则：先列出构件清单，再逐个调用工具创建，最后汇总结果。参数未给出时会按桥梁常规布置逻辑推算，并在输出中说明所采用的默认值与推算依据。

当前注册的两个建模工具：

- `AddTbeamFoundation` —— 添加 T 形梁
- `AddColumnPierFoundation` —— 添加柱式墩

### 属性编辑器

选中图中构件后，右侧面板会根据块扩展字典中的 `TYPE` 字段（`COLUMN_PIER` / `TBEAM`）自动切换到对应的编辑视图，可直接修改参数并实时重建模型；未选中构件或选中非构件实体时显示“未选择构件”。

---

## 项目结构

```text
AIBridger/
├── AIBridger.slnx          # 解决方案
├── Core/                   # AIBridger.Core：与业务无关的框架层
│   ├── Main.cs             # 插件入口（IExtensionApplication）
│   ├── CommandManager/     # AutoCAD 命令定义 + 处理器接口
│   ├── EventManager/       # 文档/选择事件定义 + 处理器接口
│   └── ElementHostManager/ # PaletteSet + ElementHost（承载 WPF 视图）
├── Tool/                   # AIBridger.Tool：具体实现
│   ├── Main.cs             # 插件入口，注册各类处理器
│   ├── Agent/              # AI Agent（DeepSeek 接入、工具注册、系统提示词）
│   ├── Bridge/             # 桥梁构件
│   │   ├── Base/           # BridgeComponentModel 等基类与枚举
│   │   ├── Beam/Tbeam/     # T 形梁模型、建模工具、WPF 增改视图
│   │   └── Pier/ColumnPier/# 柱式墩模型、建模工具、WPF 增改视图
│   ├── CommandManager/     # 命令处理器实现
│   ├── EventManager/       # 事件处理器实现
│   ├── PropertiesEditor/   # 属性编辑器面板逻辑与视图
│   └── Tool/               # 通用 CAD 工具集
│       └── CadTool/
│           ├── EntityTool/      # 实体、多段线、尺寸、块表记录等
│           ├── GeometryTool/    # 曲线处理
│           ├── InteractTool/    # 视图、Jig、编辑器交互
│           └── ConfigureTool/   # 图层、线型、标注样式初始化
└── TestTool/               # AIBridger.TestTool：热重载加载器
```

### 分层设计

`Core` 只定义命令与事件的**入口和接口**（`[CommandMethod]`、`ICommandManagerHandler`、`IEventManagerHandler`），`Tool` 提供具体实现并注入。这样业务逻辑可以独立于 AutoCAD 命令层进行替换与重载。

启动流程（`Initialize` → `Application.Idle`）：

1. `Core.Main`：注册文档/选择事件，初始化右侧「属性编辑器」面板（PaletteSet + ElementHost）
2. `Tool.Main`：注册命令处理器、事件处理器、属性编辑器视图
3. `Tool.Main`：注册 AI Agent
4. `Tool.Main`：初始化线型、图层、标注样式；切换文档时由 `CadEventManagerHandler.OnChangeDocument` 重新注册属性编辑器视图并初始化这些样式

---

## 构建

**环境要求**

- Visual Studio 2022 或更新版本（支持 `.slnx`）
- .NET 10 SDK
- AutoCAD 2026（提供 `accoremgd.dll` / `acdbmgd.dll` / `acmgd.dll`）

> **注意**：`AIBridger.Core.csproj` 与 `AIBridger.Tool.csproj` 中的 AutoCAD SDK 引用路径是本机绝对路径（`HintPath`），克隆后需改成你自己机器上 AutoCAD 2026 的安装目录，否则无法编译。

**编译**

```powershell
dotnet build AIBridger.slnx -c Debug -p:Platform=x64
```

产物统一输出到 `Output/x64/Debug/net10.0-windows/`（该目录已被 `.gitignore` 忽略）。

**加载到 AutoCAD**

将输出目录下的 DLL 复制到 AutoCAD 支持路径，或通过 `APPLOAD` 加载 `AIBridger.TestTool.dll`。`TestTool` 会在启动时把 `AIBridger.Core` 与 `AIBridger.Tool` 以字节流形式载入 `AppDomain`，此后修改代码执行 `RELOAD` 命令即可重新加载 `AIBridger.Tool`，无需重启 AutoCAD。

---

## 配置

API Key 通过 `SET_API_KEY` 命令在 AutoCAD 中运行时输入，仅保存在内存（`AgentModel.ApiKey`）中，不写入源码；设置后会用新 Key 重新注册 Agent，重启 AutoCAD 后需重新设置。如需持久化可自行接入本地配置文件，并注意不要提交到仓库。

模型名与接口地址仍定义在 `Tool/Agent/AgentTool.cs` 的 `RegisterAIAgentAsync` 中：

```csharp
string modelName = "deepseek-flash";
string url = "https://api.deepseek.com";
```

系统提示词（工作原则、输出风格）也定义在同一方法内，可按需调整。

---

## 许可证

本项目采用 [MIT 许可证](LICENSE)。
