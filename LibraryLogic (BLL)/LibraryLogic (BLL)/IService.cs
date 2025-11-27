using System.Collections.Generic;

namespace LibraryLogic.Abstractions
{
    public interface IService<T>
    {
        void Add(T obj);
        void Remove(int id);
        void Update(T obj);
        T Get(int id);
        List<T> GetAll();
    }
}
