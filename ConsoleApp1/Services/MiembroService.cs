using System.Collections.Generic;
using System.Linq;
using ConsoleApp1.Models;

namespace ConsoleApp1.Services
{
    internal class MiembroService
    {
        private List<Miembro> miembros = new List<Miembro>();
        private int siguienteId = 1;

        public List<Miembro> ObtenerTodos()
        {
            return miembros;
        }

        public void Agregar(string nombre, int edad)
        {
            miembros.Add(new Miembro
            {
                Id = siguienteId++,
                Nombre = nombre,
                Edad = edad
            });
        }

        public bool Eliminar(int id)
        {
            Miembro miembro = miembros.FirstOrDefault(x => x.Id == id);

            if (miembro == null)
                return false;

            miembros.Remove(miembro);
            return true;
        }
    }
}