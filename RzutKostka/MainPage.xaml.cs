using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace RzutKostka
{
    public partial class MainPage : ContentPage
    {
        public Dice Dice { get; set; } 

        public MainPage()
        {
            Dice = new Dice();
            InitializeComponent();
            BindingContext = this; // wtedy Dice.Value w XAML będzie działać
        }

        private void btnRollDice_Clicked(object sender, EventArgs e)
        {
            Random randomNumber = new Random();
            int drawn = randomNumber.Next(1, 7);
            Dice.Value = drawn;
        }
    }
    public class Dice : INotifyPropertyChanged
    {
        private int _value;
        public int Value
        {
            get => _value;
            set
            {
                _value = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
