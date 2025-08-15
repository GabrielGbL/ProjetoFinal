using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ProjetoFinal.Domain.Common;

namespace ProjetoFinal.Domain.Model.Properties
{
    public class Property : AuditableEntity<int>
    {
        public int Id { get; private set; }
        public string Tittle { get; private set; }
        public string Description { get; private set; }
        public decimal Price {  get; private set; }

        public Address Address { get; private set; }
        public List<Feature> Features { get; private set; } = new List<Feature>();
        public List<Image> Images { get; private set; } = new List<Image>();


        protected Property() 
        { 
        }
       
        public Property(int id, string tittle, string description, decimal price, Address address)
        {
            this.Id = id;
            this.Tittle = tittle;
            this.Description = description;
            this.Price = price;
            this.Address = address;
        }

        public void AddFeature(Feature feature) 
        {
            if(!Features.Any(f=>f.Name == feature.Name))Features.Add(feature);
        }

        public void AddImage(Image image) 
        {
            if(!Images.Any(i => i.Url == image.Url))Images.Add(image);
        }
    }
}
