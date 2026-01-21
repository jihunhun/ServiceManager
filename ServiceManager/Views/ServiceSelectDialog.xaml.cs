using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ServiceManager.Models.Service;
using ServiceManager.Utils;

namespace ServiceManager.Views;

/// <summary>
/// ServiceSelectDialog.xaml에 대한 상호 작용 논리
/// </summary>
public partial class ServiceSelectDialog : Window, INotifyPropertyChanged
{
    // 원본 서비스 목록
    private List<ServiceRegistryInfo> _allServices;
    // 화면에 표시되는 서비스 목록
    private ObservableCollection<ServiceRegistryInfo> _filteredServices;
    // 선택한 서비스 목록
    private ServiceRegistryInfo? _selectedService;
    // 검색 입력값
    private string _searchText = string.Empty;

    // 값 변경 시 이벤트를 감지해서 DataGrid를 자동 갱신
    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ServiceRegistryInfo> FilteredServices
    {
        get => _filteredServices;
        set
        {
            _filteredServices = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilteredServices)));
        }
    }

    // Cell 선택 여부에 따라 버튼 활성/비활성
    public ServiceRegistryInfo? SelectedService
    {
        get => _selectedService;
        set
        {
            _selectedService = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedService)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasSelection)));
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SearchText)));
            ApplyFilter();
        }
    }

    public bool HasSelection => SelectedService != null;

    public ServiceSelectDialog()
    {
        InitializeComponent();
        DataContext = this;
        LoadServices();
    }

    private void LoadServices()
    {
        _allServices = RegistryServiceUtils.GetAllRegisteredServices();
        FilteredServices = new ObservableCollection<ServiceRegistryInfo>(_allServices);
    }

    private void ApplyFilter()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            FilteredServices = new ObservableCollection<ServiceRegistryInfo>(_allServices);
        }
        else
        {
            var filtered = _allServices.Where(s =>
                (s.ServiceName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (s.DisplayName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (s.Description?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false)
            ).ToList();

            FilteredServices = new ObservableCollection<ServiceRegistryInfo>(filtered);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedService != null)
        {
            DialogResult = true;
            Close();
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void DataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (SelectedService != null)
        {
            DialogResult = true;
            Close();
        }
    }
}
