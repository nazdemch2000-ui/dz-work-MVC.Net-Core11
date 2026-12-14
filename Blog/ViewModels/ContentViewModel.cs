namespace Blog.ViewModels
{
    public class ContentViewModel
    {
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public IEnumerable<Publication> Publications { get; set; } = new List<Publication>();
    }



}
