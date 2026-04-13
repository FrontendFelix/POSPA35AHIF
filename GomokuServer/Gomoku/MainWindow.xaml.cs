using System.Collections.ObjectModel;
using System.Diagnostics.Eventing.Reader;
using System.Net;
using System.Net.Sockets;
using System.Text;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        public static Transfer client;
        bool ichbindran = false;

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            client = new Transfer(new TcpClient("localhost", 12345), this);
            client.Start();
            client.Send(new MSG { type = MSG.Type.Bereit });


        }

        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            return;
        }

        public void ReceiveMessage(MSG m, Transfer t)
        {
            
            if(m.type == MSG.Type.Won)
            {
                gamefield.phase = gamefield.GamePhase.Won;
                Dispatcher.Invoke(() => { MessageBox.Show("Du hast gewonnen"); });
            }
            if(m.type == MSG.Type.DuBistStart)
            {
                Dispatcher.Invoke(() => { infolbl.Content = "Du bist dran, wähle ein Feld"; });
                gamefield.phase = gamefield.GamePhase.ichbindran;

            }
            if(m.type == MSG.Type.PICK)
            {
                var fi = gamefield.fields.Where(f => f.X == m.x && f.Y == m.y);
                fi.First().Value = Value.Opp;
                if (checkwinner(m.x, m.y) || checkwinnergrade(m.x, m.y))
                {
                    Dispatcher.Invoke(() => { MessageBox.Show("Du hast verloren"); });
                    client.Send(new MSG { type = MSG.Type.Won });
                   
                }
                else {
                    gamefield.phase = gamefield.GamePhase.ichbindran;
                    Dispatcher.Invoke(() => { infolbl.Content = "Du bist dran, wähle ein Feld"; });
                }

                
                   
            }
        }
        public bool checkwinnergrade(int x, int y)
        {
            List<Field> list = gamefield.fields.ToList();
            int startindex = list.FindIndex(f => f.X == x && f.Y == y);
            int counterrechts = 0;
            int counterlink = 0;
            int counterunten = 0;
            int counteroben = 0;
            for(int i = 0; i < 5; i++)
            {
                if (startindex + i < gamefield.fields.Count && gamefield.fields[startindex + i].Value == Value.Opp && gamefield.fields[startindex + i].X == x)
                {
                    counterrechts++;
                }
                if (startindex - i >= 0 && gamefield.fields[startindex - i].Value == Value.Opp && gamefield.fields[startindex - i].X == x)
                {
                    counterlink++;
                }
                if (startindex + i * 16 < gamefield.fields.Count && gamefield.fields[startindex + i * 16].Value == Value.Opp && gamefield.fields[startindex + i * 16].Y == y)
                {
                    counteroben++;
                }
                if (startindex - i * 16 >= 0 && gamefield.fields[startindex - i * 16].Value == Value.Opp && gamefield.fields[startindex - i * 16].Y == y)
                {
                    counterunten++;
                }



            }
            if (counterrechts + counterlink - 1 >= 5 || counterunten  + counteroben - 1 >= 5)
            {
                return true;
            }
            return false;
        }
        public bool checkwinner(int x, int y)
        {
            List<Field> list =  gamefield.fields.ToList();
            int startindex = list.FindIndex(f => f.X == x && f.Y == y);
            int startfeldlinks = startindex - 17 * Math.Min(x, y);
            int startfeldrechts = startindex - 15 * Math.Min(x, 15 - y);
            int counterlinks = 0;
            int counterrechts = 0;
                    
            for (int i = startfeldlinks; i < 16 * 16; i += 17)
            {
                if (gamefield.fields[i].Value == Value.Opp) {
                    counterlinks++;
                    if (counterlinks == 5)
                    {
                        return true;
                    }
                }
                else
                {
                    counterlinks = 0;
                }
                

            }
            for(int i = startfeldrechts; i < 16 * 16; i += 15)
            {
                if (gamefield.fields[i].Value == Value.Opp)
                {
                    counterrechts++;
                    if (counterrechts == 5)
                    {
                        return true;
                    }
                }
                else
                {
                    counterrechts = 0;
                }
            }
            return false;
        }

        public void TransferDisconnected(Transfer t)
        {
            return;
        }
    }
}