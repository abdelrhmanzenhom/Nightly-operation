using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace bankNightlyOperations.Models
{
    internal class StepItem : INotifyPropertyChanged
    {
        public string Name { get; set; }

        private Brush _color = Brushes.LightGray;
        public Brush Color
        {
            get => _color;
            set { _color = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string p = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }

   
}
