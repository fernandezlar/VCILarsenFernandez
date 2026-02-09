using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VCILarsenFernandez.Models;

namespace VCILarsenFernandez.Repositories
{
    public class ContactoRepository : IContactoRepository
    {
        private readonly string _rutaArchivo =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "contactos.json");

        public List<Contacto> ObtenerTodos()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Contacto>();

            var json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Contacto>>(json) ?? new List<Contacto>();
        }

        public void GuardarTodos(List<Contacto> contactos)
        {
            var json = JsonSerializer.Serialize(contactos, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_rutaArchivo, json);
        }
    }
}
