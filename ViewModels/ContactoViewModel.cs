using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VCILarsenFernandez.Models;
using VCILarsenFernandez.Repositories;

namespace VCILarsenFernandez.ViewModels
{
    public partial class ContactoViewModel : ObservableObject
    {
        private readonly IContactoRepository _repository;

        public ObservableCollection<Contacto> Contactos { get; } =
            new ObservableCollection<Contacto>();

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private string telefono = string.Empty;

        [ObservableProperty]
        private Contacto? contactoSeleccionado;

        public ContactoViewModel()
        {
            _repository = new ContactoRepository();
            CargarContactos();
        }

        private void CargarContactos()
        {
            var lista = _repository.ObtenerTodos();
            Contactos.Clear();
            foreach (var c in lista)
                Contactos.Add(c);
        }

        [RelayCommand]
        private void Agregar()
        {
            var nuevo = new Contacto
            {
                Nombre = Nombre,
                Correo = Correo,
                Telefono = Telefono
            };

            Contactos.Add(nuevo);
            GuardarCambios();
            LimpiarCampos();
        }

        [RelayCommand]
        private void Eliminar()
        {
            if (ContactoSeleccionado == null) return;
            Contactos.Remove(ContactoSeleccionado);
            ContactoSeleccionado = null;
            GuardarCambios();
            LimpiarCampos();
        }
        partial void OnContactoSeleccionadoChanged(Contacto? value)
        {
            if (value == null) return;

            Nombre = value.Nombre;
            Correo = value.Correo;
            Telefono = value.Telefono;
        }

        [RelayCommand]
        private void Modificar()
        {
            if (ContactoSeleccionado == null) return;

            ContactoSeleccionado.Nombre = Nombre;
            ContactoSeleccionado.Correo = Correo;
            ContactoSeleccionado.Telefono = Telefono;

            GuardarCambios();
            LimpiarCampos() ;
        }

        private void GuardarCambios()
        {
            _repository.GuardarTodos(Contactos.ToList());
        }

        private void LimpiarCampos()
        {
            Nombre = string.Empty;
            Correo = string.Empty;
            Telefono = string.Empty;
        }
    }
}
