namespace CarLibrary
{
    // Представляет состояние двигателя.
    public enum EngineState
    { Alive, Dead }

    public class Car
    {
        public string Name { get; set; } = "";
        public int Speed { get; set; }
        public int MaxSpeed { get; set; }
        public EngineState EngineState { get; set; } = EngineState.Alive;

        public Car() { }
        public Car(string name, int max, int speed)
        {
            Name = name; MaxSpeed = max; Speed = speed;
        }
    }
}
