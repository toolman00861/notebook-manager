using System.Collections.Generic;
using System.Threading.Tasks;
using NotebookManager.Models;

namespace NotebookManager.Services
{
    /// <summary>
    /// 数据服务接口，定义笔记和笔记本的持久化操作
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// 获取所有笔记本
        /// </summary>
        Task<List<NoteBook>> GetAllNoteBooksAsync();

        /// <summary>
        /// 根据ID获取笔记本
        /// </summary>
        Task<NoteBook> GetNoteBookByIdAsync(string id);

        /// <summary>
        /// 保存笔记本
        /// </summary>
        Task SaveNoteBookAsync(NoteBook notebook);

        /// <summary>
        /// 删除笔记本
        /// </summary>
        Task DeleteNoteBookAsync(string id);

        /// <summary>
        /// 获取笔记本中的所有笔记
        /// </summary>
        Task<List<Note>> GetAllNotesAsync(string notebookId);

        /// <summary>
        /// 根据ID获取笔记
        /// </summary>
        Task<Note> GetNoteByIdAsync(string notebookId, string noteId);

        /// <summary>
        /// 保存笔记
        /// </summary>
        Task SaveNoteAsync(string notebookId, Note note);

        /// <summary>
        /// 删除笔记
        /// </summary>
        Task DeleteNoteAsync(string notebookId, string noteId);

        /// <summary>
        /// 根据标签搜索笔记
        /// </summary>
        Task<List<Note>> SearchNotesByTagAsync(string tag);

        /// <summary>
        /// 根据关键词搜索笔记
        /// </summary>
        Task<List<Note>> SearchNotesByKeywordAsync(string keyword);

        /// <summary>
        /// 导出笔记本为文档
        /// </summary>
        Task<string> ExportNoteBookAsync(string notebookId, string format);
    }
}