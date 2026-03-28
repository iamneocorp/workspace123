using CommonLibrary.Models;

namespace dotnetapp2.Repositories
{
    public interface ICartRepository
    {
        Cart FindById(long id);
        Cart FindByUserId(long userId);
        Cart Save(Cart cart);
        void Delete(Cart cart);
    }
}
