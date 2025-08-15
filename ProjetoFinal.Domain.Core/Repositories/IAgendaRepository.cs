using ProjetoFinal.Domain.Model.Calendar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IAgendaRepository
    {
        Task<Agenda?> GetByUserIdAsync(int userId);
        //Task<Agenda?> GetById(int id); 
        //Task CreateAgendaAsync(Agenda agenda);
        Task AdicionarCompromissoAsync(Appointment appointment);
        Task<List<Agenda>> GetAgendaAsync(int agendaId);

    }
}
