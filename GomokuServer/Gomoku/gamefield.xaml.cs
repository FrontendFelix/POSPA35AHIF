using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Gomoku
{
    /// <summary>
    /// Interaktionslogik für gamefield.xaml
    /// </summary>
    public partial class gamefield : UserControl
    {
        //GETTER UND SETTER NICHT VERGESSEN!!!!!!!!!!!!
        public enum GamePhase
        {
            ichbindran,
            Playing,
            Ready,
            Waiting,
            Won,
            Lost
        }
        
        public GamePhase phase;
        public ObservableCollection<Field> fields { get; set; } = new ObservableCollection<Field>(); 
        public gamefield()
        {
            InitializeComponent();
            DataContext = this;
            for (int r = 0; r < 16; r++)
                for (int c = 0; c < 16; c++)
                    fields.Add(new Field(r, c));

        }

        private void ellip_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if(phase == GamePhase.ichbindran)
            {
                var f = (sender as FrameworkElement)?.DataContext as Field;
                if(f.Value == Value.None)
                {
                    f.Value = Value.Own;
                    MSG ms = new MSG();
                    ms.type = MSG.Type.PICK;
                    ms.y = f.Y;
                    ms.x = f.X;
                    phase = GamePhase.Waiting;
                    (Window.GetWindow(this) as MainWindow).infolbl.Content = "Warte auf Gegner...";
                    MainWindow.client.Send(ms);
                }
               
                
            }
            

        }
    }
}
