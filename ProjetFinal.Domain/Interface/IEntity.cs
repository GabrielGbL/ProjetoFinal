using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Interface;

public interface IEntity<TId>
{
    public TId Id { get;  }

}
