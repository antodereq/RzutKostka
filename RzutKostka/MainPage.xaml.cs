using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace RzutKostka
{
    public partial class MainPage : ContentPage
    {
        public Dice Dice { get; set; }
        private int _diceAmmount = 0;
        public int DiceAmmount
        {
            get => _diceAmmount;
            set
            {
                _diceAmmount = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Dice> DiceList { get; set; }

        public MainPage()
        {
            DiceList = new ObservableCollection<Dice>();
            Dice = new Dice();
            InitializeComponent();
            BindingContext = this; 
        }

        private void btnRollDice_Clicked(object sender, EventArgs e)
        {
            for(int i = 0; i <DiceAmmount; i++)
            {
                Dice dice = new Dice();
                Random randomNumber = new Random();
                int drawnNumber = randomNumber.Next(1, 6);
                dice.Value = drawnNumber;
                dice.Index = i + 1;
                DiceList.Add(dice);
            }
        }
    }
    
    public class Dice : MainViewClass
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
        private int _index;
        public int Index
        {
            get => _index;
            set
            {
                _index = value;
                OnPropertyChanged();
            }
        }
        
    }
    public class MainViewClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
