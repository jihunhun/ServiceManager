using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

using ServiceManager.Models.Service;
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

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
            MaximizeButton.Content = "🗖";  // 최대화 아이콘
        }
        else
        {
            WindowState = WindowState.Maximized;
            MaximizeButton.Content = "🗗";  // 복원 아이콘
        }
    }

    private void ServiceDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
        {
            vm.SelectedServices = ServiceDataGrid.SelectedItems.Cast<ServiceInfo>().ToList();
        }
    }

    private void ServiceDataGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // 클릭한 위치에 DataGridRow가 없으면 선택 해제
        var hitTestResult = VisualTreeHelper.HitTest(ServiceDataGrid, e.GetPosition(ServiceDataGrid));
        if (hitTestResult != null)
        {
            var dataGridRow = FindParent<DataGridRow>(hitTestResult.VisualHit);
            if (dataGridRow == null)
            {
                ServiceDataGrid.SelectedItem = null;
            }
        }
    }

    // wpf visual tree를 거슬러 올라가며 특정 타입의 부모 요소를 찾는 헬퍼 메서드
    private static T? FindParent<T>(DependencyObject child) where T : DependencyObject
    {
        var parent = VisualTreeHelper.GetParent(child);
        while (parent != null)
        {
            if (parent is T typedParent)
                return typedParent;
            parent = VisualTreeHelper.GetParent(parent);
        }
        return null;
    }
}