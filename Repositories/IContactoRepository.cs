using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VCILarsenFernandez.Models;

namespace VCILarsenFernandez.Repositories
{
    public interface IContactoRepository
    {
        List<Contacto> ObtenerTodos();
        void GuardarTodos(List<Contacto> contactos);
    }
}
