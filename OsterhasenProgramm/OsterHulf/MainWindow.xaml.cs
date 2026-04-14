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

namespace OsterHulf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        //Befehl für Scaffold: dotnet linq2db scaffold -p SQLite -c "Data Source=OsterDb.db"
        public static Transfer client;
        private List<PersonData> currentPersons = new List<PersonData>();
        private int[] currentCluster;
        private int currentHelperCount = 0;
        private Point?[] helperStarts;
        private bool startpunktModus = false;
        private int nextHelperToPlace = 0;
        public MainWindow()
        {
            InitializeComponent();
            client = new Transfer(new TcpClient("localhost", 12345), this);
            client.Start();
        }

        private void personenanzeigen_Click(object sender, RoutedEventArgs e)
        {
            MSG msg = new MSG();
            msg.Type = Type.Request;
            msg.Action = "GetPersons";

            client.Send(msg);
        }

        public void ReceiveMessage(MSG msg, Transfer t)
        {
            if (msg.Type == Type.Answer && msg.Persons != null)
            {
                Dispatcher.Invoke(() =>
                {
                    Map.Children.Clear();
                    currentPersons = msg.Persons.ToList();

                    foreach (var item in msg.Persons)
                    {
                        Rectangle el = new Rectangle();
                        el.Width = 20;
                        el.Height = 20;
                        el.Fill = Brushes.Red;


                        Canvas.SetLeft(el, Map.ActualWidth * (item.Longitude - 16.209652) / (16.281017 - 16.209652));
                        Canvas.SetBottom(el, Map.ActualHeight * (item.Latitude - 47.786898) / (47.846533 - 47.786898));

                        Map.Children.Add(el);
                    }
                });
            }
        }
        public void TransferDisconnected(Transfer t) { }
        public void AddDebugInfo(Transfer t, string text, bool incoming) { }

        // OHNE NEARESTNEIGBOUR NUR K MEANS
/*
private void helferanzeigen_Click(object sender, RoutedEventArgs e)
{
    if (currentPersons.Count == 0)
    {
        MessageBox.Show("Es wurden noch keine Personen geladen.");
        return;
    }

    if (!int.TryParse(helfertb.Text, out int helfer) || helfer <= 0)
    {
        MessageBox.Show("Bitte eine gültige Helferanzahl eingeben.");
        return;
    }

    if (helfer > currentPersons.Count)
    {
        MessageBox.Show("Es gibt mehr Helfer als Personen.");
        return;
    }

    int[] cluster = KMeans(currentPersons, helfer);

    Brush[] farben =
    {
Brushes.Red,
Brushes.Blue,
Brushes.Green,
Brushes.Orange,
Brushes.Purple,
Brushes.Brown,
Brushes.Cyan,
Brushes.Magenta,
Brushes.Yellow,
Brushes.Lime
};

    Map.Children.Clear();

    for (int i = 0; i < currentPersons.Count; i++)
    {
        var item = currentPersons[i];

        Rectangle el = new Rectangle();
        el.Width = 20;
        el.Height = 20;
        el.Fill = farben[cluster[i] % farben.Length];

        Canvas.SetLeft(el, Map.ActualWidth * (item.Longitude - 16.209652) / (16.281017 - 16.209652));
        Canvas.SetBottom(el, Map.ActualHeight * (item.Latitude - 47.786898) / (47.846533 - 47.786898));

        Map.Children.Add(el);
    }
}*/

private void Map_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
{
    if (!startpunktModus || helperStarts == null)
        return;

    if (nextHelperToPlace >= currentHelperCount)
        return;

    Point p = e.GetPosition(Map);
    helperStarts[nextHelperToPlace] = p;

    Ellipse marker = new Ellipse();
    marker.Width = 12;
    marker.Height = 12;
    marker.Fill = Brushes.Black;

    Canvas.SetLeft(marker, p.X - 6);
    Canvas.SetTop(marker, p.Y - 6);
    Map.Children.Add(marker);

    nextHelperToPlace++;

    if (nextHelperToPlace == currentHelperCount)
    {
        startpunktModus = false;
        MessageBox.Show("Alle Startpunkte gesetzt. Jetzt 'Route anzeigen' drücken.");
    }
}



private void helferanzeigen_Click(object sender, RoutedEventArgs e)
{
    if (currentPersons.Count == 0)
    {
        MessageBox.Show("Es wurden noch keine Personen geladen.");
        return;
    }

    if (!int.TryParse(helfertb.Text, out int helfer) || helfer <= 0)
    {
        MessageBox.Show("Bitte eine gültige Helferanzahl eingeben.");
        return;
    }

    if (helfer > currentPersons.Count)
    {
        MessageBox.Show("Es gibt mehr Helfer als Personen.");
        return;
    }

    currentHelperCount = helfer;
    currentCluster = KMeans(currentPersons, helfer);
    helperStarts = new Point?[helfer];

    Brush[] farben =
    {
Brushes.Red,
Brushes.Blue,
Brushes.Green,
Brushes.Orange,
Brushes.Purple,
Brushes.Brown,
Brushes.Cyan,
Brushes.Magenta,
Brushes.Yellow,
Brushes.Lime
};

    Map.Children.Clear();

    for (int i = 0; i < currentPersons.Count; i++)
    {
        var item = currentPersons[i];

        Rectangle el = new Rectangle();
        el.Width = 10;
        el.Height = 10;
        el.Fill = farben[currentCluster[i] % farben.Length];

        Canvas.SetLeft(el, Map.ActualWidth * (item.Longitude - 16.209652) / (16.281017 - 16.209652));
        Canvas.SetBottom(el, Map.ActualHeight * (item.Latitude - 47.786898) / (47.846533 - 47.786898));

        Map.Children.Add(el);
    }

    startpunktModus = true;
    nextHelperToPlace = 0;

    MessageBox.Show("Jetzt für jeden Helfer auf die Karte klicken, um den Startpunkt zu setzen.");
}


private int[] KMeans(List<PersonData> daten, int k, int maxIter = 100)
{
    Random rnd = new Random();

    double[][] punkte = daten
        .Select(p => new double[] { p.Longitude, p.Latitude })
        .ToArray();

    double[][] zentren = punkte
        .OrderBy(x => rnd.Next())
        .Take(k)
        .Select(p => new double[] { p[0], p[1] })
        .ToArray();

    int[] cluster = new int[punkte.Length];
    bool geändert = true;
    int iteration = 0;

    while (geändert && iteration < maxIter)
    {
        geändert = false;
        iteration++;

        for (int i = 0; i < punkte.Length; i++)
        {
            int besterCluster = 0;
            double besteDistanz = Math.Sqrt(
                Math.Pow(punkte[i][0] - zentren[0][0], 2) +
                Math.Pow(punkte[i][1] - zentren[0][1], 2));

            for (int c = 1; c < k; c++)
            {
                double dist = Math.Sqrt(
                    Math.Pow(punkte[i][0] - zentren[c][0], 2) +
                    Math.Pow(punkte[i][1] - zentren[c][1], 2));

                if (dist < besteDistanz)
                {
                    besteDistanz = dist;
                    besterCluster = c;
                }
            }

            if (cluster[i] != besterCluster)
            {
                cluster[i] = besterCluster;
                geändert = true;
            }
        }

        for (int c = 0; c < k; c++)
        {
            var mitglieder = Enumerable.Range(0, punkte.Length)
                .Where(i => cluster[i] == c)
                .ToList();

            if (mitglieder.Count == 0)
                continue;

            zentren[c][0] = mitglieder.Average(i => punkte[i][0]);
            zentren[c][1] = mitglieder.Average(i => punkte[i][1]);
        }
    }

    return cluster;
}


private void perstellen_Click(object sender, RoutedEventArgs e)
{
    PersonErstellen wnd = new PersonErstellen();

    bool? result = wnd.ShowDialog();

    if (result == true) {
        MSG msg = new MSG();
        msg.Type = Type.Request;
        msg.Action = "CreatePerson";
        msg.Person = new PersonData
        {
            Name = wnd.PersonName,
            Longitude = wnd.Longitude,
            Latitude = wnd.Latitude
        };

        client.Send(msg);
    }
}

private void routeanzeigen_Click(object sender, RoutedEventArgs e)
{
    if (currentPersons.Count == 0 || currentCluster == null)
    {
        MessageBox.Show("Bitte zuerst Personen und Helfer anzeigen.");
        return;
    }

    if (helperStarts == null || helperStarts.Any(x => x == null))
    {
        MessageBox.Show("Bitte zuerst für jeden Helfer einen Startpunkt auf der Karte setzen.");
        return;
    }

    Brush[] farben =
    {
Brushes.Red,
Brushes.Blue,
Brushes.Green,
Brushes.Orange,
Brushes.Purple,
Brushes.Brown,
Brushes.Cyan,
Brushes.Magenta,
Brushes.Yellow,
Brushes.Lime
};

    // Punkte neu zeichnen
    Map.Children.Clear();

    for (int i = 0; i < currentPersons.Count; i++)
    {
        Rectangle el = new Rectangle();
        el.Width = 20;
        el.Height = 20;
        el.Fill = farben[currentCluster[i] % farben.Length];

        double x = Map.ActualWidth * (currentPersons[i].Longitude - 16.209652) / (16.281017 - 16.209652);
        double yBottom = Map.ActualHeight * (currentPersons[i].Latitude - 47.786898) / (47.846533 - 47.786898);

        Canvas.SetLeft(el, x);
        Canvas.SetBottom(el, yBottom);

        Map.Children.Add(el);
    }

    // Startpunkte wieder zeichnen + Route pro Helfer
    for (int h = 0; h < currentHelperCount; h++)
    {
        Point start = helperStarts[h].Value;

        Ellipse marker = new Ellipse();
        marker.Width = 12;
        marker.Height = 12;
        marker.Fill = Brushes.Black;
        Canvas.SetLeft(marker, start.X - 6);
        Canvas.SetTop(marker, start.Y - 6);
        Map.Children.Add(marker);

        var clusterPoints = new List<Point>();

        for (int i = 0; i < currentPersons.Count; i++)
        {
            if (currentCluster[i] == h)
            {
                double x = Map.ActualWidth * (currentPersons[i].Longitude - 16.209652) / (16.281017 - 16.209652);
                double yBottom = Map.ActualHeight * (currentPersons[i].Latitude - 47.786898) / (47.846533 - 47.786898);
                double yTop = Map.ActualHeight - yBottom;

                clusterPoints.Add(new Point(x + 5, yTop - 5));
            }
        }

        var route = NearestNeighborRoute(start, clusterPoints);

        for (int i = 0; i < route.Count - 1; i++)
        {
            Line line = new Line();
            line.X1 = route[i].X;
            line.Y1 = route[i].Y;
            line.X2 = route[i + 1].X;
            line.Y2 = route[i + 1].Y;
            line.Stroke = farben[h % farben.Length];
            line.StrokeThickness = 2;

            Map.Children.Add(line);
        }
    }
}

private List<Point> NearestNeighborRoute(Point start, List<Point> ziele)
{
    List<Point> route = new List<Point>();
    List<Point> remaining = new List<Point>(ziele);

    Point current = start;
    route.Add(current);

    while (remaining.Count > 0)
    {
        Point nearest = remaining[0];
        double bestDist = Dist(current, nearest);

        for (int i = 1; i < remaining.Count; i++)
        {
            double d = Dist(current, remaining[i]);
            if (d < bestDist)
            {
                bestDist = d;
                nearest = remaining[i];
            }
        }

        route.Add(nearest);
        remaining.Remove(nearest);
        current = nearest;
    }

    return route;
}

private double Dist(Point a, Point b)
{
    double dx = a.X - b.X;
    double dy = a.Y - b.Y;
    return Math.Sqrt(dx * dx + dy * dy);
}
}
}