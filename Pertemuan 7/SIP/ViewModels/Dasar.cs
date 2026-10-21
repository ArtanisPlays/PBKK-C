using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SIP.Services;

namespace SIP.ViewModels;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
        : this(_ => execute(), canExecute is null ? null : _ => canExecute()) { }

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
}

/// <summary>Command asinkron: operasi database berjalan dengan async/await agar UI tidak membeku.</summary>
public class AsyncRelayCommand : ICommand
{
    private readonly Func<object?, Task> _execute;
    private readonly Func<object?, bool>? _canExecute;
    private bool _isRunning;

    public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        : this(_ => execute(), canExecute is null ? null : _ => canExecute()) { }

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

    public bool CanExecute(object? parameter) => !_isRunning && (_canExecute?.Invoke(parameter) ?? true);

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter)) return;
        _isRunning = true;
        CommandManager.InvalidateRequerySuggested();
        try
        {
            await _execute(parameter);
        }
        catch (Exception ex)
        {
            ErrorHandler.Handle(ex);
        }
        finally
        {
            _isRunning = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}

/// <summary>Dasar setiap halaman di area konten jendela utama.</summary>
public abstract class PageViewModelBase : ObservableObject
{
    private bool _isLoading;

    public abstract string Title { get; }
    public virtual string Subtitle => string.Empty;

    public bool IsLoading
    {
        get => _isLoading;
        protected set => SetProperty(ref _isLoading, value);
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            await OnLoadAsync();
        }
        catch (Exception ex)
        {
            ErrorHandler.Handle(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }

    protected abstract Task OnLoadAsync();
}

/// <summary>Dasar ViewModel untuk form di dalam dialog (tambah/ubah data).</summary>
public abstract class EditorViewModelBase : ObservableObject
{
    private string? _errorMessage;

    protected EditorViewModelBase()
    {
        SaveCommand = new AsyncRelayCommand(SaveInternalAsync);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(false));
    }

    public event Action<bool>? CloseRequested;

    public abstract string Title { get; }
    public virtual string SaveLabel => "Simpan";

    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    protected abstract Task SaveAsync();

    private async Task SaveInternalAsync()
    {
        ErrorMessage = null;
        try
        {
            await SaveAsync();
            CloseRequested?.Invoke(true);
        }
        catch (AppValidationException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorHandler.Log(ex);
            ErrorMessage = ErrorHandler.FriendlyMessage(ex);
        }
    }
}

public record Pilihan<T>(T Value, string Label)
{
    public override string ToString() => Label;
}
