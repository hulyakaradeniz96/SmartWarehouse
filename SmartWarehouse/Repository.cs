using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse
{
    internal class Repository<T> where T : class, IEntity

    {
        private readonly List<T> _items = new();

        public void Add(T item)
        {
            if(!(_items.Any(x => x.Id == item.Id)))
            {

            }
        }
        public bool Remove(int id)
        {
            return true;
        }
        //public T? GetById(int id)

        //public IReadOnlyList<T> GetAll() 
       // public IEnumerable<T> Find(Func<T, bool> predicate) 
        public int Count { get; }

    }
}
