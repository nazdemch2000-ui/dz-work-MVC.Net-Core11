using Blog.Models.Pages;

public interface IPublication
{
    PagedList<Publication> GetAllPublicationsWithCategories(QueryOptions options); Task<IEnumerable<Publication>> GetAllPublicationsWithCategoriesAsync();
    Task<Publication?> GetPublicationAsync(string id);
    Task<Publication?> GetPublicationWithCategoriesAsync(string id);
    Task<PagedList<Publication>> GetAllPublicationsByCategoryWithCategories(QueryOptions options, string id);
    Task UpdateViewsAsync(string id);
    Task<IEnumerable<Publication>> GetFourRandomPublicationsAsync(string id);
    Task AddPublicationAsync(Publication publication);
    Task UpdatePublicationAsync(Publication publication);
    Task DeletePublicationAsync(Publication publication);
}


