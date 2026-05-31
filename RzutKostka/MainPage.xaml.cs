using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace RzutKostka
{
    public partial class MainPage : ContentPage
    {
        private Random random = new Random();
        public Dice Dice { get; set; }

        private double _diceAmmount = 1;
        public double DiceAmmount
        {
            get => _diceAmmount;
            set
            {
                _diceAmmount = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Dice> DiceList { get; set; }
        public string[] colorArray { get; set; }

        public MainPage()
        {
            DiceList = new ObservableCollection<Dice>();
            Dice = new Dice()
            {
                Type = "Cyfry"
            };

            colorArray = new string[]
            {
                "Red",
                "Blue",
                "Green",
                "Yellow",
                "Orange",
                "Purple",
            };

            InitializeComponent();
            BindingContext = this;
        }

        private void btnRollDice_Clicked(object sender, EventArgs e)
        {
            DiceList.Clear();

            for (int i = 0; i < DiceAmmount; i++)
            {
                Dice newDice = new Dice();
                newDice.Index = i + 1;
                newDice.Type = Dice.Type;
                if (Dice.Type == "Cyfry")
                {
                    newDice.Value = random.Next(1, 7);
                }
                else
                {
                    int drawnNumber = random.Next(0, colorArray.Length);
                    newDice.Color = colorArray[drawnNumber];
                }

                DiceList.Add(newDice);
            }
        }

        private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == false)
            {
                return;
            }

            RadioButton radioBtn = sender as RadioButton;

            if (radioBtn == null)
            {
                return;
            }

            Dice.Type = radioBtn.Content.ToString();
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
                OnPropertyChanged(nameof(DisplayValue));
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

        private string _type;
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayValue));
            }
        }

        private string _color;
        public string Color
        {
            get => _color;
            set
            {
                _color = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayValue));
            }
        }

        public string DisplayValue
        {
            get
            {
                if (Type == "Cyfry")
                {
                    return Value.ToString();
                }

                return Color;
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