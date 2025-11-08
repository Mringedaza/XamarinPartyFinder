using DBSqlite.Models;
using System;
using Xamarin.Forms;

namespace DBSqlite
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CargarUsuariosAsync();
        }

        // ✅ Registrar
        private async void btnRegistrar_Clicked(object sender, EventArgs e)
        {
            if (ValidarDatos())
            {
                Usuario usuario = new Usuario
                {
                    Nombre = txtNombre.Text?.Trim(),
                    Apellido = txtApellido.Text?.Trim(),
                    Email = txtEmail.Text?.Trim(),
                    Password = txtPassword.Text
                };

                await App.SQLiteDB.SaveUsuarioAsync(usuario);

                LimpiarCampos();
                await DisplayAlert("Éxito", "Usuario guardado correctamente", "OK");
                await CargarUsuariosAsync();
            }
            else
            {
                await DisplayAlert("Error", "Por favor complete todos los campos", "OK");
            }
        }

        // ✅ Cargar lista
        private async System.Threading.Tasks.Task CargarUsuariosAsync()
        {
            var usuarios = await App.SQLiteDB.GetsUsuarioAsync();
            lisUsuarios.ItemsSource = usuarios;
        }

        // ✅ Validar
        private bool ValidarDatos()
        {
            return !string.IsNullOrWhiteSpace(txtNombre.Text)
                && !string.IsNullOrWhiteSpace(txtApellido.Text)
                && !string.IsNullOrWhiteSpace(txtEmail.Text)
                && !string.IsNullOrWhiteSpace(txtPassword.Text);
        }

       
        private void LimpiarCampos()
        {
            txtUsuarioId.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";

            txtUsuarioId.IsVisible = false;
            btnActualizar.IsVisible = false;
            btnRegistrar.IsVisible = true;
            btnEliminar.IsVisible = false;
        }

        // ✅ Seleccionar usuario para editar
        private async void lisUsuarios_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem == null)
                return;

            var usuario = (Usuario)e.SelectedItem;

            var datos = await App.SQLiteDB.GetUsuarioByIdAsync(usuario.UsuarioId);
            if (datos != null)
            {
                txtUsuarioId.Text = datos.UsuarioId.ToString();
                txtNombre.Text = datos.Nombre;
                txtApellido.Text = datos.Apellido;
                txtEmail.Text = datos.Email;
                txtPassword.Text = datos.Password;

                txtUsuarioId.IsVisible = true;
                btnActualizar.IsVisible = true;
                btnRegistrar.IsVisible = false;
                btnVolver.IsVisible = true;
                btnEliminar.IsVisible = true;
            }

            lisUsuarios.SelectedItem = null; // Limpia selección
        }

        // ✅ Actualizar usuario
        private async void btnActualizar_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUsuarioId.Text))
            {
                Usuario usuario = new Usuario
                {
                    UsuarioId = Convert.ToInt32(txtUsuarioId.Text),
                    Nombre = txtNombre.Text?.Trim(),
                    Apellido = txtApellido.Text?.Trim(),
                    Email = txtEmail.Text?.Trim(),
                    Password = txtPassword.Text

                   
                };

                await App.SQLiteDB.SaveUsuarioAsync(usuario);
                await DisplayAlert("Éxito", "Usuario actualizado correctamente", "OK");

                LimpiarCampos();
                await CargarUsuariosAsync();

                btnVolver.IsVisible = false;
            }
        }

        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            var usuario = await App.SQLiteDB.GetUsuarioByIdAsync(Convert.ToInt32(txtUsuarioId.Text));
            if (usuario != null)
            {
                await App.SQLiteDB.DeleteUsuarioAsync(usuario);
                await DisplayAlert("Usuario", "Se eliminó de manera exitosa", "OK");
                LimpiarCampos();

                txtUsuarioId.IsVisible = false;
                btnActualizar.IsVisible = false;
                btnEliminar.IsVisible = false;
                btnRegistrar.IsVisible = true;
                btnVolver.IsVisible = false;

                await CargarUsuariosAsync();
            }
        }




        // ✅ Volver atrás
        private void btnVolver_Clicked(object sender, EventArgs e)
        {
            LimpiarCampos();
            btnVolver.IsVisible = false; 

        }
    }
}
