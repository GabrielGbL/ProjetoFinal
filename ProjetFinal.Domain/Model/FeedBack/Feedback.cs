using ProjetoFinal.Domain.Common;
using ProjetoFinal.Domain.Model.Users;  
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.FeedBack
{
    public class Feedback : AuditableEntity<int>
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public int UserId { get; set; }
        public int PropertyId { get; set; }
    }
}
