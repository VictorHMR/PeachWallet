using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeachWallet.Database.Models
{
    public class Notes: BaseSQLiteModel
    {
        public int? ShareId { get; set; }
        public string Title { get; set; } = "";
        public string Document { get; set; } = "";
        public string Preview { get; set; } = "";
        public int PendingSync { get; set; }
        public int PinnedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


    }
}
