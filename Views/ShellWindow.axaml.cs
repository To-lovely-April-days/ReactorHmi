using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using ReactorHmi.Controls;
using ReactorHmi.ViewModels;

namespace ReactorHmi.Views;

public partial class ShellWindow : Window, IKeyboardHost
{
    private OnScreenKeyboard? _kb;

    public ShellWindow()
    {
        InitializeComponent();
        HookKeyboard();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private ShellViewModel? Vm => DataContext as ShellViewModel;

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (Vm != null)
            Vm.KeyboardTargetChanged += (_, target) => _kb?.BindTarget(target);
    }

    // ===== IKeyboardHost：供任意后代控件升起/收起键盘 =====
    public void ShowKeyboardFor(IKeyboardTarget target)
    {
        Vm?.OpenKeyboard(target);
    }

    public void HideKeyboard()
    {
        Vm?.CloseKeyboard();
    }

    private void HookKeyboard()
    {
        _kb = this.FindControl<OnScreenKeyboard>("Keyboard");
        if (_kb == null) return;

        _kb.KeyPressed += (_, ch) => Vm?.KeyboardTarget?.OnKey(ch);
        _kb.BackspacePressed += (_, _) => Vm?.KeyboardTarget?.OnBackspace();
        _kb.SpacePressed += (_, _) => Vm?.KeyboardTarget?.OnSpace();
        _kb.ConfirmPressed += (_, _) =>
        {
            var done = Vm?.KeyboardTarget?.OnConfirm() ?? false;
            if (done) Vm?.CloseKeyboard();
        };
        _kb.CancelPressed += (_, _) => Vm?.CloseKeyboard();
    }

    // 触摸屏 kiosk：ESC 退出程序
    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();
    }
}
