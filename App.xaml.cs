using System;
using System.Windows;
using NotebookManager.Services;
using NotebookManager.ViewModels;

namespace NotebookManager
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        private IDataService _dataService;
        private MainViewModel _mainViewModel;

        /// <summary>
        /// 应用程序启动事件处理
        /// </summary>
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // 初始化服务
            _dataService = new JsonDataService();
            
            // 初始化ViewModel
            _mainViewModel = new MainViewModel(_dataService);
            
            // 创建并显示主窗口
            var mainWindow = new MainWindow
            {
                DataContext = _mainViewModel
            };
            
            mainWindow.Show();
        }
    }
}
