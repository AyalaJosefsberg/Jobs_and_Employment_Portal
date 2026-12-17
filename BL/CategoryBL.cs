using DALAPI;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class CategoryBL
    {
        public readonly ICategoryDAL _categoryDAL;
        public CategoryBL(ICategoryDAL categoryDAL)
        {
                _categoryDAL = categoryDAL;
        }
        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryDAL.GetAllCategories();
        }
        public bool AddCategory(Category category)
        {
            return _categoryDAL.AddCategory(category);
        }
        public bool UpdateCategory(Category category)
        {
            if (category == null || category.CategoryId <= 0 || string.IsNullOrWhiteSpace(category.CategoryName))
                return false;

            return _categoryDAL.UpdateCategory(category);
        }
        public bool DeleteCategory(int id)
        {
            if (id <= 0)
                return false;
            return _categoryDAL.DeleteCategory(id);
        }
    }
}
