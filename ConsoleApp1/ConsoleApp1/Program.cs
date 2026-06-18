using ConsoleApp1;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Personaje> personajes = new List<Personaje>();

        personajes.Add(new Guerrero("Arthas", 80));

        personajes.Add(new Mago("Merlin", 120));

        foreach (Personaje personaje in personajes)
        {
            Console.WriteLine(personaje.Atacar());
        }
    }
}