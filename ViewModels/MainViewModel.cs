using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using NotebookManager.Models;
using NotebookManager.Services;

namespace NotebookManager.ViewModels
{
    /// <summary>
    /// 主窗口的ViewModel
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private ObservableCollection<NoteBook> _notebooks;
        private NoteBook _selectedNotebook;
        private Note _selectedNote;
        private string _searchText;
        private bool _isLoading;

        /// <summary>
        /// 笔记本集合
        /// </summary>
        public ObservableCollection<NoteBook> Notebooks
        {
            get => _notebooks;
            set => SetProperty(ref _notebooks, value);
        }

        /// <summary>
        /// 当前选中的笔记本
        /// </summary>
        public NoteBook SelectedNotebook
        {
            get => _selectedNotebook;
            set
            {
                if (SetProperty(ref _selectedNotebook, value))
                {
                    // 清除选中的笔记
                    SelectedNote = null;
                }
            }
        }

        /// <summary>
        /// 当前选中的笔记
        /// </summary>
        public Note SelectedNote
        {
            get => _selectedNote;
            set => SetProperty(ref _selectedNote, value);
        }

        /// <summary>
        /// 搜索文本
        /// </summary>
        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        /// <summary>
        /// 是否正在加载数据
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        /// <summary>
        /// 创建新笔记本命令
        /// </summary>
        public ICommand CreateNotebookCommand { get; }

        /// <summary>
        /// 删除笔记本命令
        /// </summary>
        public ICommand DeleteNotebookCommand { get; }

        /// <summary>
        /// 创建新笔记命令
        /// </summary>
        public ICommand CreateNoteCommand { get; }

        /// <summary>
        /// 删除笔记命令
        /// </summary>
        public ICommand DeleteNoteCommand { get; }

        /// <summary>
        /// 保存笔记命令
        /// </summary>
        public ICommand SaveNoteCommand { get; }

        /// <summary>
        /// 搜索笔记命令
        /// </summary>
        public ICommand SearchCommand { get; }

        /// <summary>
        /// 导出笔记本命令
        /// </summary>
        public ICommand ExportCommand { get; }

        /// <summary>
        /// 创建主窗口ViewModel实例
        /// </summary>
        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
            Notebooks = new ObservableCollection<NoteBook>();

            // 初始化命令
            CreateNotebookCommand = new RelayCommand(CreateNotebook);
            DeleteNotebookCommand = new RelayCommand(DeleteNotebook, CanDeleteNotebook);
            CreateNoteCommand = new RelayCommand(CreateNote, CanCreateNote);
            DeleteNoteCommand = new RelayCommand(DeleteNote, CanDeleteNote);
            SaveNoteCommand = new RelayCommand(SaveNote, CanSaveNote);
            SearchCommand = new RelayCommand(Search);
            ExportCommand = new RelayCommand<string>(Export, CanExport);

            // 加载数据
            LoadNotebooksAsync();
        }

        /// <summary>
        /// 加载所有笔记本
        /// </summary>
        private async void LoadNotebooksAsync()
        {
            try
            {
                IsLoading = true;
                var notebooks = await _dataService.GetAllNoteBooksAsync();
                Notebooks.Clear();
                foreach (var notebook in notebooks)
                {
                    Notebooks.Add(notebook);
                }
            }
            catch (Exception ex)
            {
                // 处理异常
                Console.WriteLine($"Error loading notebooks: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// 创建新笔记本
        /// </summary>
        private void CreateNotebook()
        {
            var notebook = new NoteBook
            {
                Name = "新笔记本",
                Description = "请输入笔记本描述"
            };

            Notebooks.Add(notebook);
            SelectedNotebook = notebook;

            // 保存到数据库
            Task.Run(async () =>
            {
                try
                {
                    await _dataService.SaveNoteBookAsync(notebook);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving notebook: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 是否可以删除笔记本
        /// </summary>
        private bool CanDeleteNotebook()
        {
            return SelectedNotebook != null;
        }

        /// <summary>
        /// 删除笔记本
        /// </summary>
        private void DeleteNotebook()
        {
            if (SelectedNotebook == null)
            {
                return;
            }

            var notebookToDelete = SelectedNotebook;
            Notebooks.Remove(notebookToDelete);
            SelectedNotebook = null;

            // 从数据库中删除
            Task.Run(async () =>
            {
                try
                {
                    await _dataService.DeleteNoteBookAsync(notebookToDelete.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting notebook: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 是否可以创建笔记
        /// </summary>
        private bool CanCreateNote()
        {
            return SelectedNotebook != null;
        }

        /// <summary>
        /// 创建新笔记
        /// </summary>
        private void CreateNote()
        {
            if (SelectedNotebook == null)
            {
                return;
            }

            var note = new Note
            {
                Title = "新笔记",
                Content = "请输入笔记内容"
            };

            SelectedNotebook.Notes.Add(note);
            SelectedNote = note;

            // 保存到数据库
            Task.Run(async () =>
            {
                try
                {
                    await _dataService.SaveNoteAsync(SelectedNotebook.Id, note);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving note: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 是否可以删除笔记
        /// </summary>
        private bool CanDeleteNote()
        {
            return SelectedNotebook != null && SelectedNote != null;
        }

        /// <summary>
        /// 删除笔记
        /// </summary>
        private void DeleteNote()
        {
            if (SelectedNotebook == null || SelectedNote == null)
            {
                return;
            }

            var noteToDelete = SelectedNote;
            SelectedNotebook.Notes.Remove(noteToDelete);
            SelectedNote = null;

            // 从数据库中删除
            Task.Run(async () =>
            {
                try
                {
                    await _dataService.DeleteNoteAsync(SelectedNotebook.Id, noteToDelete.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting note: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 是否可以保存笔记
        /// </summary>
        private bool CanSaveNote()
        {
            return SelectedNotebook != null && SelectedNote != null;
        }

        /// <summary>
        /// 保存笔记
        /// </summary>
        private void SaveNote()
        {
            if (SelectedNotebook == null || SelectedNote == null)
            {
                return;
            }

            // 更新时间戳
            SelectedNote.UpdatedAt = DateTime.Now;

            // 保存到数据库
            Task.Run(async () =>
            {
                try
                {
                    await _dataService.SaveNoteAsync(SelectedNotebook.Id, SelectedNote);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving note: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 搜索笔记
        /// </summary>
        private void Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                // 如果搜索文本为空，重新加载所有笔记本
                LoadNotebooksAsync();
                return;
            }

            // 执行搜索
            Task.Run(async () =>
            {
                try
                {
                    IsLoading = true;
                    var results = await _dataService.SearchNotesByKeywordAsync(SearchText);
                    
                    // 显示搜索结果
                    // 这里可以根据实际需求实现搜索结果的展示方式
                    Console.WriteLine($"Found {results.Count} notes matching '{SearchText}'");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error searching notes: {ex.Message}");
                }
                finally
                {
                    IsLoading = false;
                }
            });
        }

        /// <summary>
        /// 是否可以导出笔记本
        /// </summary>
        private bool CanExport(string format)
        {
            return SelectedNotebook != null && !string.IsNullOrEmpty(format);
        }

        /// <summary>
        /// 导出笔记本
        /// </summary>
        private void Export(string format)
        {
            if (SelectedNotebook == null || string.IsNullOrEmpty(format))
            {
                return;
            }

            Task.Run(async () =>
            {
                try
                {
                    IsLoading = true;
                    var filePath = await _dataService.ExportNoteBookAsync(SelectedNotebook.Id, format);
                    Console.WriteLine($"Notebook exported to: {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error exporting notebook: {ex.Message}");
                }
                finally
                {
                    IsLoading = false;
                }
            });
        }
    }
}