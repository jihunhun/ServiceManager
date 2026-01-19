using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ServiceManager.ViewModels.Base;

public class RelayCommand : ICommand
{
    // 실행할 동작
    private readonly Action<object?> _execute;
    // 실행 가능 여부
    private readonly Func<object?, bool>? _canExecute;

    // 생성자
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    // wpf가 자동으로 구독하는 이벤트
    // UI 상태 변경을 감지
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    // 버튼 활성화 판단
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    // 버튼 클릭 시 실행되는 메서드
    public void Execute(object? parameter) => _execute(parameter);
}

// 비동기 버전
public class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, Task> _execute;
    private readonly Func<object?, bool>? _canExecute;
    private bool _isExecuting; // 중복 실행 방지 플래그

    public AsyncRelayCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => !_isExecuting && (_canExecute?.Invoke(parameter) ?? true);

    public async void Execute(object? parameter)
    {
        if (_isExecuting) return;

        _isExecuting = true;
        CommandManager.InvalidateRequerySuggested(); // 실행 시작: UI 버튼 비활성

        try
        {
            await _execute(parameter);
        }
        finally
        {
            _isExecuting = false;
            CommandManager.InvalidateRequerySuggested(); // 실행 종료: UI 버튼 활성
        }
    }

}
