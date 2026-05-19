using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMaker
{
    public class TaskItem
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public string Priority { get; set; }
        public DateTime Deadline { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"{Title} | {Priority} | {Deadline.ToShortDateString()} | {Status}";
        }
    }
}
