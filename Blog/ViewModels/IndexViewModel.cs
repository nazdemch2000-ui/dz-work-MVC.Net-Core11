using Blog.Models;
using Blog.Models.Pages;

namespace Blog.ViewModels
{
    public class IndexViewModel
    {
        public PagedList<Publication> Publications { get; set; } = default!;
        public List<Category> Categories { get; set; } = new List<Category>();
    }

}
