using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjetoFinal.Domain.Enums;

namespace ProjetoFinal.Domain.Model.Properties;

public class Address
{
    public int Id { get; set; }
    public string StreetOne { get; set; }
    public string StreetTwo { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
   // public AddressType AddressType { get; set; }

    protected Address()
    {
    }

    public Address(int id, string streetOne, string streetTwo, string city, string state, string postalCode, string country)
    {
        this.Id = id;
        this.StreetOne = streetOne;
        this.StreetTwo = streetTwo;
        this.City = city;
        this.State = state;
        this.PostalCode = postalCode;
        this.Country = country;
    }



}

