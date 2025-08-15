using ProjetoFinal.Domain.Model.Calendar;
using ProjetoFinal.Domain.Model.Properties;
namespace ProjetoFinal.Domain.Model.Users;

public class RealStateAgent : User
{
    public int? ManagerId { get; set; }
    //public Manager Manager { get; set; }
    public virtual List<Property> PropertiesListings { get; set; }  
    public  virtual List<Agenda> Agendas { get; set; }

   
    public RealStateAgent()
    {
        Roles = Enums.UserRole.RealStateAgent;
    }
}
