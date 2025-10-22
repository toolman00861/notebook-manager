using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using NotebookManager.Models;

namespace NotebookManager.Services
{
    /// <summary>
    /// 基于JSON文件的数据持久化服务实现
    /// </summary>
    public class JsonDataService : IDataService
    {
        private readonly string _dataDirectory;
        private readonly string _notebooksDirectory;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// 创建一个新的JSON数据服务实例
        /// </summary>
        public JsonDataService()
        {
            // 设置数据存储目录
            _dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NotebookManager");
            _notebooksDirectory = Path.Combine(_dataDirectory, "Notebooks");
            
            // 确保目录存在
            Directory.CreateDirectory(_dataDirectory);
            Directory.CreateDirectory(_notebooksDirectory);

            // 配置JSON序列化选项
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        /// <summary>
        /// 获取所有笔记本
        /// </summary>
        public async Task<List<NoteBook>> GetAllNoteBooksAsync()
        {
            var notebooks = new List<NoteBook>();
            var notebookFiles = Directory.GetFiles(_notebooksDirectory, "*.json");

            foreach (var file in notebookFiles)
            {
                try
                {
                    var json = await File.ReadAllTextAsync(file);
                    var notebook = JsonSerializer.Deserialize<NoteBook>(json, _jsonOptions);
                    if (notebook != null)
                    {
                        notebooks.Add(notebook);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading notebook: {ex.Message}");
                }
            }

            return notebooks;
        }

        /// <summary>
        /// 根据ID获取笔记本
        /// </summary>
        public async Task<NoteBook> GetNoteBookByIdAsync(string id)
        {
            var filePath = GetNotebookFilePath(id);
            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                var json = await File.ReadAllTextAsync(filePath);
                return JsonSerializer.Deserialize<NoteBook>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading notebook: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 保存笔记本
        /// </summary>
        public async Task SaveNoteBookAsync(NoteBook notebook)
        {
            if (notebook == null)
            {
                throw new ArgumentNullException(nameof(notebook));
            }

            notebook.UpdatedAt = DateTime.Now;
            var filePath = GetNotebookFilePath(notebook.Id);
            var json = JsonSerializer.Serialize(notebook, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }

        /// <summary>
        /// 删除笔记本
        /// </summary>
        public Task DeleteNoteBookAsync(string id)
        {
            var filePath = GetNotebookFilePath(id);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 获取笔记本中的所有笔记
        /// </summary>
        public async Task<List<Note>> GetAllNotesAsync(string notebookId)
        {
            var notebook = await GetNoteBookByIdAsync(notebookId);
            return notebook?.Notes?.ToList() ?? new List<Note>();
        }

        /// <summary>
        /// 根据ID获取笔记
        /// </summary>
        public async Task<Note> GetNoteByIdAsync(string notebookId, string noteId)
        {
            var notebook = await GetNoteBookByIdAsync(notebookId);
            return notebook?.Notes?.FirstOrDefault(n => n.Id == noteId);
        }

        /// <summary>
        /// 保存笔记
        /// </summary>
        public async Task SaveNoteAsync(string notebookId, Note note)
        {
            if (note == null)
            {
                throw new ArgumentNullException(nameof(note));
            }

            var notebook = await GetNoteBookByIdAsync(notebookId);
            if (notebook == null)
            {
                throw new InvalidOperationException($"Notebook with ID {notebookId} not found");
            }

            note.UpdatedAt = DateTime.Now;
            var existingNote = notebook.Notes.FirstOrDefault(n => n.Id == note.Id);
            if (existingNote != null)
            {
                // 更新现有笔记
                var index = notebook.Notes.IndexOf(existingNote);
                notebook.Notes[index] = note;
            }
            else
            {
                // 添加新笔记
                notebook.Notes.Add(note);
            }

            notebook.UpdatedAt = DateTime.Now;
            await SaveNoteBookAsync(notebook);
        }

        /// <summary>
        /// 删除笔记
        /// </summary>
        public async Task DeleteNoteAsync(string notebookId, string noteId)
        {
            var notebook = await GetNoteBookByIdAsync(notebookId);
            if (notebook == null)
            {
                return;
            }

            var note = notebook.Notes.FirstOrDefault(n => n.Id == noteId);
            if (note != null)
            {
                notebook.Notes.Remove(note);
                notebook.UpdatedAt = DateTime.Now;
                await SaveNoteBookAsync(notebook);
            }
        }

        /// <summary>
        /// 根据标签搜索笔记
        /// </summary>
        public async Task<List<Note>> SearchNotesByTagAsync(string tag)
        {
            var notebooks = await GetAllNoteBooksAsync();
            return notebooks
                .SelectMany(nb => nb.Notes)
                .Where(n => n.Tags != null && n.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// 根据关键词搜索笔记
        /// </summary>
        public async Task<List<Note>> SearchNotesByKeywordAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Note>();
            }

            var notebooks = await GetAllNoteBooksAsync();
            return notebooks
                .SelectMany(nb => nb.Notes)
                .Where(n => 
                    (n.Title != null && n.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                    (n.Content != null && n.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        /// <summary>
        /// 导出笔记本为文档
        /// </summary>
        public async Task<string> ExportNoteBookAsync(string notebookId, string format)
        {
            var notebook = await GetNoteBookByIdAsync(notebookId);
            if (notebook == null)
            {
                throw new InvalidOperationException($"Notebook with ID {notebookId} not found");
            }

            var exportDirectory = Path.Combine(_dataDirectory, "Exports");
            Directory.CreateDirectory(exportDirectory);

            var fileName = $"{notebook.Name}_{DateTime.Now:yyyyMMdd_HHmmss}";
            var filePath = Path.Combine(exportDirectory, $"{fileName}.{format.ToLower()}");

            // 根据格式导出
            switch (format.ToLower())
            {
                case "txt":
                    await ExportToTextAsync(notebook, filePath);
                    break;
                case "md":
                    await ExportToMarkdownAsync(notebook, filePath);
                    break;
                default:
                    throw new NotSupportedException($"Export format {format} is not supported");
            }

            return filePath;
        }

        /// <summary>
        /// 导出为纯文本格式
        /// </summary>
        private async Task ExportToTextAsync(NoteBook notebook, string filePath)
        {
            using var writer = new StreamWriter(filePath);
            await writer.WriteLineAsync($"# {notebook.Name}");
            await writer.WriteLineAsync();
            
            if (!string.IsNullOrEmpty(notebook.Description))
            {
                await writer.WriteLineAsync(notebook.Description);
                await writer.WriteLineAsync();
            }

            foreach (var note in notebook.Notes)
            {
                await writer.WriteLineAsync($"## {note.Title}");
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(note.Content);
                
                if (note.Tags != null && note.Tags.Count > 0)
                {
                    await writer.WriteLineAsync();
                    await writer.WriteLineAsync($"Tags: {string.Join(", ", note.Tags)}");
                }
                
                await writer.WriteLineAsync();
                await writer.WriteLineAsync("---");
                await writer.WriteLineAsync();
            }
        }

        /// <summary>
        /// 导出为Markdown格式
        /// </summary>
        private async Task ExportToMarkdownAsync(NoteBook notebook, string filePath)
        {
            using var writer = new StreamWriter(filePath);
            await writer.WriteLineAsync($"# {notebook.Name}");
            await writer.WriteLineAsync();
            
            if (!string.IsNullOrEmpty(notebook.Description))
            {
                await writer.WriteLineAsync(notebook.Description);
                await writer.WriteLineAsync();
            }

            foreach (var note in notebook.Notes)
            {
                await writer.WriteLineAsync($"## {note.Title}");
                await writer.WriteLineAsync($"*Created: {note.CreatedAt:yyyy-MM-dd HH:mm:ss} | Updated: {note.UpdatedAt:yyyy-MM-dd HH:mm:ss}*");
                await writer.WriteLineAsync();
                await writer.WriteLineAsync(note.Content);
                
                if (note.Tags != null && note.Tags.Count > 0)
                {
                    await writer.WriteLineAsync();
                    await writer.WriteLineAsync($"**Tags**: {string.Join(", ", note.Tags.Select(t => $"`{t}`"))}");
                }
                
                await writer.WriteLineAsync();
                await writer.WriteLineAsync("---");
                await writer.WriteLineAsync();
            }
        }

        /// <summary>
        /// 获取笔记本文件路径
        /// </summary>
        private string GetNotebookFilePath(string notebookId)
        {
            return Path.Combine(_notebooksDirectory, $"{notebookId}.json");
        }
    }
}