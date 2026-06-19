using System;

enum TipoMembresia
{
    Basica,
    Premium,
    VIP
}

class Socio
{
    public int ID;
    public string Nombre;
    public TipoMembresia Membresia;
    public int DiasRestantes;
}

class Program
{
    static void Main(string[] args)
    {
        Socio socio = new Socio();

        socio.ID = 1;
        socio.Nombre = "Joas";
        socio.Membresia = TipoMembresia.Premium;
        socio.DiasRestantes = 5;

        Console.WriteLine("=== CONTROL DE ACCESO DEL GIMNASIO ===");
        Console.WriteLine("ID: " + socio.ID);
        Console.WriteLine("Nombre: " + socio.Nombre);
        Console.WriteLine("Membresía: " + socio.Membresia);
        Console.WriteLine("Días restantes: " + socio.DiasRestantes);

        if (socio.DiasRestantes == 0)
        {
            Console.WriteLine("Acceso bloqueado. Membresía vencida.");
        }
        else
        {
            Console.WriteLine("Acceso permitido.");

            switch (socio.Membresia)
            {
                case TipoMembresia.Basica:
                    Console.WriteLine("Acceso al área de pesas.");
                    break;

                case TipoMembresia.Premium:
                    Console.WriteLine("Acceso al área de pesas y piscina.");
                    break;

                case TipoMembresia.VIP:
                    Console.WriteLine("Acceso a todas las áreas y salas de masaje.");
                    break;
            }

            socio.DiasRestantes--;

            Console.WriteLine("Se descontó un día.");
            Console.WriteLine("Días restantes: " + socio.DiasRestantes);
        }

        Console.ReadKey();
    }
}