using PetCare.Models;

namespace PetCare.Data
{
    public class MascotasRepo
    {
        private static readonly List<Mascota> _mascotas = new();

        public static IReadOnlyList<Mascota> ObtenerTodos() => _mascotas.AsReadOnly();

        public static void Agregar(Mascota m) 
        { 
            _mascotas.Add(m);
        }
    }
}
