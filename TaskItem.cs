using System;
using System.Collections.Generic;
using System.Text;

namespace Консольный_менеджер_задач
{
    public class TaskItem
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
