namespace Taller_Semana3;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnIrResultado(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtCorreo.Text) ||
            string.IsNullOrWhiteSpace(txtSalario.Text))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios", "OK");
            return;
        }

        if (!double.TryParse(txtSalario.Text, out double salario))
        {
            await DisplayAlert("Error", "El salario debe ser numérico", "OK");
            return;
        }

        await Navigation.PushAsync(new ResultadoPage(
            txtNombre.Text,
            txtApellido.Text,
            txtCorreo.Text,
            salario
        ));
    }
}