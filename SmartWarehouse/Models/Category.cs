using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class Category : IEntity
    {
        private static int _id;

        public Category(string name, string description)
        {
            Id = ++_id;
            Name = name;
            Description = description;
        }

        public int Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }

        //GetHashCode() metotları override edilmelidir. Bunun neden gerekli olduğu README'de açıklanmalıdır.
        public override bool Equals(object? obj)
        {
            return obj is Category other && other.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }


    }
}
