using ProjetoFinal.Domain.Model.FeedBack;
using ProjetoFinal.Domain.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Infra.Data;
using ProjetoFinal.Domain.Model.Users;
using ProjetoFinal.Domain.Model.Properties;

namespace ProjetoFinal.Infra.Repositories
{
    internal class FeedbackRepository : Repository<Feedback, int>, IFeedbackRepository
    {
        protected FeedbackRepository (ApplicationDbContext context) : base(context)
        {

        }

        public async Task CreateFeedbackAsync(Feedback feedback)
        {
            _dbContext.Feedbacks.Add(feedback);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteFeedbackAsync(int feedbackId)
        {
            var feedback = await _dbContext.Feedbacks.FindAsync(feedbackId);
            if (feedback == null)
            {
                return false;
            }

            _dbContext.Feedbacks.Remove(feedback);
            await _dbContext.SaveChangesAsync();

            return true;

        }

        public async Task<List<Feedback>> GetAllFeedbackByPropertyIdAsync(int propertyId)
        {
           return await _dbContext.Feedbacks.Where(a=> a.PropertyId == propertyId).ToListAsync();
        }

        public async Task<Feedback> UpdateFeedbackAsync( Feedback feedback)
        {
            _dbContext.Entry(feedback).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return feedback;
        }
    }   
}
