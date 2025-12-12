using System;
using System.IO;
using System.Windows;

namespace PerfectTiming.App;

public partial class MainWindow : Window, IDisposable
{
    private readonly FileSystemWatcher _locksWatcher;
    private readonly string _locksPath;
    private bool _disposed;

    public MainWindow()
    {
        InitializeComponent();

        _locksPath = Path.Combine(AppContext.BaseDirectory, ".locks");
        _locksWatcher = CreateWatcher();

        Loaded += (_, _) => UpdateReadyButton();
        Closing += (_, _) => Dispose();
    }

    private FileSystemWatcher CreateWatcher()
    {
        var watcher = new FileSystemWatcher(AppContext.BaseDirectory)
        {
            NotifyFilter = NotifyFilters.DirectoryName,
            IncludeSubdirectories = false,
            EnableRaisingEvents = true
        };

        watcher.Created += OnDirectoryChanged;
        watcher.Deleted += OnDirectoryChanged;
        watcher.Renamed += OnDirectoryRenamed;
        return watcher;
    }

    private void OnDirectoryChanged(object sender, FileSystemEventArgs e)
    {
        if (IsLocksFolderEvent(e.FullPath))
        {
            Dispatcher.Invoke(UpdateReadyButton);
        }
    }

    private void OnDirectoryRenamed(object sender, RenamedEventArgs e)
    {
        if (IsLocksFolderEvent(e.FullPath) || IsLocksFolderEvent(e.OldFullPath))
        {
            Dispatcher.Invoke(UpdateReadyButton);
        }
    }

    private bool IsLocksFolderEvent(string path)
    {
        return string.Equals(Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar),
                             Path.GetFullPath(_locksPath).TrimEnd(Path.DirectorySeparatorChar),
                             StringComparison.OrdinalIgnoreCase);
    }

    private void UpdateReadyButton()
    {
        var hasLocks = Directory.Exists(_locksPath);
        ReadyButton.IsEnabled = !hasLocks;
        ReadyButton.ToolTip = hasLocks
            ? "Папка .locks присутствует. Удалите её, чтобы активировать кнопку \"Готово\"."
            : null;
    }

    private void OnReadyClick(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Действие выполнено", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _locksWatcher.Dispose();
        GC.SuppressFinalize(this);
    }
}
