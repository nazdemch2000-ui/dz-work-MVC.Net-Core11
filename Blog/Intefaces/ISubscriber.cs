using Blog.Models;

namespace Blog.Intefaces
{
    public interface ISubscriber
    {
        Task Subscribe(Subscriber subscriber);
        Task<bool> IsSubscribe(string email);
    }

}
