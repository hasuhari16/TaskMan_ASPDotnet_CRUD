using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.Models
{
    public class TaskEntry
    {
        [Key]
        public int Id { get; set; }
        public string TaskName { get; set; }

        public string Description { get; set; }
        public bool IsDone { get; set; } = false;

        public DateTime TaskDate { get; set; }
    }
}
