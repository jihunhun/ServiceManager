using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ServiceManager.Controls;

/// <summary>
/// TitleBar.xaml에 대한 상호 작용 논리
/// </summary>
public partial class TitleBar : UserControl
{
    // Title DependencyProperty 정의
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(nameof(Title), typeof(string), typeof(TitleBar), new PropertyMetadata("Window Title"));

    // Title 속성
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public TitleBar()
    {
        InitializeComponent();
    }

    // 부모 Window 가져오기
    private Window? GetParentWindow()
    {
        return Window.GetWindow(this);
    }

    // 드래그로 창 이동
    private void DockPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            GetParentWindow()?.DragMove();
        }
    }

    // 최소화
    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        var window = GetParentWindow();
        if (window != null)
        {
            window.WindowState = WindowState.Minimized;
        }
    }

    // 최대화/복원
    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        var window = GetParentWindow();
        if (window != null)
        {
            if (window.WindowState == WindowState.Maximized)
            {
                window.WindowState = WindowState.Normal;
                MaximizeButton.Content = "🗖";
            }
            else
            {
                window.WindowState = WindowState.Maximized;
                MaximizeButton.Content = "🗗";
            }
        }
    }

    // 닫기
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        GetParentWindow()?.Close();
    }
}
