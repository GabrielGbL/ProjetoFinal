using ProjetoFinal.Domain.Enums;
using ProjetoFinal.Domain.Model.FeedBack;
using ProjetoFinal.Domain.Model.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Users;

public class RegisteredUser : User
{
    public RegisteredUser()
    {
        Roles = Enums.UserRole.RegisteredUser;
    }

    // A lista de imóveis favoritos do utilizador.
    // Esta é uma relação muitos-para-muitos entre RegisteredUser e Property.
    public virtual List<Property> FavoriteProperties { get; set; }

    // A lista de avaliações que o utilizador fez.
    // Esta é uma relação 1-para-muitos entre RegisteredUser e Feedback.
    public virtual List<Feedback> Feedbacks { get; set; }

    // Outras propriedades específicas para um RegisteredUser podem ser adicionadas aqui
}