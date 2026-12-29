using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class SearchService
    {
        private readonly Repository<Product> productList;
        public SearchService(Repository<Product> products)
        {
            productList = products;
        }
        #region Search

       
        public List<Product> SearchAsText(string text) 
        {
            text=text.Trim();
            List<Product> products = new List<Product>();
            foreach (var pro in productList.GetAll()) 
            {
            if(pro.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase))
                { 
                    products.Add(pro);
                }
            
            }
            return products;
        }
        public List<Product> SearchTextByLinq(string text)
        {
            text = text.Trim();
            var list = productList.GetAll().Where(x => x.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)).ToList();
            return list;
        }


        public Product? SearchIdByDoubleSystem(int id)
        {
            var list = new List<Product>(productList.GetAll());
            list.Sort((a, b) => a.Id.CompareTo(b.Id));
            int left = 0;
            int right = list.Count - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;

                if (list[mid].Id == id)
                {
                    return list[mid];      
                }
                else if (id > list[mid].Id)
                {
                    left = mid + 1;        
                }
                else
                {
                    right = mid - 1;        
                }
            }

            return null;
        }

        public Product? SearchIdByLinq(int id)
        {
            return productList.GetById(id);
        }
        #endregion


        #region Filters
        public List<Product> SearchCategoryId(int id)
        {
            var list = productList.GetAll().Where(x => x.Category.Id==id).ToList();
            return list;
        }

        public List<Product> SearchSalePrice(decimal min,decimal max)
        {
            var list=productList.GetAll().Where(x=>x.GetFinalPrice()>=min && x.GetFinalPrice()<=max).ToList();
            return list;
        }

        #endregion



    }
}
