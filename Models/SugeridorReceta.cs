namespace TPRecetify.Models;

public class SugeridorReceta
{
    public string Nombre { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string TipoComida { get; set; }
    public int Presupuesto { get; set; }
    public int CantidadPersonas { get; set; }

    public SugeridorReceta(string nombre, DateTime fechaNacimiento, string tipoComida, int presupuesto, int cantidadPersonas)
    {
        Nombre = nombre;
        FechaNacimiento = fechaNacimiento;
        TipoComida = tipoComida;
        Presupuesto = presupuesto;
        CantidadPersonas = cantidadPersonas;
    }

    public int CalcularEdad()
    {
        int edad = DateTime.Today.Year - FechaNacimiento.Year;
        if (DateTime.Today.Month < FechaNacimiento.Month)
        {
            edad -= 1;
        }
        else if (DateTime.Today.Month == FechaNacimiento.Month && DateTime.Today.Day < FechaNacimiento.Day)
        {
            edad -= 1;
        }
        return edad;
    }

    public string DeterminarPlato()
    {
        if (TipoComida == "Caliente")
        {
            if (Presupuesto < 3000)
                return "Fideos con manteca";
            else if (Presupuesto >= 3000 && Presupuesto <= 7000)
                return "Arroz con verduras salteadas";
            else
                return "Pollo al horno con guarnición";
        }
        else 
        {
            if (Presupuesto < 3000)
                return "Ensalada simple";
            else if (Presupuesto >= 3000 && Presupuesto <= 7000)
                return "Ensalada completa con proteína";
            else
                return "Tabla de fiambres y quesos";
        }
    }

    public int CalcularTiempo()
    {
        int tiempo;
        if (TipoComida == "Caliente")
        {
            if (CantidadPersonas >= 1 && CantidadPersonas <= 3)
            {
                tiempo = 20;
            }

            else if (CantidadPersonas >= 4 && CantidadPersonas <= 7)
            {
                tiempo = 40;
            }
            else 
            {
                tiempo = 80;
            }

        }
        else 
        {
            if (CantidadPersonas >= 1 && CantidadPersonas <= 3)
            {
                tiempo = 10;
            }
            else if (CantidadPersonas >= 4 && CantidadPersonas <= 7)
            {
                tiempo = 20;
            }
            else
            {
                tiempo = 40;
            }
        }
            return tiempo;
    }

    public string DeterminarDificultad()
    {
        string dificultad;
        if (CantidadPersonas >= 8)
        {
            dificultad = "Avanzado";
        }
        if (Presupuesto < 3000)
        {
            if (CantidadPersonas >= 1 && CantidadPersonas <= 3)
            {
                dificultad = "Principiante";
            }
            else
            {
                dificultad = "Intermedio";
            }
        }
        else if (Presupuesto >= 3000 && Presupuesto <= 7000)
        {
            dificultad = "Intermedio";
        }

        else
        {
            dificultad = "Intermedio";
        }
        return dificultad;
    }

    public string GenerarSaludo()
    {
        CalcularEdad();
        DeterminarPlato();
        CalcularTiempo();
        DeterminarDificultad();
        string saludo;
        if (DateTime.Today.Hour < 12)
        {
            saludo = "Buenos días " + Nombre + ", con " + CalcularEdad() + " años, te sugerimos preparar: " + DeterminarPlato() + ". Solo te tomará: " + CalcularTiempo() + " minutos. Su dificultad: " + DeterminarDificultad() + ".";
        }
        else if (DateTime.Today.Hour >= 12 && DateTime.Today.Hour < 18)
        {
            saludo = "Buenas tardes " + Nombre + ", con " + CalcularEdad() + " años, te sugerimos preparar: " + DeterminarPlato() + ". Solo te tomará: " + CalcularTiempo() + " minutos. Su dificultad: " + DeterminarDificultad() + ".";
        }
        else
        {
            saludo = "Buenas noches " + Nombre + ", con " + CalcularEdad() + " años, te sugerimos preparar: " + DeterminarPlato() + ". Solo te tomará: " + CalcularTiempo() + " minutos. Su dificultad: " + DeterminarDificultad() + ".";
        }
        return saludo;
    }


}
