using System.Text.Json;
using Task_Manager.Interfaces;
using Task_Manager.Models;

namespace Task_Manager.Services
{
    public class TaskService : ITaskService
    {
        private readonly List<TodoTask> _tasks = new();
        private int _nextId = 1;
        private readonly string _dataFilePath;
        private readonly object _sync = new();

        public TaskService()
        {
            // Use TASKS_DATA_PATH environment variable if available (for Docker), otherwise use app directory
            string dataPath = Environment.GetEnvironmentVariable("TASKS_DATA_PATH") ?? AppContext.BaseDirectory;
            _dataFilePath = Path.Combine(dataPath, "tasks.json");

            // Ensure directory exists
            var directory = Path.GetDirectoryName(_dataFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            LoadFromFile();
        }

        public List<TodoTask> GetAllTasks()
        {
            lock (_sync)
            {
                return _tasks
                    .OrderBy(t => t.Status)
                    .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
                    .ThenBy(t => t.Id)
                    .ToList();
            }
        }

        public TodoTask? GetTaskById(int id)
        {
            lock (_sync)
            {
                return _tasks.FirstOrDefault(t => t.Id == id);
            }
        }

        public TodoTask CreateTask(TodoTask task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            lock (_sync)
            {
                task.Id = _nextId++;
                task.CreatedAt = DateTime.UtcNow;
                task.UpdatedAt = null;

                _tasks.Add(task);
                SaveToFile();
                return task;
            }
        }

        public bool UpdateTask(int id, TodoTask updatedTask)
        {
            if (updatedTask == null)
                throw new ArgumentNullException(nameof(updatedTask));

            lock (_sync)
            {
                var existingTask = GetTaskById(id);
                if (existingTask == null)
                    return false;

                existingTask.Title = updatedTask.Title;
                existingTask.Description = updatedTask.Description;
                existingTask.DueDate = updatedTask.DueDate;
                existingTask.Priority = updatedTask.Priority;
                existingTask.Status = updatedTask.Status;
                existingTask.UpdatedAt = DateTime.UtcNow;

                SaveToFile();
                return true;
            }
        }

        public bool DeleteTask(int id)
        {
            lock (_sync)
            {
                var existingTask = GetTaskById(id);
                if (existingTask == null)
                    return false;

                _tasks.Remove(existingTask);
                SaveToFile();
                return true;
            }
        }

        public bool UpdateTaskStatus(int id, TodoStatus status)
        {
            lock (_sync)
            {
                var existingTask = GetTaskById(id);
                if (existingTask == null)
                    return false;

                existingTask.Status = status;
                existingTask.UpdatedAt = DateTime.UtcNow;

                SaveToFile();
                return true;
            }
        }

        private void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                    return;

                var json = File.ReadAllText(_dataFilePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true
                };

                var loaded = JsonSerializer.Deserialize<List<TodoTask>>(json, options);
                if (loaded != null && loaded.Count > 0)
                {
                    _tasks.Clear();
                    _tasks.AddRange(loaded);
                    _nextId = (_tasks.Max(t => t.Id) + 1);
                }
            }
            catch
            {
                // ignore errors during load to avoid crashing the app; start with empty list
            }
        }

        private void SaveToFile()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var json = JsonSerializer.Serialize(_tasks, options);
                File.WriteAllText(_dataFilePath, json);
            }
            catch
            {
                // ignore save errors for now
            }
        }

        public void SeedSampleTasks()
        {
            lock (_sync)
            {
                if (_tasks.Count > 0)
                    return; // Don't seed if tasks already exist

                var sampleTasks = new[]
                {
                    new TodoTask
                    {
                        Title = "Complete Project Proposal",
                        Description = "Finish the Q1 project proposal document and submit for review",
                        DueDate = DateTime.Today.AddDays(3),
                        Priority = TodoPriority.High,
                        Status = TodoStatus.InProgress
                    },
                    new TodoTask
                    {
                        Title = "Review Code Changes",
                        Description = "Review pull requests from the development team",
                        DueDate = DateTime.Today.AddDays(1),
                        Priority = TodoPriority.High,
                        Status = TodoStatus.Pending
                    },
                    new TodoTask
                    {
                        Title = "Update Documentation",
                        Description = "Update API documentation with new endpoints",
                        DueDate = DateTime.Today.AddDays(5),
                        Priority = TodoPriority.Medium,
                        Status = TodoStatus.Pending
                    },
                    new TodoTask
                    {
                        Title = "Fix Login Bug",
                        Description = "Investigate and fix authentication issue reported by users",
                        DueDate = DateTime.Today.AddDays(2),
                        Priority = TodoPriority.High,
                        Status = TodoStatus.InProgress
                    },
                    new TodoTask
                    {
                        Title = "Setup Testing Environment",
                        Description = "Configure automated testing pipeline for CI/CD",
                        DueDate = DateTime.Today.AddDays(7),
                        Priority = TodoPriority.Medium,
                        Status = TodoStatus.Pending
                    },
                    new TodoTask
                    {
                        Title = "Team Meeting Prep",
                        Description = "Prepare presentation slides for sprint review meeting",
                        DueDate = DateTime.Today,
                        Priority = TodoPriority.Medium,
                        Status = TodoStatus.Completed
                    }
                };

                foreach (var task in sampleTasks)
                {
                    task.Id = _nextId++;
                    task.CreatedAt = DateTime.UtcNow;
                    _tasks.Add(task);
                }

                SaveToFile();
            }
        }
    }
}
