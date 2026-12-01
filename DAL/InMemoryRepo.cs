using DOMAIN;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class InMemoryRepo<T> : IRepository<T> where T : class
    {
        private List<T> usuarios = new List<T>();

        public void Add(T item)
        {
            usuarios.Add(item);
        }

        public void Remove(T item)
        {
            usuarios.Remove(item);
        }
        
        public T GetByNombre(string nombre)
        {
            var prop = typeof(T).GetProperty("Nombre");
            if (prop == null) return null;

            return usuarios.FirstOrDefault(i =>
            {
                return (prop.GetValue(i) as string) == nombre;
            });
        }

        public List<T> GetAll()
        {
            return new List<T>(usuarios);
        }
    }
}
