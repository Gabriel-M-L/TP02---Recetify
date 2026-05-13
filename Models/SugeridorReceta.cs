namespace TP2_Martinez_Loufer.Models;

public class SugeridorReceta
{
    public string nombre { get; set; }
    public DateTime fechaNacimiento { get; set;}
    public string tipoComida { get; set;}
    public int presupuesto { get; set;}
    public int cantPersonas { get; set;}

    public SugeridorReceta(){

    }
    public SugeridorReceta(string nombre, DateTime fechaNacimiento, string tipoComida, int presupuesto, int cantPersonas){
        this.nombre = nombre;
        this.fechaNacimiento = fechaNacimiento;
        this.tipoComida = tipoComida;
        this.presupuesto = presupuesto;
        this.cantPersonas = cantPersonas;
    }

    public int calcularEdad(){
        int edad = DateTime.Today.Year - fechaNacimiento.Year;
        if(fechaNacimiento.Month > DateTime.Today.Month){
            edad -= 1;
        }
        else if(fechaNacimiento.Month == DateTime.Today.Month && fechaNacimiento.Day > DateTime.Today.Day){
            edad -=1;
        }
        return edad;
    }

    public string determinarPlato(){
        string plato;
        if (tipoComida == "caliente")
        {
           if(presupuesto < 3000)
           {
            plato = "Fideos con manteca";
           }
           else if(presupuesto < 7000)
           {
            plato = "Arroz con verduras salteadas";
           }
           else
           {
            plato = "Pollo al horno con guarnición";
           }
        }
        else
        {
            if(presupuesto < 3000)
           {
            plato = "Ensalada simple";
           }
           else if(presupuesto < 7000)
           {
            plato = "Ensalada completa con proteína";
           }
           else
           {
            plato = "Tabla de fiambres y quesos";
           }
        }
        return plato;
    }
    public int determinarTiempo(){
        int tiempo;
        if (tipoComida == "caliente")
        {
           if(cantPersonas <= 3)
           {
            tiempo = 20;
           }
           else if(cantPersonas <= 7)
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
           if(cantPersonas <= 3)
           {
            tiempo = 10;
           }
           else if(cantPersonas <= 7)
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
    public string determinarDificultad(){
        string dificultad;
        if (presupuesto < 3000)
        {
           if(cantPersonas <= 3)
           {
            dificultad = "Principiante";
           }
           else
           {
            dificultad = "Intermedio";
           }
        }
        else if(presupuesto < 7000)
        {
           dificultad = "Intermedio";
        }
        else
        {
            if(cantPersonas <= 7){
                dificultad = "Intermedio";
            }
            else
            {
                dificultad = "Avanzado";
            }
        }
        return dificultad;
    }
    public string generarTip()
    {
        if(calcularEdad() < 18){
            return "Cuidado con las quemaduras!";
        }
        else if(calcularEdad() < 60){
            return "Buena suerte en la cocina";
        }
        else{
            return "no se que poner :(";
        }
    }
}