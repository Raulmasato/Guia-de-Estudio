using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        T GetByNombre(string Nombre);
        List<T> GetAll();
    }
}
