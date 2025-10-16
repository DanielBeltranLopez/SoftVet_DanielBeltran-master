using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class multilista
    {
    }
}
public class Veterinaria
{
    private List<Dueno> Duenos { get; set; }

    public Veterinaria()
    {
        Duenos = new List<Dueno>();
    }

    public void AgregarDueno(Dueno dueno)
    {
        Duenos.Add(dueno);
    }

    public void EliminarDueno(string id)
    {
        Duenos.RemoveAll(d => d.Id == id);
    }

    public Dueno BuscarDueno(string id)
    {
        return Duenos.FirstOrDefault(d => d.Id == id);
    }

    public void ActualizarDueno(Dueno duenoActualizado)
    {
        var dueno = BuscarDueno(duenoActualizado.Id);
        if (dueno != null)
        {
            dueno.Nombre = duenoActualizado.Nombre;
            dueno.Telefono = duenoActualizado.Telefono;
            dueno.Direccion = duenoActualizado.Direccion;
        }
    }
}
