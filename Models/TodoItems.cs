using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todolist.Shared.Models
{
    public class TodoItems
    {
        public string? Title { get; set; }
        public bool IsDone { get; set; } = false;
    }
}
