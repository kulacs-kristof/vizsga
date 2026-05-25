using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flights_GUI
{
    public partial class MainViewModel : ObservableObject
    {
        private FlightsContext context = new FlightsContext();

        [ObservableProperty]
        ObservableCollection<Airline>? airlines;

        [ObservableProperty]
        ObservableCollection<Flight>? flights;

        [ObservableProperty]
        string searchText = "";

        [ObservableProperty]
        Airline selectedAirline;

        public MainViewModel()
        {
            context.Airlines.Load();
            context.Flights.Load();
            Airlines = context.Airlines.Local.ToObservableCollection();
            Airlines.Insert(0, new Airline() { Id = 0, Name = "" });
            SelectedAirline = Airlines[0];
            Flights = context.Flights.Local.ToObservableCollection();
        }

        [RelayCommand]
        private void SearchBtn_Clicked()
        {
            Flights = new ObservableCollection<Flight>(context.Flights.Where(x => x.Destination.ToLower().Contains(SearchText.ToLower()) && x.Airline!.Name.Contains(SelectedAirline.Name)).ToList());
        }

    }
}
