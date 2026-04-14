using DataModel;
using LinqToDB;
using System.Net.Sockets;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Cryptography.Xml;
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


namespace Server
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        public OsterhasenDb db { get; set; } =
    new OsterhasenDb(
        new DataOptions<OsterhasenDb>(
            new DataOptions()
                .UseConnectionString(ProviderName.SQLiteMS, "Data Source=OsterDb.db")));
        TcpListener server = new TcpListener(System.Net.IPAddress.Any, 12345);
        List<Transfer> clients = new List<Transfer>();

        public MainWindow()
        {
            InitializeComponent();
            SeedTestData();

            server.Start();

            ThreadPool.QueueUserWorkItem(o =>
            {
                while (true)
                {
                    try
                    {
                        TcpClient client = server.AcceptTcpClient();
                        Transfer t = new Transfer(client, this);
                        lock (clients) { clients.Add(t); }
                        t.Start();
                    }
                    catch { }
                }
            });
        }

        private void SeedTestData()
        {
            db.People.Delete();

            db.Insert(new Person { Name = "Anna", Longitude = 16.214200, Lattitude = 47.842100 });
            db.Insert(new Person { Name = "Max", Longitude = 16.230000, Lattitude = 47.810000 });
            db.Insert(new Person { Name = "Lisa", Longitude = 16.250000, Lattitude = 47.820000 });
            db.Insert(new Person { Name = "Tom", Longitude = 16.220000, Lattitude = 47.800000 });
            db.Insert(new Person { Name = "Paul", Longitude = 16.241500, Lattitude = 47.833200 });
            db.Insert(new Person { Name = "Sarah", Longitude = 16.267800, Lattitude = 47.798900 });
            db.Insert(new Person { Name = "Leon", Longitude = 16.255400, Lattitude = 47.840100 });
            db.Insert(new Person { Name = "Emma", Longitude = 16.218900, Lattitude = 47.804700 });
            db.Insert(new Person { Name = "Mia", Longitude = 16.226500, Lattitude = 47.838000 });
            db.Insert(new Person { Name = "Noah", Longitude = 16.274200, Lattitude = 47.812600 });
            db.Insert(new Person { Name = "Sophie", Longitude = 16.236800, Lattitude = 47.795500 });
            db.Insert(new Person { Name = "David", Longitude = 16.244700, Lattitude = 47.827900 });
            db.Insert(new Person { Name = "Julia", Longitude = 16.260300, Lattitude = 47.806200 });
            db.Insert(new Person { Name = "Ben", Longitude = 16.212800, Lattitude = 47.818400 });
            db.Insert(new Person { Name = "Clara", Longitude = 16.271500, Lattitude = 47.842000 });
            db.Insert(new Person { Name = "Felix", Longitude = 16.233900, Lattitude = 47.823100 });
        }

        public void ReceiveMessage(MSG msg, Transfer t)
{
    if (msg.Type == Type.Request)
    {
        if (msg.Action == "CreatePerson" && msg.Person != null)
        {
            db.Insert(new Person
            {
                Name = msg.Person.Name,
                Longitude = msg.Person.Longitude,
                Lattitude = msg.Person.Latitude
            });
        }

        if (msg.Action == "GetPersons")
        {
            var personenAusDb = db.People.ToList();

            List<PersonData> liste = personenAusDb
                .Select(p => new PersonData
                {
                    Id = p.Id ?? 0,
                    Name = p.Name,
                    Longitude = p.Longitude ?? 0,
                    Latitude = p.Lattitude ?? 0
                })
                .ToList();

            MSG antwort = new MSG();
            antwort.Type = Type.Answer;
            antwort.Persons = liste;

            t.Send(antwort);
        }
    }
}
        public void TransferDisconnected(Transfer t) { }
        public void AddDebugInfo(Transfer t, string text, bool incoming) { }
    }
}