namespace Blog.Models.Pages
{
    public class QueryOptions
    {
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? OrderPropertyName { get; set; }
        public string OrderName
        {
            get
            {
                return OrderPropertyName switch
                {
                    "Name" => "Назва",
                    "TotalViews" => "Перегляди",
                    "CreatedAt" => "Дата публікації",
                    "" => "Не вибрано",
                    _ => ""
                };
            }
        }
        public bool DescendingOrder { get; set; }
        public string? SearchPropertyName { get; set; } = "Title";
        public string? SearchTerm { get; set; }
    }
}
