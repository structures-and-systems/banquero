
using Banquero.Systems;

class Program
{
    static void Main(string[] args)
    {
        SimpleWorld world = new SimpleWorld(10, 100);
        world.Start();
        world.End();
    }
}
