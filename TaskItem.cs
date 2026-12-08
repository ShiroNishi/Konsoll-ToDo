using System;
using System.Collections.Generic;
using System.Text;

namespace Konsoll_ToDo
{
    internal class TaskItem
    {
        public string Title;
        public string Desc;
        public string Deadline;
        public bool Status;

        public TaskItem(string title, string desc, string deadline="none")
        {
            Title = title;
            Desc = desc;
            Deadline = deadline;
            Status = false;
        }
    }
}
