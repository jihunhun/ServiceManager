using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Input;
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
        private readonly IDialogService _dialogService;  // 메시지 박스용 서비스
        #endregion

        #region Properties - UI와 바인딩

        // 서비스 목록 - DataGrid와 바인딩
        private ObservableCollection<ServiceInfo> _services = new();
        public ObservableCollection<ServiceInfo> Services
        {
            get => _services;
            set => SetProperty(ref _services, value);
        }

        // 선택된 서비스
        private ServiceInfo? _selectedService;
        public ServiceInfo? SelectedService
        {
            get => _selectedService;
            set
            {
                if (SetProperty(ref _selectedService, value))
                {
                    // 선택 변경 시 Command의 CanExecute 재평가
                    // 버튼 활성화/비활성화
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

        #endregion

        #region Commands 

        // 인터페이스로 선언해서 다양한 구현체 사용
        public ICommand StartServiceCommand { get; }
        public ICommand StopServiceCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand RemoveServiceCommand { get; }
        public ICommand LoadServicesCommand { get; }

        #endregion

        #region Constructor - 의존성 주입 및 초기화

        public MainWindowViewModel(
            IServiceControlService serviceControlService,
            IServiceRegistry serviceRegistry,
            IDialogService dialogService)
        {
            _serviceControlService = serviceControlService;
            _serviceRegistry = serviceRegistry;
            _dialogService = dialogService;

            // Command 초기화
            StartServiceCommand = new AsyncRelayCommand(StartServiceAsync, CanExecuteServiceCommand); // params: 실행할 메서드와 실행 가능 조건
            StopServiceCommand = new AsyncRelayCommand(StopServiceAsync, CanExecuteServiceCommand);
            AddServiceCommand = new AsyncRelayCommand(AddServiceAsync);
            RemoveServiceCommand = new AsyncRelayCommand(RemoveServiceAsync, CanExecuteServiceCommand);
            LoadServicesCommand = new AsyncRelayCommand(LoadServicesAsync);

            // 타이머 설정
            _serviceWatcher = new System.Timers.Timer(500);
            _serviceWatcher.Elapsed += OnServiceWatcherElapsed;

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

        private bool CanExecuteServiceCommand(object? parameter)
        {
            return SelectedService != null && !string.IsNullOrEmpty(SelectedService.ServiceName);
        }

        private async Task StartServiceAsync(object? parameter)
        {
            if (SelectedService?.ServiceName == null) return;

            try
            {
                var result = await _serviceControlService.StartServiceAsync(SelectedService.ServiceName);
                if (!result.success)
                {
                    _dialogService.ShowError($"서비스 시작 실패: {result.message}");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"오류: {ex.Message}");
            }
        }

        private async Task StopServiceAsync(object? parameter)
        {
            if (SelectedService?.ServiceName == null) return;

            try
            {
                var result = await _serviceControlService.StopServiceAsync(SelectedService.ServiceName);
                if (!result.success)
                {
                    _dialogService.ShowError($"서비스 중지 실패: {result.message}");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"오류: {ex.Message}");
            }
        }

        private async Task AddServiceAsync(object? parameter)
        {
            var filePath = _dialogService.ShowOpenFileDialog();
            if (string.IsNullOrEmpty(filePath)) return;

            try
            {
                string serviceInfo = RegistryServiceUtils.GetServiceNameByExecutablePath(filePath);
                var result = await _serviceRegistry.RegInsService(serviceInfo, filePath);

                if (!result.success)
                {
                    _dialogService.ShowError("잘못된 파일이거나 존재하지 않는 서비스입니다.");
                    return;
                }

                await SaveAndReloadServicesAsync();
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"오류: {ex.Message}");
            }
        }

        private async Task RemoveServiceAsync(object? parameter)
        {
            if (SelectedService?.Name == null) return;

            try
            {
                var result = await _serviceRegistry.RegDelService(SelectedService.Name);

                if (result.success)
                {
                    _dialogService.ShowSuccess("서비스 목록에서 제거되었습니다.");
                    await SaveAndReloadServicesAsync();
                }
                else
                {
                    _dialogService.ShowError("제거할 서비스 목록을 선택해주세요.");
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowError($"오류: {ex.Message}");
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
            catch (Exception ex)
            {
                _dialogService.ShowError($"목록 불러오기 오류: {ex.Message}");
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
            catch (Exception ex)
            {
                _dialogService.ShowError($"목록 저장 오류: {ex.Message}");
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
            catch
            {
                // 타이머 콜백에서는 예외를 조용히 처리
            }
        }

        #endregion

        #region IDisposable - 리소스 정리

        public void Dispose()
        {
            _serviceWatcher.Stop();
            _serviceWatcher.Dispose();
        }

        #endregion
    }
}
