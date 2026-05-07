namespace Taller_Semana3;

public partial class ResultadoPage : ContentPage
{
    string nombre, apellido, correo;
    double salario;

    public ResultadoPage(string n, string a, string c, double s)
    {
        InitializeComponent();

        nombre = n;
        apellido = a;
        correo = c;
        salario = s;

        double iess = salario * 0.0945;

        lblNombre.Text = "Nombre: " + nombre;
        lblApellido.Text = "Apellido: " + apellido;
        lblCorreo.Text = "Correo: " + correo;
        lblSalario.Text = "Salario: $" + salario;
        lblIESS.Text = "Aporte IESS: $" + iess.ToString("F2");
    }

    private async void OnExportarClicked(object sender, EventArgs e)
    {
        string ruta = Path.Combine(FileSystem.AppDataDirectory, "resultado.txt");

        string contenido =
            $"Nombre: {nombre}\n" +
            $"Apellido: {apellido}\n" +
            $"Correo: {correo}\n" +
            $"Salario: {salario}\n" +
            $"IESS: {salario * 0.0945}";

        File.WriteAllText(ruta, contenido);

        await DisplayAlert("OK", "Archivo guardado correctamente", "OK");
    }
}