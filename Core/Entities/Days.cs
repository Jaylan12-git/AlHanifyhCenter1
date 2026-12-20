using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Days
    {
        public int Id { get; }
        public string Day  { get; }

        public int SessionId { get; set; }
        public Session Session { get; set; } = null!;
    }
}
