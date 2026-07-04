using System.Collections.Generic;
using BookStoreConsole.Entities;

namespace BookStoreConsole.Repositories
{
    public interface IRepository<T> where T : IEntity
    {
        void Add(T entity);
        bool Remove(int id);
        T? GetById(int id);
        IEnumerable<T> GetAll();
    }
}
