
namespace Blog.Models
{
    public class Membership
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public bool IsEnable { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
