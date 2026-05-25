# ReactorHmi · 反应釜控制系统（Avalonia 11 / .NET 8）

把原 React/HTML 的反应釜 HMI 界面（1280×800，Vodafone 风格黑红白三色）1:1 移植到 **Avalonia 11 + .NET 8**，目标平台 **Linux 桌面 / 工控触摸屏**（kiosk 全屏模式）。

---

## 触摸屏 Kiosk 模式

启动后程序**自动全屏 + 无标题栏 + 无任何系统装饰**（最大化/最小化/关闭按钮）。

- **退出程序**：按键盘 `ESC` 键
- **适配任意分辨率**：内层是 1280×800 设计稿，外层 `Viewbox` 等比缩放，触摸屏可以是 1024×600、1280×800、1920×1080 等任意尺寸，画面会等比放缩并居中（保持宽高比 16:10）

如需切回带标题栏调试，修改 `Views/MainWindow.axaml` 的 Window 标签：
- `WindowState="FullScreen"` → 去掉或改 `Normal`
- `SystemDecorations="None"` → 去掉或改 `Full`

---

## Assets / 图片

`Assets/` 文件夹下放置项目用到的图片。`csproj` 已经配置 `<AvaloniaResource Include="Assets\**" />`，会自动把所有图片打包进 exe。

当前用到的图片（**请放置以下两个文件**）：

| 文件名 | 用途 | 尺寸建议 |
| --- | --- | --- |
| `Assets/logo.png` | 顶栏左上角公司 logo | 44×44 或更大正方形，PNG 透明背景 |
| `Assets/user-avatar.png` | 顶栏右侧用户头像 | 40×40 或更大正方形 |

XAML 里通过 `avares://ReactorHmi/Assets/xxx.png` 引用。如要换文件名，搜索这两处即可。

---

## 环境要求

- **.NET 8 SDK**（`dotnet --version` 应该 ≥ 8.0）
- Linux：建议 Ubuntu 22.04+ / Debian 12+；X11 或 Wayland（XWayland）

可选字体（系统已装会自动 fallback；没装也能跑，只是中文用系统默认替代）：

```bash
sudo apt install fonts-noto-cjk fonts-noto-cjk-extra
```

> Inter 字体已通过 `Avalonia.Fonts.Inter` 内嵌打包，不需要安装。

---

## 构建 / 运行

```bash
cd ReactorHmi
dotnet restore
dotnet run
```

发布单文件可执行：

```bash
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
# 输出位置：bin/Release/net8.0/linux-x64/publish/ReactorHmi
```

---

## 项目结构

```
ReactorHmi/
├── ReactorHmi.csproj         # 项目文件
├── Program.cs                # 入口
├── App.axaml                 # 全局颜色 / 样式 / 字体资源
├── App.axaml.cs              # 应用启动
├── Assets/
│   └── Icons.axaml           # 全部 SVG 图标几何（home/graph/data/setting/error/power/rotate/wifi*）
├── Controls/
│   ├── HalfGauge.cs          # 半圆仪表（釜温 / 压力，纯 DrawingContext 渲染）
│   ├── CircleDial.cs         # 圆形仪表（搅拌）
│   ├── EditableValue.cs      # 可编辑数值，hover 虚线 / 点击编辑 / Enter 提交 / Esc 取消
│   ├── EditableTime.cs       # HH:MM:SS 可编辑（计时器用）
│   ├── Editable.axaml        # EditableValue/EditableTime 控件模板
│   ├── OpCard.cs             # 加热 / 搅拌开关卡片
│   ├── OpCard.axaml          # OpCard 模板：图标方块 + 文字 + 大 toggle + LED 呼吸
│   ├── NavPill.cs            # 底栏菜单按钮
│   └── NavPill.axaml         # NavPill 模板：顶部 LED + 红色下划线 + active 呼吸
├── ViewModels/
│   └── MainViewModel.cs      # 全部 UI 状态：时钟、PV/SV、开关、计时器、当前导航
└── Views/
    ├── MainWindow.axaml      # 1280×800 主窗口（顶栏 + 三列主区 + 底栏）
    └── MainWindow.axaml.cs   # 5 个导航按钮 click 处理
```

---

## 设计要点（对应原 HTML）

| 元素 | 原 HTML | Avalonia 实现 |
| --- | --- | --- |
| 颜色变量 | `:root { --primary: #A41626; ... }` | `App.axaml` 中 `<SolidColorBrush>` 资源 |
| 卡片 (`.card`) | `border-radius: 6px; border: 1px solid` | `<Border Classes="card">` + `Border.card` Style |
| 半圆仪表 SVG | `<svg viewBox="0 0 100 62">` | `HalfGauge : Control`，重写 `Render(DrawingContext)` |
| 可编辑数字 | 点击 → `<input>` 进入编辑 | `EditableValue : TemplatedControl` + `IsEditing` 状态 |
| 大 toggle 滑动 | CSS `::after` 加 `transition` | `RenderTransform="translateX(0)"` + `TransformOperationsTransition` |
| LED 呼吸 | CSS `@keyframes led-pulse` | Avalonia `Style.Animations` + `Opacity` keyframes |
| 底栏 active 红条 | CSS `::after` 红色下划线 | NavPill 模板内 `<Rectangle>` + Style 切换可见 |
| 时钟 | React `setInterval(1000)` | `DispatcherTimer` (1s) |
| 网络状态 | `navigator.onLine` | `NetworkInterface.GetIsNetworkAvailable()` (3s 轮询) |

---

## 注意 / 待办

1. **Logo 与头像**：原 HTML 用 `<img src="logo.png">`；当前用 "HT" 文字占位（黑底白字 44×44 圆角矩形）。如需替换为真实 logo，把 PNG 放到 `Assets/logo.png` 并改 `MainWindow.axaml` 顶栏品牌部分。

2. **反应釜中央占位图**：CSS 的不规则圆角 `border-radius: 18% 18% 45% 45% / 7% 7% 40% 40%`（梨形）在 Avalonia `CornerRadius` 里不支持百分比和 x/y 分离，目前用 `CornerRadius="50,50,140,140"` 近似（标准圆角）+ 灰度渐变。如需精确梨形，可改为自定义 Control 用 `StreamGeometry` 绘制贝塞尔曲线。

3. **WiFi 图标**：原 SVG 是 1024×1024 Ant Design 复杂版本，移植时简化为 3 个同心弧 + 1 个底部小圆点的语义等价版本。功能/含义一致，视觉略简。

4. **未编译验证**：当前开发容器内无 .NET SDK，代码经过逐行 review 但未实际跑过 `dotnet build`。如本机构建报错，把第一轮错误反馈过来。最容易遇到的可能问题：
   - XAML 内联事件签名不匹配 → 调整 `MainWindow.axaml.cs` 中对应 handler 的参数类型
   - 某个 `StaticResource` 未找到 → 确认 `App.axaml` 资源 key 是否打错
   - `LineHeight` / `LetterSpacing` 在低版本 Avalonia 上不支持 → 升级到 11.2.3+ 或去掉这两个属性

5. **触摸屏适配**：所有交互元素（OpCard 220×~70、EditableValue padding 6px、NavPill 22+14px padding）已满足 7" 工控屏的触控热区要求（≥44 px）。

---

## 二次开发

- **加新 KPI 卡片**：复制左列任一 `<Border Classes="card">` 整段，改标题 + 数据绑定
- **替换图标**：在 `Assets/Icons.axaml` 加 `<StreamGeometry x:Key="IconXxx">...</StreamGeometry>`，然后在使用处 `IconData="{StaticResource IconXxx}"`
- **加新页面**：在 `Views/` 加一个 UserControl，在 `MainWindow.axaml` 用 ContentPresenter 切换；ViewModel 的 `ActiveNav` 已经在跟踪当前页

---

## 字体策略

`UiFontFamily` 资源声明的 fallback 链：

```
Inter (embedded) → Noto Sans CJK SC → Noto Sans SC → Microsoft YaHei → PingFang SC → sans-serif
```

英文优先 Inter（Vodafone 风），中文走 Noto Sans CJK SC（开源主流）。
