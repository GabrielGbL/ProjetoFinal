using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Domain.Interface;

namespace ProjetoFinal.Domain.Common;

public class AuditableEntity<TId> : SoftDelete<TId>, 
    IEntity<TId>,ISoftDeleted, IAuditableEntity<int>     
    {
        public DateTime Created { get; protected set; }
        public int CreatedBy { get; protected set; }
        public DateTime Updated { get; protected set; }
        public int UpdatedBy { get; protected set; }
    }
    


