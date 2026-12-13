using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesWebMvc.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<Seller> Sellers { get; set; } = new List<Seller>();

        public Department()
        {
        }

        public Department(int id, string name)
        {
            Id = id;
            Name = name;
        }

        //Adicionando Vendedor
        public void AddSeller(Seller seller)
        {
            Sellers.Add(seller);
        }

        //Calcular total de vendas do departamento para um período
        public double TotalSaler(DateTime initial, DateTime final)
        {
            //Para calcular o total de vendas de cada vendedor do departamento usamos o método de total da classe Seller
            return Sellers.Sum(seller => seller.TotalSales(initial, final));
        }

    }
}
