using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var catagories = context.Category.ToList();
            return View("Index", catagories);

        }
        public ViewResult Details(int id)
        {
            var catagories = context.Category.Find(id);
            return View("Details", catagories);

        }
        public ViewResult Create()
        {
            return View("Create",new Category());

        }
        public IActionResult Store(Category request)
        {
            if(ModelState.IsValid)
            {
                context.Category.Add(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
         return View("Create",request);

        }
        public RedirectToActionResult Delete(int id)
        {
            var catagories = context.Category.Find(id);
            context.Category.Remove(catagories);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        public ViewResult Edit(int id)
        {
            var category = context.Category.Find(id);
            return View("Edit", category);
        }

        public IActionResult Update(Category request)
        {
            if (ModelState.IsValid)
            {
                context.Category.Update(request);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Edit", request);
        }

    }
}
