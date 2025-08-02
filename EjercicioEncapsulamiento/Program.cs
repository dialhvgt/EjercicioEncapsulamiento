using System;

public class Empleado
{
    private string nombre;
    private decimal salario;

    public string Nombre
    {
        get { return nombre; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                nombre = value;
            }
        }
    }

    public decimal Salario
    {
        get { return salario; }
        set
        {
            if (salario < value)
            {
                Console.WriteLine("No puede ser negativo su salario");
            }
        }
    }
}