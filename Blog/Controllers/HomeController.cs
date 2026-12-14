using Blog.Intefaces;
using Blog.Models;
using Blog.Models.Pages;
using Blog.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Blog.Controllers
{
    public class HomeController : Controller
    {
        private readonly ICategory _categories;
        private readonly IPublication _publications;
        //Новий код
        private readonly ISubscriber _subscribers;
        //Новий код кінець
        private readonly IWebHostEnvironment _appEnvironment;

        public HomeController(ICategory categories, IPublication publications, IWebHostEnvironment appEnvironment, ISubscriber subscribers)
        {
            _categories = categories;
            _publications = publications;
            _appEnvironment = appEnvironment;
            //Новий код
            _subscribers = subscribers;
            //Новий код кінець
        }

        public async Task<IActionResult> Index(QueryOptions? options, string? categoryId)
        {
            var allCategories = await _categories.GetAllCategoriesAsync();
            var allPublications = categoryId is not null ? await _publications.GetAllPublicationsByCategoryWithCategories(options, categoryId)
                : _publications.GetAllPublicationsWithCategories(options);
            return View(new IndexViewModel
            {
                Categories = allCategories.ToList(),
                Publications = allPublications
            });
        }
        [Route("publication")]
        public async Task<IActionResult> GetPublication(string? id, string? returnUrl)
        {
            var currentPublication = await _publications.GetPublicationWithCategoriesAsync(id);
            if (currentPublication != null)
            {
                await _publications.UpdatePublicationAsync(currentPublication);
                return View(new GetPublicationViewModel
                {
                    Publication = currentPublication,
                    ReturnUrl = returnUrl
                });
            }
            return NotFound();
        }
        //Новий код
        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (!await _subscribers.IsSubscribe(email))
            {
                await _subscribers.Subscribe(new Subscriber
                {
                    Email = email
                });
                return Content("Підписка успішно оформлена!");
            }
            else
            {
                return Content("Ви вже оформили передплату!");
            }
        }
        //Новий код кінець
        public IActionResult Privacy()
        {
            return View();
        }
    }


}
