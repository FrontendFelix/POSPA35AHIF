using System.Collections.ObjectModel;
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

namespace GomokuServer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        List<Transfer> clientList = new List<Transfer>();
        TcpListener server = new TcpListener(System.Net.IPAddress.Any, 12345);
        int activeplayer = 0;
        int ready = 0;
        
        public MainWindow()
        {
            InitializeComponent();
           
            server.Start();


            ThreadPool.QueueUserWorkItem(o =>
            {
                while (true)
                {
                    TcpClient client = null;

                    try
                    {
                        client = server.AcceptTcpClient();
                        Transfer t = new Transfer(client, this);
                        clientList.Add(t);
                        //    Dispatcher.Invoke(() => { protocolBox.Items.Add(((IPEndPoint)client.Client.RemoteEndPoint).Address + " connected"); });
                        t.Start();

                       
                    }

                    catch (Exception ex)
                    {

                    }
                }
            });
        }

        public void AddDebugInfo(Transfer t, string m, bool sent)
        {
            return;
        }

        public void ReceiveMessage(MSG m, Transfer t)
        {
            if (m.type == MSG.Type.Bereit)
            {
                ready++;
                if (ready == 2)
                {
                    activeplayer = new Random().Next(0, 2);
                    clientList[activeplayer].Send(new MSG { type = MSG.Type.DuBistStart});
                    
                }
            }
            if (m.type == MSG.Type.PICK)
            {
               
                clientList[activeplayer == 0 ? 1 : 0].Send(m);
                activeplayer = activeplayer == 0 ? 1 : 0;

            }
        }

       
        public void TransferDisconnected(Transfer t)
        {
            ready--;
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            server.Stop();
        }
    }
}