using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Times
    {
        public int Id { get; }
        public TimeOnly FromHour { get; set; }
        public TimeOnly ToHour { get; set; }

        public int SessionId { get; set; }
        public Session Session { get; set; } = null!;

    }
}
