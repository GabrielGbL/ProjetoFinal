using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Domain.Core.Repositories;
using ProjetoFinal.Domain.Model.Calendar;
using ProjetoFinal.Infra.Data;


namespace ProjetoFinal.Infra.Repositories
{
    internal class AgendaRepository : Repository<Agenda, int>, IAgendaRepository
    {
        public AgendaRepository(ApplicationDbContext context) : base(context)
        {
        }

        //public async Task<Agenda> GetByUserIdAsync (int userId)
        //{ 
        //    return await _dbContext.Agendas
        //        .Include( a => a.Compromisso)
        //        .FirstOrDefaultAsync(a=>userId == a.UserId);
        //}
        //public async Task  CreateAgendaAsync(Appointment appointment)
        //{
        //    _dbContext.Appointments.Add(appointment);
        //    await _dbContext.SaveChangesAsync();
        //}
        //public async Task<List<Appointment>> ObterCompromissosAsync(int agendaId)
        //{
        //    return await _dbContext.Appointments
        //        .Where(c => c.Id == agendaId)
        //        .ToListAsync();
        //}

        public async Task<Agenda?> GetByUserIdAsync(int userId)
        {
            return await _dbContext.Agendas
                .Include( a => a.Compromisso)
                .FirstOrDefaultAsync(a=>userId == a.UserId);
        }

        public async Task AdicionarCompromissoAsync(Appointment appointment)
        {
            _dbContext.Appointments.Add(appointment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetAgendaAsync(int agendaId)
        {
            return await _dbContext.Appointments
                .Where  (c => c.Id == agendaId)
                .ToListAsync();
        }
    }
}
