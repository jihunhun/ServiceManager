using Microsoft.WindowsAPICodePack.Dialogs;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Timers;
using ServiceManager.Models.Service;
using SingletonManager;
using ServiceManager.Service.Interface;
using ServiceManager.Utils;

namespace ServiceManager;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    static ServiceInfo _SelectService = new ServiceInfo();
    private int? _previousSelectedRowIndex = null;

    private IServiceControlService _serviceControlService = Singletons.Instance.GetKeyedSingleton<IServiceControlService>(App.IService);
    private IServiceRegistry _serviceRegistry = Singletons.Instance.GetKeyedSingleton<IServiceRegistry>(App.IServiceReg);

    System.Timers.Timer _ServiceWather = new System.Timers.Timer();

    public MainWindow()
    {
        InitializeComponent();
        LoadServiceList();
        LoadDataGrid();

        ServiceDataGrid.IsReadOnly = true;

        _ServiceWather.Interval = 500;
        _ServiceWather.Elapsed += new ElapsedEventHandler(CheckServiceStatus);
        _ServiceWather.Start();
    }

    private void DockPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Close(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private async void DelService(object sender, RoutedEventArgs e)
    {
        CustomMsgBox msg;

        try
        {
            var result = await _serviceRegistry.RegDelService(_SelectService.Name);

            if (result.success)
            {
                msg = new CustomMsgBox("서비스 목록에서 제거되었습니다.", true);
                msg.ShowDialog();

                SaveServiceList();
            }
            else
            {
                msg = new CustomMsgBox("제거할 서비스 목록을 선택해주세요.");
                msg.ShowDialog();
            }
        }
        catch (Exception ex)
        {
            msg = new CustomMsgBox("오류: \n" + ex.Message);
            msg.ShowDialog();
        }
    }

    private void LoadDataGrid()
    {
        // 데이터 그리드의 데이터 소스를 업데이트합니다.
        ServiceDataGrid.ItemsSource = null;
        ServiceDataGrid.ItemsSource = _serviceRegistry.Rtn_ServiceList();
        ServiceDataGrid.Items.Refresh();
    }

    private async void RegService(object sender, RoutedEventArgs e)
    {
        CommonOpenFileDialog dialog = new CommonOpenFileDialog();
        CustomMsgBox msgBox;

        string ServicePath = string.Empty;

        dialog.IsFolderPicker = false;
        if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
        {
            ServicePath = dialog.FileName;
        }

        try
        {
            string ServiceInfo = RegistryServiceUtils.GetServiceNameByExecutablePath(ServicePath);

            var result = await _serviceRegistry.RegInsService(ServiceInfo, ServicePath);

            if (!result.success)
            {
                msgBox = new CustomMsgBox("잘못된 파일이거나 존재하지 않는 서비스입니다.");
                msgBox.ShowDialog();
            }

            SaveServiceList();

        }
        catch (Exception ex)
        {
            msgBox = new CustomMsgBox("오류: \n" + ex.Message);
            msgBox.ShowDialog();
        }
    }

    private void SaveServiceList()
    {
        try
        {
            _serviceRegistry.RegSaveServiceList();
            LoadServiceList();
        }
        catch (Exception ex)
        {
            CustomMsgBox msgBox = new CustomMsgBox("목록 저장 오류.\n" + ex.Message);
            msgBox.ShowDialog();
        }
    }

    private void LoadServiceList()
    {
        try
        {
            _serviceRegistry.RegLoadServiceList();
            LoadDataGrid();
        }
        catch (Exception ex)
        {
            CustomMsgBox msgBox = new CustomMsgBox("목록 불러오기 오류.\n" + ex.Message);
            msgBox.ShowDialog();
        }
    }



    // 셀 선택이 변경될 때 호출되는 핸들러
    private void ServiceDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
    {
        DataGrid dataGrid = sender as DataGrid;

        if (dataGrid == null) return;

        if (dataGrid.SelectedCells.Count > 0)
        {
            DataGridCellInfo selectedCellInfo = dataGrid.SelectedCells[0];

            var rowData = selectedCellInfo.Item;

            if (rowData != null)
            {
                ServiceInfo service = rowData as ServiceInfo;
                _SelectService.Clear();
                _SelectService = (ServiceInfo)service.Clone();
            }
        }
    }

    // DataGrid의 빈 공간을 클릭할 때 호출되는 핸들러
    private void ServiceDataGrid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DataGrid dataGrid = sender as DataGrid;

        if (dataGrid == null) return;

        DependencyObject originalSource = e.OriginalSource as DependencyObject;
        while (originalSource != null && !(originalSource is DataGridCell) && !(originalSource is DataGridRow))
        {
            originalSource = VisualTreeHelper.GetParent(originalSource);
        }

        if (originalSource == null)
        {
            _previousSelectedRowIndex = null;
            _SelectService.Clear();
            dataGrid.SelectedItem = null;
        }
    }

    private void StartService(object sender, RoutedEventArgs e)
    {
        _serviceControlService.StartServiceAsync(_SelectService.ServiceName);

    }

    private void StopService(object sender, RoutedEventArgs e)
    {
        _serviceControlService.StopServiceAsync(_SelectService.ServiceName);
    }

    private async void CheckServiceStatus(object sender, ElapsedEventArgs e)
    {
        var services = _serviceRegistry.Rtn_ServiceList();
        foreach (var service in services)
        {
            service.Status = await _serviceControlService.GetServiceStatusAsync(service.ServiceName);
        }
    }
}