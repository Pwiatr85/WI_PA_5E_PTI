using System.Collections.ObjectModel;

namespace NotatkiMobilne
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<string> NotatkiLista { get; set; }

        public MainPage()
        {
            InitializeComponent();

            NotatkiLista = new ObservableCollection<string>
            {
                "Zakupy: chleb, mleko",
                "Wizyta u lekarza - godzina 15:00",
                "Przegląd samochodu"
            };


            NotatkiListView.ItemsSource = NotatkiLista;
        }

        private void OnDodajClicked(object sender, EventArgs e)
        {

            string nowaNotatka = WpiszNotatkeEntry.Text?.Trim();


            if (!string.IsNullOrEmpty(nowaNotatka))
            {

                NotatkiLista.Add(nowaNotatka);

                WpiszNotatkeEntry.Text = string.Empty;
            }
        }
    }
}