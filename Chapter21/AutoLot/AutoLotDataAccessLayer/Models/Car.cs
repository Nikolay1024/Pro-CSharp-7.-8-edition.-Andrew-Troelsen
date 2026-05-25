namespace AutoLotDataAccessLayer.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Color { get; set; }
        public string Name { get; set; }

        public Car() { }
        public Car(string make, string color, string name)
        {
            Make = make;
            Color = color;
            Name = name;
        }
        public override string ToString()
            => $"CarId={CarId}; Make={Make}; Color={Color}; Name={Name};";
    }
}
