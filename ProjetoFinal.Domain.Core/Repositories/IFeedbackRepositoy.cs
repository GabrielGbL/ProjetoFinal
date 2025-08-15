using ProjetoFinal.Domain.Model.FeedBack;
using ProjetoFinal.Domain.Model.Users;
using ProjetoFinal.Domain.Model.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Core.Repositories
{
    public interface IFeedbackRepository
    {
        Task CreateFeedbackAsync (Feedback feedback);
        Task <List<Feedback>> GetAllFeedbackByPropertyIdAsync(int propertyId);
        Task<bool> DeleteFeedbackAsync(int feedbackId);
        Task<Feedback> UpdateFeedbackAsync (Feedback feedback);

    }
}
