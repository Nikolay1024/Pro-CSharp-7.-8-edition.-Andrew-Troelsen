using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfNotifications.Models
{
    public class Inventory : INotifyPropertyChanged
    {
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Color { get; set; }
        public string PetName { get; set; }
        public bool IsChanged { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class InventoryManual // : INotifyPropertyChanged
    {
        int carId;
        string make;
        string color;
        string petName;
        bool isChanged;

        public int CarId
        {
            get => carId;
            set
            {
                if (carId == value)
                    return;
                carId = value;
                OnPropertyChanged();
            }
        }
        public string Make
        {
            get => make;
            set
            {
                if (make == value)
                    return;
                make = value;
                OnPropertyChanged();
            }
        }
        public string Color
        {
            get => color;
            set
            {
                if (color == value)
                    return;
                color = value;
                OnPropertyChanged();
            }
        }
        public string PetName
        {
            get => petName;
            set
            {
                if (petName == value)
                    return;
                petName = value;
                OnPropertyChanged();
            }
        }
        public bool IsChanged
        {
            get => isChanged;
            set
            {
                if (isChanged == value)
                    return;
                isChanged = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        // Атрибут [CallerMemberName] параметра позволяет получить имя члена вызывающего метод OnPropertyChanged().
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (propertyName != nameof(IsChanged))
                IsChanged = true;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
