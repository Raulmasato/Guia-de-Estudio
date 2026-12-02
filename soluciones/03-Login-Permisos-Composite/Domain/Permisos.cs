using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain
{
    // ============================================================
    // PATRÓN COMPOSITE (estructural)
    // Componente = Componente (abstracta): lo común a simples y compuestas
    // Hoja       = Patente  → funcionalidad SIMPLE (atómica), ej. "Alta de venta"
    // Compuesto  = Familia  → funcionalidad COMPUESTA: contiene Componentes
    //              (patentes y/u otras familias). Un "perfil" es una Familia.
    // El cliente trata a todos igual: llama ObtenerPatentes() sin preguntar qué es.
    // ============================================================

    public abstract class Componente
    {
        protected Componente(int id, string nombre)
        {
            Id = id;
            Nombre = nombre;
        }

        public int Id { get; private set; }
        public string Nombre { get; private set; }

        public abstract IList<Componente> Hijos { get; }
        public abstract void Agregar(Componente componente);
        public abstract void Quitar(Componente componente);

        /// <summary>Todas las funcionalidades simples que hay "debajo" de este componente.</summary>
        public abstract List<Patente> ObtenerPatentes();

        /// <summary>True si este componente es (o contiene, a cualquier profundidad) al otro.</summary>
        public abstract bool Contiene(Componente otro);

        public override string ToString()
        {
            return Nombre;
        }
    }

    /// <summary>HOJA: funcionalidad simple. Tiene un código que la UI usa para saber qué abrir.</summary>
    public class Patente : Componente
    {
        public Patente(int id, string nombre, string codigo) : base(id, nombre)
        {
            Codigo = codigo;
        }

        public string Codigo { get; private set; }

        public override IList<Componente> Hijos
        {
            get { return new List<Componente>().AsReadOnly(); }   // una hoja no tiene hijos
        }

        public override void Agregar(Componente componente)
        {
            throw new InvalidOperationException("Una patente (funcionalidad simple) no puede contener otros permisos.");
        }

        public override void Quitar(Componente componente)
        {
            throw new InvalidOperationException("Una patente (funcionalidad simple) no tiene hijos.");
        }

        public override List<Patente> ObtenerPatentes()
        {
            return new List<Patente> { this };
        }

        public override bool Contiene(Componente otro)
        {
            return ReferenceEquals(this, otro);
        }
    }

    /// <summary>COMPUESTO: funcionalidad compuesta (o perfil). Puede tener patentes y otras familias.</summary>
    public class Familia : Componente
    {
        private readonly List<Componente> _hijos = new List<Componente>();

        public Familia(int id, string nombre) : base(id, nombre) { }

        public override IList<Componente> Hijos
        {
            get { return _hijos.AsReadOnly(); }
        }

        public override void Agregar(Componente componente)
        {
            if (componente == null)
                throw new ArgumentNullException("componente");

            if (_hijos.Contains(componente))
                throw new InvalidOperationException(componente.Nombre + " ya pertenece a " + Nombre + ".");

            // Evita ciclos: A contiene B y B contiene A → recursión infinita.
            if (componente.Contiene(this))
                throw new InvalidOperationException("No se puede agregar " + componente.Nombre + ": generaría un ciclo.");

            _hijos.Add(componente);
        }

        public override void Quitar(Componente componente)
        {
            _hijos.Remove(componente);
        }

        public override List<Patente> ObtenerPatentes()
        {
            // Recursión: cada hijo resuelve sus propias patentes (sea hoja o compuesto).
            List<Patente> resultado = new List<Patente>();
            foreach (Componente hijo in _hijos)
            {
                foreach (Patente p in hijo.ObtenerPatentes())
                {
                    if (!resultado.Contains(p)) resultado.Add(p);
                }
            }
            return resultado;
        }

        public override bool Contiene(Componente otro)
        {
            if (ReferenceEquals(this, otro)) return true;
            return _hijos.Any(h => h.Contiene(otro));
        }
    }
}
