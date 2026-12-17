using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALAPI;
using Entities;

namespace DAL
{
    public class CategoryDAL:ICategoryDAL
    {
        public IEnumerable<Category> GetAllCategories()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Categories.ToList();
            }
            catch
            {
                return null;
            }
        }
        public bool AddCategory(Category category)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Categories.Add(category);
                ctx.SaveChanges();
                return true;

            }
            catch
            {
                return false;
            }
        }
        public bool UpdateCategory(Category category)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Categories.Update(category);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public bool DeleteCategory(int id)
        {
            try
            {
                using DBContext ctx = new();
                var category = ctx.Categories.Find(id);
                if (category == null) return false;

                ctx.Categories.Remove(category);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
