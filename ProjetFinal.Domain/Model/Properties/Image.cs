using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Properties
{
    public class Image
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public int PropertyId { get; set; }

    }
}
