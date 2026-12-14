using SchoolManagement.Models;

namespace SchoolManagement.Services
{
    public abstract class BaseService<T> where T : BaseEntity
    {
        protected List<T> list = new List<T>();

        public abstract void Add(T item);
        public abstract void Remove(int id);
        public abstract void GetAll();
        public abstract void GetById(int id);
    }
}
