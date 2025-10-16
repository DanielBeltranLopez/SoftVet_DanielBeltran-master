using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinal
{
    internal class mascota
    {
    }
}
public class Mascota
{
    public string Id { get; set; }
    public string Nombre { get; set; }
    public string Sexo { get; set; }
    public string Raza { get; set; }

    public Mascota(string id, string nombre, string sexo, string raza)
    {
        Id = id;
        Nombre = nombre;
        Sexo = sexo;
        Raza = raza;
    }
}
