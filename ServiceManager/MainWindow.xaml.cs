using System.Windows;
using System.Windows.Input;
using ServiceManager.ViewModels;

namespace ServiceManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // Window가 닫힐 때 ViewModel 정리
        Closed += (s, e) => viewModel.Dispose();
    }

    // 순수 UI 관련 이벤트만 남김
    private void DockPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}