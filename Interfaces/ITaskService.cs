using Task_Manager.Models;

namespace Task_Manager.Interfaces
{
    public interface ITaskService
    {
        List<TodoTask> GetAllTasks();

        TodoTask? GetTaskById(int id);

        TodoTask CreateTask(TodoTask task);

        bool UpdateTask(int id, TodoTask updatedTask);

        bool DeleteTask(int id);

        bool UpdateTaskStatus(int id, TodoStatus status);

        void SeedSampleTasks();
    }
}