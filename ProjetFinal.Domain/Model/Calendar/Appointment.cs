using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Domain.Model.Properties;
using ProjetoFinal.Domain.Enums;
using ProjetoFinal.Domain.Common;

namespace ProjetoFinal.Domain.Model.Calendar
{
    public class Appointment : AuditableEntity<int>
    {
        public int Id { get; set; }
        public int AgendaId { get; set; }
        public Agenda? Agenda { get; set; }
        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        public DateTime Early {  get; set; }
        public DateTime End { get; set; }
        public  StatusAppointment Status {  get; set; }
        public string? Observation {  get; set; }

    }
}
