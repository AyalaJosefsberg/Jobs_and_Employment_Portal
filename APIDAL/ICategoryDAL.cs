using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DALAPI
{
    public interface ICategoryDAL
    {
        public IEnumerable<Category> GetAllCategories();
        public bool AddCategory(Category category);
        public bool UpdateCategory(Category category);
        public bool DeleteCategory(int id);
    }
}
