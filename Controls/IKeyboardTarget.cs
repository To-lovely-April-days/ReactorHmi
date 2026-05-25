using System;

namespace ReactorHmi.Controls;

/// <summary>
/// 软键盘的输入目标。任何想接收全局软键盘输入的控件/视图模型实现它。
/// ShellView 把当前 target 设给键盘，键盘按键回调到这里。
/// </summary>
public interface IKeyboardTarget
{
    void OnKey(string ch);
    void OnBackspace();
    void OnSpace();
    /// <summary>用户按了"确认/完成"。返回 true 表示输入结束、键盘应收起。</summary>
    bool OnConfirm();
    /// <summary>键盘被外部关闭（点别处/切页），目标应退出编辑态且不提交。</summary>
    void OnCancel();

    // ===== 预览栏信息 =====
    /// <summary>预览栏左侧标题，如"釜温 SV"。</summary>
    string KeyboardTitle { get; }
    /// <summary>预览栏中间当前输入内容（实时）。</summary>
    string KeyboardPreview { get; }
    /// <summary>预览栏单位，如"°C"，可为空。</summary>
    string? KeyboardUnit { get; }
    /// <summary>当预览内容变化时触发，键盘据此刷新预览栏。</summary>
    event EventHandler? PreviewChanged;
}

/// <summary>
/// 软键盘宿主（由 ShellWindow 实现）。控件可沿视觉树向上找到它来升起键盘。
/// </summary>
public interface IKeyboardHost
{
    void ShowKeyboardFor(IKeyboardTarget target);
    void HideKeyboard();
}
