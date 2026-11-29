using DAL;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class CategoryBL
    {
        private readonly CategoryDAL _dal = new();
        public IEnumerable<Category> GetAllCategories()
        {
            return _dal.GetAllCategories();
        }
        public bool AddCategory(Category category)
        {
            return _dal.AddCategory(category);
        }
        public bool UpdateCategory(Category category)
        {
            if (category == null || category.CategoryId <= 0 || string.IsNullOrWhiteSpace(category.CategoryName))
                return false;

            return _dal.UpdateCategory(category);
        }
        public bool DeleteCategory(int id)
        {
            if (id <= 0)
                return false;
            return _dal.DeleteCategory(id);
        }
    }
}
