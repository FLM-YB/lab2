namespace _2laaaabaaa.patterns
{
    public interface IRoad { string Name { get; } }
    public class Road : IRoad
    {
        public string Name { get; }
        public Road(string name) { Name = name; }
    }

    public interface ITransport { string Drive(IRoad road); }

    public class Car : ITransport
    {
        public string Drive(IRoad road) => $"Машина плавно едет по {road.Name}.";
    }

    public class Donkey
    {
        public string Eat() => "Осел жует траву и упирается.";
    }

    public class SaddleAdapter : ITransport
    {
        private readonly Donkey _donkey;
        public SaddleAdapter(Donkey donkey) => _donkey = donkey;

        public string Drive(IRoad road)
        {
            return $"[Седло] Владелец седла говорит: '{_donkey.Eat()}'.\n" +
                   $"После чего осел нехотя идет по {road.Name}.";
        }
    }
}