namespace ToDoList.Core.Models
{
    public class TaskItem
    {
        public const int MAX_TITLE_LENGTH = 200;
        public const int MAX_DESCRIPTION_LENGTH = 1600;

        public Guid Id { get; }
        public string Title { get; } = string.Empty;
        public string? Description { get; }
        public bool IsCompleted { get; private set; } = false; 
        public DateTime LastTimeModified { get; }

        private TaskItem(Guid id, string title, string? description, bool isCompleted, DateTime lastTimeModified)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            LastTimeModified = lastTimeModified;
        }

        public static (TaskItem TaskItem, string Error) Create(
            Guid id,
            string title,
            string? description,
            bool isCompleted, 
            DateTime lastTimeModified)
        {
            string error = Validate(title, description);

            var taskItem = new TaskItem(id, title, description, isCompleted, lastTimeModified);

            return (taskItem, error);
        }

        public static string Validate(string title, string? description)
        {
            if (string.IsNullOrEmpty(title) || title.Length > MAX_TITLE_LENGTH)
                return $"Title for your task can't be empty or longer than {MAX_TITLE_LENGTH} characters.";
            else if (description != null && description.Length > MAX_DESCRIPTION_LENGTH)
                return $"Description can't be longer than {MAX_DESCRIPTION_LENGTH} characters.";

            return string.Empty;
        }
    }
}
