using CommunityToolkit.Mvvm.ComponentModel;
using EtteremNyilvantartoRendszer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EtteremNyilvantartoRendszer.ViewModel
{
    public partial class ControlPanelViewModel : ObservableObject
    {
        private readonly RestaurantRepo _repo = new RestaurantRepo();

        [ObservableProperty]
        private int _numberofRestaurants;

        [ObservableProperty]
        private int _totalIncome;

        [ObservableProperty]
        private double _averageIncome;

        [ObservableProperty]
        private int _maximumIncome;

        [ObservableProperty]
        private int _minimumIncome;

        [ObservableProperty]
        private double _aboveavereage;

        [ObservableProperty]
        private int _minmaxrange;

        [ObservableProperty]
        private string _maxetterem;

        [ObservableProperty]
        private string _minetterem;

        [ObservableProperty]
        private string _top3max;
        public ControlPanelViewModel()
        {
            NumberofRestaurants = _repo.Count();
            TotalIncome = _repo.GetTotalIncome();
            AverageIncome = _repo.GetAverageIncome();
            MaximumIncome = _repo.GetMaxIncome();
            MinimumIncome = _repo.GetMinIncome();
            Aboveavereage = _repo.GetAboveAverage();
            Minmaxrange = _repo.GetMinMaxRange();
            Maxetterem = _repo.GetMaxetterem();
            Minetterem = _repo.GetMinetterem();
            Top3max = _repo.GetMax3();
        }       
    }
}
