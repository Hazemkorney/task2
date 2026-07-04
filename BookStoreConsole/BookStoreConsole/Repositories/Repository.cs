using System.Collections.Generic;
using System.Linq;
using BookStoreConsole.Entities;

namespace BookStoreConsole.Repositories
{
    public class Repository<T> : IRepository<T> where T : IEntity
    {
        private readonly List<T> _entities = new();
        private int _nextId = 1;

        public void Add(T entity)
        {
            if (entity.Id == 0)
            {
                entity.Id = _nextId++;
            }
            _entities.Add(entity);
        }

        public bool Remove(int id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                return _entities.Remove(entity);
            }
            return false;
        }

        public T? GetById(int id)
        {
            return _entities.FirstOrDefault(e => e.Id == id);
        }

        public IEnumerable<T> GetAll()
        {
            return _entities;
        }
    }
}
