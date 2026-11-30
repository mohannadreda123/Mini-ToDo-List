using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_ToDo_List
{
    internal class Task
    {
        public string disc;
        public string status;
        public Task(string disc)
        {
            this.disc = disc;
            this.status = "Pending";
        }
    }
}
