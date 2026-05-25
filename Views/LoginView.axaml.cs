using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ReactorHmi.ViewModels;

namespace ReactorHmi.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private LoginViewModel? Vm => DataContext as LoginViewModel;

    private void OnPickOperator(object? sender, PointerPressedEventArgs e) => Vm?.PickOperator();
    private void OnPickAdmin(object? sender, PointerPressedEventArgs e) => Vm?.PickAdmin();
    private void OnEnterOperator(object? sender, RoutedEventArgs e) => Vm?.EnterOperator();
    private void OnSubmitAdmin(object? sender, RoutedEventArgs e) => Vm?.SubmitAdmin();
    private void OnBackToSelect(object? sender, RoutedEventArgs e) => Vm?.BackToSelect();

    private void OnToggleShowPw(object? sender, PointerPressedEventArgs e)
    {
        if (Vm != null) Vm.ShowPassword = !Vm.ShowPassword;
        e.Handled = true;
    }

    private void OnPwBoxPressed(object? sender, PointerPressedEventArgs e) => Vm?.FocusPassword();
}
