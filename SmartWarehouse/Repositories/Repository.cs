using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Repositories
{
    internal class Repository<T> where T : class, IEntity

    {
        private readonly List<T> _items = new();

        public int Count=> _items.Count; 
        public T? GetById(int id)
        {
            var item=_items.FirstOrDefault(x => x.Id == id);
            return item; 
        }
        public void Add(T item)
        {
            if(!(_items.Any(x => x.Id == item.Id)))
            {
                _items.Add(item);
            }
            else
            {
                throw new InvalidOperationException($"Id'si {item.Id} olan kayıt zaten mevcut.");
            }
        }
        public bool Remove(int id)
        {
            var item = GetById(id);
            if (item == null)
            {
                return false;
            }
            return _items.Remove(item);
        }
        public IReadOnlyList<T> GetAll()
        {
            return _items.AsReadOnly();
        }

        public IEnumerable<T> Find(Func<T, bool> predicate)
        {
            return _items.Where(predicate);
        }



    }
}
