//Práctica POO - Garaje de vehículos

using System;

//Clase motor:
class Motor
{
    // Atributos privados [3, 4]
    private int litros_de_aceite;
    private int potencia;

    // Constructor con parámetro para potencia [5, 6]
    public Motor(int potencia)
    {
        this.potencia = potencia;
        this.litros_de_aceite = 0; // Por defecto 0
    }

    // Getters y Setters utilizando propiedades de C# [7]
    public int LitrosDeAceite
    {
        get { return litros_de_aceite; }
        set { litros_de_aceite = value; }
    }

    public int Potencia
    {
        get { return potencia; }
        set { potencia = value; }
    }
}

//Clase coche::
class Coche
{
    private Motor motor;
    private string marca;
    private string modelo;
    private double precio_acumulado_averias;

    // Constructor que inicializa marca y modelo [5, 6]
    public Coche(string marca, string modelo)
    {
        this.marca = marca;
        this.modelo = modelo;
        this.precio_acumulado_averias = 0;
        // Se asume la creación de un motor por defecto o se podría pasar por parámetro
        this.motor = new Motor(100); 
    }

    // Getters [7]
    public Motor GetMotor() { return motor; }
    public string Marca { get { return marca; } }
    public string Modelo { get { return modelo; } }
    public double PrecioAcumuladoAverias { get { return precio_acumulado_averias; } }

    // Método para incrementar el importe de averías [9]
    public void AcumularAveria(double importe)
    {
        this.precio_acumulado_averias += importe;
    }
}

//Clase garaje:
class Garaje
{
    private Coche cocheAtendido;
    private string averiaAsociada;
    private int numCochesAtendidos;

    public Garaje()
    {
        this.cocheAtendido = null;
        this.averiaAsociada = "";
        this.numCochesAtendidos = 0;
    }

    // Método para aceptar un coche [10]
    public bool AceptarCoche(Coche coche, string averia)
    {
        if (this.cocheAtendido != null)
        {
            return false; // Ya hay un coche en el garaje
        }

        this.cocheAtendido = coche;
        this.averiaAsociada = averia;
        this.numCochesAtendidos++;
        return true;
    }

    // Método para devolver el coche y liberar el garaje
    public void DevolverCoche()
    {
        this.cocheAtendido = null;
        this.averiaAsociada = "";
    }

    public string AveriaAsociada { get { return averiaAsociada; } }
}

//Clase PrácticaPOO:
class PracticaPOO
{
    static void Main(string[] args)
    {
        // Crear garaje y coches [5, 12]
        Garaje miGaraje = new Garaje();
        Coche coche1 = new Coche("Toyota", "Corolla");
        Coche coche2 = new Coche("Honda", "Civic");

        Random rnd = new Random();

        // Lógica de atención (mínimo 2 veces por coche) [10]
        for (int i = 0; i < 2; i++)
        {
            // Atender Coche 1
            if (miGaraje.AceptarCoche(coche1, i == 0 ? "aceite" : "frenos"))
            {
                double importe = rnd.NextDouble() * 100; // Importe aleatorio
                coche1.AcumularAveria(importe);
                
                if (miGaraje.AveriaAsociada == "aceite")
                {
                    coche1.GetMotor().LitrosDeAceite += 10;
                }
                miGaraje.DevolverCoche();
            }

            // Atender Coche 2
            if (miGaraje.AceptarCoche(coche2, i == 1 ? "aceite" : "motor"))
            {
                double importe = rnd.NextDouble() * 100;
                coche2.AcumularAveria(importe);

                if (miGaraje.AveriaAsociada == "aceite")
                {
                    coche2.GetMotor().LitrosDeAceite += 10;
                }
                miGaraje.DevolverCoche();
            }
        }

        // Mostrar información final [13, 14]
        Console.WriteLine("--- Información Final de los Coches ---");
        MostrarInfo(coche1);
        MostrarInfo(coche2);
        
        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }

    static void MostrarInfo(Coche c)
    {
        Console.WriteLine($"Marca: {c.Marca}, Modelo: {c.Modelo}");
        Console.WriteLine($"Precio Averías: {c.PrecioAcumuladoAverias:F2}");
        Console.WriteLine($"Litros de Aceite: {c.GetMotor().LitrosDeAceite}");
        Console.WriteLine($"Potencia Motor: {c.GetMotor().Potencia}\n");
    }
} 