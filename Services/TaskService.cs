using System;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication1.Services
{
    public class TaskService
    {
        private readonly object _sync = new object();
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public event Action OnChange;

        public List<TaskItem> GetAll()
        {
            lock (_sync)
            {
                return _tasks
                    .Where(t => !t.IsDeleted)
                    .OrderBy(t => t.CreatedAt)
                    .Select(t => t.Clone())
                    .ToList();
            }
        }

        public TaskItem Find(Guid id)
        {
            lock (_sync)
            {
                TaskItem task = _tasks.FirstOrDefault(t => t.Id == id && !t.IsDeleted);
                return task?.Clone();
            }
        }

        public bool Add(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return false;

            lock (_sync)
            {
                _tasks.Add(new TaskItem { Title = title.Trim() });
            }

            OnChange?.Invoke();
            return true;
        }

        public void Toggle(Guid id)
        {
            lock (_sync)
            {
                TaskItem task = _tasks.FirstOrDefault(t => t.Id == id);
                if (task == null)
                    return;

                task.IsCompleted = !task.IsCompleted;
            }

            OnChange?.Invoke();
        }

        public void Delete(Guid id)
        {
            lock (_sync)
            {
                TaskItem task = _tasks.FirstOrDefault(t => t.Id == id);
                if (task == null)
                    return;

                // Мягкое удаление: задача остаётся в сервисе, но исчезает из списка
                task.IsDeleted = true;
            }

            OnChange?.Invoke();
        }

        public int Count()
        {
            lock (_sync)
            {
                return _tasks.Count(t => !t.IsDeleted);
            }
        }

        public int CountCompleted()
        {
            lock (_sync)
            {
                return _tasks.Count(t => !t.IsDeleted && t.IsCompleted);
            }
        }
    }
}
