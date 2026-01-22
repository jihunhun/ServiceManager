using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Input;

using FileIOHelper;

using ServiceManager.Models.Service;
using ServiceManager.Services.Interface;
using ServiceManager.Utils;
using ServiceManager.ViewModels.Base;

namespace ServiceManager.ViewModels
{
    public class MainWindowViewModel : ViewModelBase, IDisposable
    {
        #region 의존성
        private readonly IServiceControlService _serviceControlService;
        private readonly IServiceRegistry _serviceRegistry;
        private readonly System.Timers.Timer _serviceWatcher;
        private readonly IDialogService _dialogService;
        private readonly IIOHelper _logManager;
        #endregion

        #region Properties - UI와 바인딩

        // 서비스 목록 - DataGrid와 바인딩
        private ObservableCollection<ServiceInfo> _services = new();
        public ObservableCollection<ServiceInfo> Services
        {
            get => _services;
            set => SetProperty(ref _services, value);
        }

        // 선택된 서비스 목록 (다중 선택)
        private IList<ServiceInfo> _selectedServices = new List<ServiceInfo>();
        public IList<ServiceInfo> SelectedServices
        {
            get => _selectedServices;
            set
            {
                if (SetProperty(ref _selectedServices, value))
                {
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        // 로딩 상태
        private bool _isProcessing;
        public bool IsProcessing
        {
            get => _isProcessing;
            set => SetProperty(ref _isProcessing, value);
        }

        private string _currentOperation = string.Empty;
        public string CurrentOperation
        {
            get => _currentOperation;
            set => SetProperty(ref _currentOperation, value);
        }

        #endregion

        #region Commands 

        // 인터페이스로 선언해서 다양한 구현체 사용
        public ICommand StartServiceCommand { get; }
        public ICommand StopServiceCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand RemoveServiceCommand { get; }
        public ICommand LoadServicesCommand { get; }
        public ICommand ReStartServiceCommand { get; }
        public ICommand AddServiceFromListCommand { get; }

        #endregion

        #region Constructor - 의존성 주입 및 초기화

        public MainWindowViewModel(
            IServiceControlService serviceControlService,
            IServiceRegistry serviceRegistry,
            IDialogService dialogService,
            IIOHelper logHelper)
        {
            _serviceControlService = serviceControlService;
            _serviceRegistry = serviceRegistry;
            _dialogService = dialogService;
            _logManager = logHelper;

            // Command 초기화
            StartServiceCommand = new AsyncRelayCommand(StartServiceAsync, CanExecuteServiceCommand); // params: 실행할 메서드와 실행 가능 조건
            StopServiceCommand = new AsyncRelayCommand(StopServiceAsync, CanExecuteServiceCommand);
            AddServiceCommand = new AsyncRelayCommand(AddServiceAsync);
            AddServiceFromListCommand = new AsyncRelayCommand(AddServiceFromListAsync);
            RemoveServiceCommand = new AsyncRelayCommand(RemoveServiceAsync, CanExecuteServiceCommand);
            LoadServicesCommand = new AsyncRelayCommand(LoadServicesAsync);
            ReStartServiceCommand = new AsyncRelayCommand(ReStartServiceAsync, CanExecuteServiceCommand);

            // 타이머 설정
            _serviceWatcher = new System.Timers.Timer(500);
            _serviceWatcher.Elapsed += OnServiceWatcherElapsed;

            _logManager.WriteValue("", "", $"[{DateTime.Now}] [MainWindowViewModel] : 프로그램 시작");

            // 초기 로드
            _ = InitializeAsync();
        }

        #endregion

        #region Private Methods - 실행 메서드

        private async Task InitializeAsync()
        {
            await LoadServicesAsync(null);
            _serviceWatcher.Start();
        }

        // 다중 선택 지원하도록 수정
        private bool CanExecuteServiceCommand(object? parameter)
        {
            return SelectedServices != null && SelectedServices.Any();
        }

        // 서비스 실행 (다중 선택 지원)
        private async Task StartServiceAsync(object? parameter)
        {
            if (SelectedServices == null || !SelectedServices.Any()) return;

            var failedServices = new List<string>();
            var serviceList = SelectedServices.ToList();

            IsProcessing = true;
            _serviceWatcher.Stop();

            try
            {
                for (int i = 0; i < serviceList.Count; i++)
                {
                    var service = serviceList[i];
                    if (string.IsNullOrEmpty(service.ServiceName)) continue;

                    CurrentOperation = $"서비스 시작 중... ({i + 1}/{serviceList.Count})\n{service.Name}";

                    try
                    {
                        var result = await _serviceControlService.StartServiceAsync(service.ServiceName);
                        if (!result.success)
                        {
                            failedServices.Add($"{service.Name}: {result.message}");
                        }
                    }
                    catch (Exception e)
                    {
                        _logManager.WriteValue("", "", $"[{DateTime.Now}] [StartServiceAsync] : {service.Name} - {e.Message}");
                        failedServices.Add($"{service.Name}: {e.Message}");
                    }
                }
            }
            finally
            {
                IsProcessing = false;
                CurrentOperation = string.Empty;
                _serviceWatcher.Start();
            }

            if (failedServices.Any())
            {
                _dialogService.ShowError($"서비스 시작 실패:\n{string.Join("\n", failedServices)}");
            }
        }

        // 서비스 중지 (다중 선택 지원)
        private async Task StopServiceAsync(object? parameter)
        {
            if (SelectedServices == null || !SelectedServices.Any()) return;

            var failedServices = new List<string>();
            var serviceList = SelectedServices.ToList();

            IsProcessing = true;
            _serviceWatcher.Stop();  // 타이머 일시 중지

            try
            {
                for (int i = 0; i < serviceList.Count; i++)
                {
                    var service = serviceList[i];
                    if (string.IsNullOrEmpty(service.ServiceName)) continue;

                    // 현재 작업 상태 표시
                    CurrentOperation = $"서비스 중지 중... ({i + 1}/{serviceList.Count})\n{service.Name}";

                    try
                    {
                        var result = await _serviceControlService.StopServiceAsync(service.ServiceName);
                        if (!result.success)
                        {
                            failedServices.Add($"{service.Name}: {result.message}");
                        }
                    }
                    catch (Exception e)
                    {
                        _logManager.WriteValue("", "", $"[{DateTime.Now}] [StopServiceAsync] : {service.Name} - {e.Message}");
                        failedServices.Add($"{service.Name}: {e.Message}");
                    }
                }
            }
            finally
            {
                IsProcessing = false;
                CurrentOperation = string.Empty;
                _serviceWatcher.Start();  // 타이머 재개
            }

            if (failedServices.Any())
            {
                _dialogService.ShowError($"서비스 중지 실패:\n{string.Join("\n", failedServices)}");
            }
        }

        // 파일에서 선택/추가
        private async Task AddServiceAsync(object? parameter)
        {
            var filePath = _dialogService.ShowOpenFileDialog();
            if (string.IsNullOrEmpty(filePath)) return;

            try
            {
                // 이미 등록된 서비스인지 확인
                var serviceInfo = RegistryServiceUtils.GetServiceInfoByExecutablePath(filePath);

                if (serviceInfo != null && serviceInfo.IsValid)
                {
                    // 이미 등록된 서비스는 기존 로직 (목록에만 추가)
                    var result = await _serviceRegistry.RegInsService(serviceInfo, filePath);

                    if (!result.success)
                    {
                        _dialogService.ShowError(result.message);
                        return;
                    }
                }
                else
                {
                    // 등록되지 않은 서비스는 새로 등록
                    // 관리자 권한 확인
                    if (!ServiceInstaller.IsRunningAsAdmin())
                    {
                        _dialogService.ShowError(
                            "새 서비스를 등록하려면 관리자 권한으로 실행해야 합니다.\n" +
                            "프로그램을 관리자 권한으로 다시 실행해 주세요.");
                        return;
                    }

                    // 서비스 정보 입력 다이얼로그
                    var newServiceInfo = _dialogService.ShowServiceCreateDialog(filePath);
                    if (newServiceInfo == null) return;

                    // sc create로 서비스 등록
                    var startTypeString = newServiceInfo.StartType switch
                    {
                        2 => "auto",
                        3 => "demand",
                        4 => "disabled",
                        _ => "demand"
                    };

                    var createResult = await ServiceInstaller.CreateServiceAsync(
                        newServiceInfo.ServiceName!,
                        newServiceInfo.DisplayName ?? newServiceInfo.ServiceName!,
                        newServiceInfo.Description ?? string.Empty,
                        filePath,
                        startTypeString);

                    if (!createResult.success)
                    {
                        _dialogService.ShowError(createResult.message);
                        return;
                    }

                    // 목록에 추가
                    var addResult = await _serviceRegistry.RegInsService(newServiceInfo, filePath);

                    if (!addResult.success)
                    {
                        _dialogService.ShowError(addResult.message);
                        return;
                    }

                    _dialogService.ShowSuccess("서비스가 성공적으로 등록되었습니다.");
                }

                await SaveAndReloadServicesAsync();
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [AddServiceAsync] : {e.Message}");
                _dialogService.ShowError($"오류: {e.Message}");
            }
        }

        // 서비스에서 선택/추가
        private async Task AddServiceFromListAsync(object? parameter)
        {
            var serviceInfo = _dialogService.ShowServiceSelectDialog();
            if (serviceInfo == null || !serviceInfo.IsValid) return;

            try
            {
                var result = await _serviceRegistry.RegInsService(serviceInfo, serviceInfo.ImagePath);

                if (!result.success)
                {
                    _dialogService.ShowError(result.message);
                    return;
                }

                await SaveAndReloadServicesAsync();
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [AddServiceFromListAsync] : {e.Message}");
                _dialogService.ShowError($"오류: {e.Message}");
            }
        }

        // 서비스 삭제 (다중 선택 지원)
        private async Task RemoveServiceAsync(object? parameter)
        {
            if (SelectedServices == null || !SelectedServices.Any()) return;

            var failedServices = new List<string>();
            var successCount = 0;

            foreach (var service in SelectedServices.ToList())
            {
                if (string.IsNullOrEmpty(service.Name)) continue;

                try
                {
                    var result = await _serviceRegistry.RegDelService(service.Name);
                    if (result.success)
                    {
                        successCount++;
                    }
                    else
                    {
                        failedServices.Add(service.Name);
                    }
                }
                catch (Exception e)
                {
                    _logManager.WriteValue("", "", $"[{DateTime.Now}] [RemoveServiceAsync] : {e.Message}");
                    failedServices.Add($"{service.Name}: {e.Message}");
                }
            }

            if (successCount > 0)
            {
                _dialogService.ShowSuccess($"{successCount}개의 서비스가 목록에서 제거되었습니다.");
                await SaveAndReloadServicesAsync();
            }

            if (failedServices.Any())
            {
                _dialogService.ShowError($"제거 실패:\n{string.Join("\n", failedServices)}");
            }
        }

        // 서비스 재시작 (다중 선택 지원)
        private async Task ReStartServiceAsync(object? parameter)
        {
            if (SelectedServices == null || !SelectedServices.Any()) return;

            var failedServices = new List<string>();
            var serviceList = SelectedServices.ToList();

            IsProcessing = true;
            _serviceWatcher.Stop();

            try
            {
                // 1. 모든 서비스 중지
                for (int i = 0; i < serviceList.Count; i++)
                {
                    var service = serviceList[i];
                    if (string.IsNullOrEmpty(service.ServiceName)) continue;

                    CurrentOperation = $"서비스 중지 중... ({i + 1}/{serviceList.Count})\n{service.Name}";

                    try
                    {
                        var result = await _serviceControlService.StopServiceAsync(service.ServiceName);
                        if (!result.success)
                        {
                            failedServices.Add($"중지 실패 - {service.Name}: {result.message}");
                        }
                    }
                    catch (Exception e)
                    {
                        failedServices.Add($"중지 실패 - {service.Name}: {e.Message}");
                    }
                }

                // 2. 모든 서비스 시작
                for (int i = 0; i < serviceList.Count; i++)
                {
                    var service = serviceList[i];
                    if (string.IsNullOrEmpty(service.ServiceName)) continue;

                    CurrentOperation = $"서비스 시작 중... ({i + 1}/{serviceList.Count})\n{service.Name}";

                    try
                    {
                        var result = await _serviceControlService.StartServiceAsync(service.ServiceName);
                        if (!result.success)
                        {
                            failedServices.Add($"시작 실패 - {service.Name}: {result.message}");
                        }
                    }
                    catch (Exception e)
                    {
                        failedServices.Add($"시작 실패 - {service.Name}: {e.Message}");
                    }
                }
            }
            finally
            {
                IsProcessing = false;
                CurrentOperation = string.Empty;
                _serviceWatcher.Start();
            }

            if (failedServices.Any())
            {
                _dialogService.ShowError($"서비스 재시작 오류:\n{string.Join("\n", failedServices)}");
            }
        }

        private async Task LoadServicesAsync(object? parameter)
        {
            try
            {
                IsLoading = true;
                await _serviceRegistry.RegLoadServiceList();
                Services = new ObservableCollection<ServiceInfo>(_serviceRegistry.Rtn_ServiceList());
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [LoadServicesAsync] : {e.Message}");
                _dialogService.ShowError($"목록 불러오기 오류: {e.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SaveAndReloadServicesAsync()
        {
            try
            {
                await _serviceRegistry.RegSaveServiceList();
                await LoadServicesAsync(null);
            }
            catch (Exception e)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [SaveAndReloadServicesAsync] : {e.Message}");
                _dialogService.ShowError($"목록 저장 오류: {e.Message}");
            }
        }

        private async void OnServiceWatcherElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                foreach (var service in Services.ToList())
                {
                    service.Status = await _serviceControlService.GetServiceStatusAsync(service.ServiceName);
                }
            }
            catch (Exception ex)
            {
                _logManager.WriteValue("", "", $"[{DateTime.Now}] [OnServiceWatcherElapsed] : {ex.Message}");
            }
        }

        #endregion

        #region IDisposable - 리소스 정리

        public void Dispose()
        {
            _serviceWatcher.Stop();
            _serviceWatcher.Dispose();
            _logManager.WriteValue("", "", $"[{DateTime.Now}] [MainWindowViewModel] : 프로그램 종료");
        }

        #endregion
    }
}
