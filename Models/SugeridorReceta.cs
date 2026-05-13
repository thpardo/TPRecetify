namespace TPRecetify.Models;

public class SugeridorReceta
{
    public string Nombre { get; set; }
    public DateTime Nacimiento { get; set; }
    public string tipocomida{ get; set; }
    public int presupuesto { get; set; }
    public int cantidad { get; set; }

    public SugeridorReceta()
    {

    }

    public int CalcularEdad ()
    {
        int edad;
        edad = DateTime.Today.Year - Nacimiento.Year;
        if (DateTime.Today.Month < Nacimiento.Month)
        {
            edad = edad - 1;
        }
        else if (DateTime.Today.Month == Nacimiento.Month && DateTime.Today.Day < Nacimiento.Day)           
            {
                edad = edad - 1;
            }
        return edad;
    }
    public string DeterminarPlato (string tipocomida, int presupuesto)
    {
        string PlatoSugerido;
        if (tipocomida == "Caliente" && presupuesto < 3000 )
        {
            
        }
    }
}
