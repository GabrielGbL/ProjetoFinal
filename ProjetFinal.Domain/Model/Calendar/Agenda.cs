using ProjetoFinal.Domain.Common;
using ProjetoFinal.Domain.Model.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Calendar
{
    public class Agenda : AuditableEntity<int>
    {
        public int Id { get; set; }
        public int UserId {  get; set; }
        public User User { get; set; }
        public string AgendaName { get; set; }
        public ICollection<Appointment> Compromisso { get; set; } = new List<Appointment>();

    }
}
