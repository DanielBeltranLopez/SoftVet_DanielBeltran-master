using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class dueño
    {
    }
}
public class Dueno
{
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Direccion { get; set; }
    public List<Mascota> Mascotas { get; set; }

    public Dueno(string id, string nombre, string telefono, string direccion)
    {
        Id = id;
        Nombre = nombre;
        Telefono = telefono;
        Direccion = direccion;
        Mascotas = new List<Mascota>();
    }

    public void AgregarMascota(Mascota mascota)
    {
        Mascotas.Add(mascota);
    }

    public void EliminarMascota(string id)
    {
        Mascotas.RemoveAll(m => m.Id == id);
    }

    public Mascota BuscarMascota(string id)
    {
        return Mascotas.FirstOrDefault(m => m.Id == id);
    }
}
