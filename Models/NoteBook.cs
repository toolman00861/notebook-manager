using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace NotebookManager.Models
{
    /// <summary>
    /// 表示一个笔记本，包含多个笔记/知识卡片
    /// </summary>
    public class NoteBook : INotifyPropertyChanged
    {
        private string _id;
        private string _name;
        private string _description;
        private DateTime _createdAt;
        private DateTime _updatedAt;
        private ObservableCollection<Note> _notes;

        /// <summary>
        /// 笔记本的唯一标识符
        /// </summary>
        public string Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 笔记本名称
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 笔记本描述
        /// </summary>
        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 笔记本创建时间
        /// </summary>
        public DateTime CreatedAt
        {
            get => _createdAt;
            set
            {
                if (_createdAt != value)
                {
                    _createdAt = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 笔记本最后更新时间
        /// </summary>
        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set
            {
                if (_updatedAt != value)
                {
                    _updatedAt = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 笔记本中的笔记集合
        /// </summary>
        public ObservableCollection<Note> Notes
        {
            get => _notes;
            set
            {
                if (_notes != value)
                {
                    _notes = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 创建一个新的笔记本实例
        /// </summary>
        public NoteBook()
        {
            Id = Guid.NewGuid().ToString();
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            Notes = new ObservableCollection<Note>();
        }

        /// <summary>
        /// 添加一个笔记到笔记本
        /// </summary>
        public void AddNote(Note note)
        {
            Notes.Add(note);
            UpdatedAt = DateTime.Now;
        }

        /// <summary>
        /// 从笔记本中移除一个笔记
        /// </summary>
        public bool RemoveNote(string noteId)
        {
            var note = Notes.FirstOrDefault(n => n.Id == noteId);
            if (note != null)
            {
                Notes.Remove(note);
                UpdatedAt = DateTime.Now;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 属性变更事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 触发属性变更事件
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}