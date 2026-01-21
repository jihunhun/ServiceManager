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
    // UI 관련 이벤트만 남김
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // 드롭다운 메뉴 아이템 설정
        SetupDropdownMenu(viewModel);

        // Window가 닫힐 때 ViewModel 정리
        Closed += (s, e) => viewModel.Dispose();
    }

    private void SetupDropdownMenu(MainWindowViewModel viewModel)
    {
        AddServiceDropdown.AddMenuItem("파일에서 목록 추가", viewModel.AddServiceCommand);
        AddServiceDropdown.AddMenuItem("서비스에서 목록 추가", viewModel.AddServiceFromListCommand);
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