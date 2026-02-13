using EtteremNyilvantartoRendszer.Model;
using LiveChartsCore.Kernel;

namespace EtteremNyilvantartoRendszer.Repo
{
    public class RestaurantRepo
    {
        private List<Restaurant> _items = new()
        {
            new Restaurant(1, "Tisza Bistro",          "Kiss Gábor",   18000),
            new Restaurant(2, "Paprika Csárda",        "Nagy Anna",   42000),
            new Restaurant(3, "Rózsa Kert",            "Szabó László",24000),
            new Restaurant(4, "Fekete Macska Café",    "Tóth Eszter", 31000),
            new Restaurant(5, "Halászlé Műhely",       "Varga Péter", 15000),

            // Ugyanazon tulajdonos – több étterem
            new Restaurant(6, "Kék Duna Café",         "Nagy Anna",   26000),
            new Restaurant(7, "Arany Kanál Bistro",    "Kiss Gábor",  22000),

            // Szélsőértékek
            new Restaurant(8, "Express Falatozó",      "Horváth Béla", 9000),
            new Restaurant(9, "Panoráma Étterem",      "Szabó László",55000),

            // Pontosan azonos bevétel
            new Restaurant(10,"Retro Csárda",          "Varga Péter",24000)
        };

        public IReadOnlyList<Restaurant> GetAll()
        {
            return _items;
        }

        public int Count()
        {
            return _items.Count;
        }

        public int GetTotalIncome()
        {
            return _items.Sum(r => r.Income);
        }
        public double GetAverageIncome()
        {
            return _items.Average(r => r.Income);
        }
        public int GetMaxIncome()
        {
            return _items.Max(r => r.Income);
        }
        public int GetMinIncome()
        {
            return _items.Min(r => r.Income);
        }
        public double GetAboveAverage()
        {
            
            return _items.Count(r => r.Income > 
            _items.Average(r2 => r2.Income));
        }
        public int GetMinMaxRange()
        {
            return _items.Max(r => r.Income - _items.Min(r2 => r2.Income));
        }
        public string GetMaxetterem()
        {
            return _items.OrderByDescending(r => r.Income).First().Name;
        }
        public string GetMinetterem()
        {
            return _items.OrderByDescending(r => r.Income).Last().Name;
        }
        public string GetMax3()
        {
            return _items.OrderByDescending(r => r.Income)..Name;
        }
    }
}
