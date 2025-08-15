using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Domain.Model.Properties
{
    public class Feature
    {
        public int Id { get; set; }
        public string Name { get; set; }


        protected Feature(int id) { }

        public Feature(string name) 
        {

            this.Name = name;
        }


    }
}
