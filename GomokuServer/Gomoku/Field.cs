using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gomoku
{
    public enum Value {None, Opp, Own}
    public class Field : INotifyPropertyChanged
    {
        public int X { get; set; }
        public int Y { get; set; }

        private Value _value;
        public Value Value
        {
            get => _value;
            set
            {
                _value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            }
        }

        public Field(int x, int y)
        {
            X = x;
            Y = y;
            Value = Value.None;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
