using LinqToDB;
using LinqToDB.Internal.SqlQuery;
using System.DirectoryServices;
using System.IO;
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
using static LinqToDB.Common.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Osterhasenhiflsprogramm
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Osterhasenhiflsprogramm.OsterhasenDb db { get; set; } =
    new Osterhasenhiflsprogramm.OsterhasenDb(
        new DataOptions<Osterhasenhiflsprogramm.OsterhasenDb>(
            new DataOptions()
                .UseConnectionString(ProviderName.SQLiteMS, "Data Source=Osterhasen.db")));

        public int selectedplayer;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void perstellen_Click(object sender, RoutedEventArgs e)
        {
            Personerstellen x = new Personerstellen();
            x.erstellenbtn.Click += (sender, e) => {
                //ID zurückbekommen bei autoincrement: 
                //var id = db.InsertWithInt64Identity(obj);

                Personen p = new Personen();
                p.Name = x.nametb.Text;
                p.Longitude = double.Parse(x.longtb.Text);
                p.Lattitude = double.Parse(x.latttb.Text);
                db.Insert(p);
                x.Close();
            };
            x.Show();
        }

        private void personenanzeigen_Click(object sender, RoutedEventArgs e)
        {
            Personlbl.Content = "geht";
            Personen personen = new Personen();
            personen.Name = "Viktorr";
            personen.Longitude = 16.245000;
            personen.Lattitude = 47.817000;
            db.Insert(personen);
            Personen personen2 = new Personen();
            personen.Name = "Viktorr2";
            personen.Longitude = 16.220000;
            personen.Lattitude = 47.800000;
            db.Insert(personen);
            Personen personen3 = new Personen();
            personen.Name = "Viktorr3";
            personen.Longitude = 16.270000;
            personen.Lattitude = 47.840000;
            db.Insert(personen);
            db.Insert(new Personen { Name = "Anna", Longitude = 16.214200, Lattitude = 47.842100 });
            db.Insert(new Personen { Name = "Ben", Longitude = 16.220500, Lattitude = 47.793400 });
            db.Insert(new Personen { Name = "Clara", Longitude = 16.233800, Lattitude = 47.825700 });
            db.Insert(new Personen { Name = "David", Longitude = 16.276200, Lattitude = 47.801500 });
            db.Insert(new Personen { Name = "Emma", Longitude = 16.248900, Lattitude = 47.838800 });
            db.Insert(new Personen { Name = "Felix", Longitude = 16.261400, Lattitude = 47.789900 });
            db.Insert(new Personen { Name = "Greta", Longitude = 16.209900, Lattitude = 47.817600 });
            db.Insert(new Personen { Name = "Hannes", Longitude = 16.280100, Lattitude = 47.846000 });
            db.Insert(new Personen { Name = "Ida", Longitude = 16.238200, Lattitude = 47.798800 });
            db.Insert(new Personen { Name = "Jonas", Longitude = 16.252700, Lattitude = 47.808900 });
            db.Insert(new Personen { Name = "Klara", Longitude = 16.266800, Lattitude = 47.834400 });
            db.Insert(new Personen { Name = "Lukas", Longitude = 16.224400, Lattitude = 47.814100 });
            db.Insert(new Personen { Name = "Mia", Longitude = 16.272900, Lattitude = 47.820500 });
            db.Insert(new Personen { Name = "Noah", Longitude = 16.216700, Lattitude = 47.805200 });
            db.Insert(new Personen { Name = "Olivia", Longitude = 16.244600, Lattitude = 47.845200 });
            db.Insert(new Personen { Name = "Paul", Longitude = 16.258300, Lattitude = 47.796700 });
            db.Insert(new Personen { Name = "Quirin", Longitude = 16.229100, Lattitude = 47.832600 });
            db.Insert(new Personen { Name = "Rosa", Longitude = 16.270400, Lattitude = 47.812300 });
            db.Insert(new Personen { Name = "Simon", Longitude = 16.241500, Lattitude = 47.787400 });
            db.Insert(new Personen { Name = "Tina", Longitude = 16.255900, Lattitude = 47.827800 });



            Map.Children.Clear();
            var res = db.Personens.ToList();
            foreach (var item in res)
            {

                double latitude = (double)(item).Lattitude;
                double longitude = (double)(item).Longitude;
                Rectangle el = new Rectangle();
                el.Height = 20;
                el.Width = 20;
                el.Fill = System.Windows.Media.Brushes.Red;
                el.Stroke = System.Windows.Media.Brushes.Black;
                el.StrokeThickness = 1;
                el.Tag = item;

                /*
                Canvas.SetBottom(el, Map.ActualHeight * ((double)item.Lattitude - UNTEN_LATITUDE) / (OBEN_LATITUDE - UNTEN_LATITUDE));
                Canvas.SetLeft(el, Map.ActualWidth * ((double)item.Longitude - LINKS_LONGITUDE) / (RECHTS_LONGITUDE - LINKS_LONGITUDE));
                */
                Canvas.SetBottom(el, Map.ActualHeight * ((double)item.Lattitude - 47.786898) / ( 47.846533 - 47.786898));
                Canvas.SetLeft(el, Map.ActualWidth * ((double)item.Longitude - 16.209652) / (16.281017 - 16.209652));

                Map.Children.Add(el);

                el.MouseDown += (s, e) =>
                {
                    Rectangle el = (Rectangle)s;
                    Personen p = (Personen)el.Tag;
                    selectedplayer = (int)p.Id;
                    Personlbl.Content = p.Name;
                };

            }
        }

        private void helferanzeigen_Click(object sender, RoutedEventArgs e)
        {
            var list = db.Personens.ToList();
            int count = list.Count;
            if(helfertb.Text == "")
            {
                MessageBox.Show("Du musst eine anzahl an helfern eingeben");
                return;
            }
            int helfer = int.Parse(helfertb.Text);
            int[] prohelfer = new int[helfer];
            int crackcounter = 0;
            for(int i = 0; i < helfer; i++)
            {
                prohelfer[i] = 0;
            }
            for(int i = 0; i < count; i++)
            {           
                if (crackcounter < helfer)
                {
                    prohelfer[crackcounter] += 1;
                    crackcounter++;
                }
                else
                {
                    crackcounter = 0;
                    prohelfer[crackcounter] += 1;
                    crackcounter++;
                }
                    
            }

            Brush[] clusterfarben = {   Brushes.Red,
                                    Brushes.Blue,
                                    Brushes.Green,
                                    Brushes.Orange,
                                    Brushes.Purple,
                                    Brushes.Brown,
                                    Brushes.Cyan,
                                    Brushes.Magenta,
                                    Brushes.Yellow,
                                    Brushes.Lime};
            double[][] data = new double[list.Count][];
            int xy = 0;
            foreach (var item in list)
            {
                data[xy] = new double[2];
                data[xy][0] =(double)item.Longitude;
                data[xy][1] = (double)item.Lattitude;
                xy++;
            }
            var res = KMeans(data, helfer);
            Map.Children.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                
                int cluster = res.labels[i];
                
                Rectangle el = new Rectangle();
                el.Height = 20;
                el.Width = 20;
                el.Fill = clusterfarben[cluster];
                
                el.StrokeThickness = 1;
                el.Tag = list[i];

                Canvas.SetBottom(el, Map.ActualHeight * ((double)list[i].Lattitude - 47.786898) / (47.846533 - 47.786898));
                Canvas.SetLeft(el, Map.ActualWidth * ((double)list[i].Longitude - 16.209652) / (16.281017 - 16.209652));

                Map.Children.Add(el);

                el.MouseDown += (s, e) =>
                {
                    Rectangle el = (Rectangle)s;
                    Personen p = (Personen)el.Tag;
                    selectedplayer = (int)p.Id;
                    Personlbl.Content = p.Name;
                };
            }


            //Personlbl.Content = prohelfer[0].ToString() + " " +  prohelfer[helfer - 1].ToString();

        }

        static (int[] labels, double[][] centroids) KMeans(
        double[][] data, int k, int maxIter = 100)
        {
            int n = data.Length, dim = data[0].Length;
            var rng = new Random(42);

            // Zufällige Startpunkte als Centroids
            var centroids = data.OrderBy(_ => rng.Next())
                .Take(k).Select(p => p.ToArray()).ToArray();
            int[] labels = new int[n];

            for (int iter = 0; iter < maxIter; iter++)
            {
                // Zuordnung
                bool changed = false;
                for (int i = 0; i < n; i++)
                {
                    int best = 0;
                    double bestDist = Distance(data[i], centroids[0]);
                    for (int c = 1; c < k; c++)
                    {
                        double d = Distance(data[i], centroids[c]);
                        if (d < bestDist) { bestDist = d; best = c; }
                    }
                    if (labels[i] != best) { labels[i] = best; changed = true; }
                }
                if (!changed) break; // Konvergiert

                // Centroids neu berechnen
                for (int c = 0; c < k; c++)
                {
                    var members = data.Where((_, i) => labels[i] == c).ToArray();
                    if (members.Length == 0) continue;
                    for (int d = 0; d < dim; d++)
                        centroids[c][d] = members.Average(p => p[d]);
                }
            }
            return (labels, centroids);
        }



        static (double cost, List<int> path) NearestNeighbor(
        double[,] dist, int n, int start = 0)
        {
            var visited = new bool[n];
            var path = new List<int> { start };
            visited[start] = true;
            double cost = 0;
            int current = start;

            for (int i = 1; i < n; i++)
            {
                int nearest = -1;
                double minD = double.MaxValue;
                for (int j = 0; j < n; j++)
                    if (!visited[j] && dist[current, j] < minD)
                    { minD = dist[current, j]; nearest = j; }

                visited[nearest] = true;
                path.Add(nearest);
                cost += minD;
                current = nearest;
            }
            cost += dist[current, start];
            path.Add(start);
            return (cost, path);
        }
        static double Distance(double[] a, double[] b)
            => Math.Sqrt(a.Zip(b, (x, y) => (x - y) * (x - y)).Sum());

        private void routeanzeigen_Click(object sender, RoutedEventArgs e)
        {
            string colour = "";
            var perso = new List<Personen>();
            Personen p = db.Personens.Find((long)selectedplayer);
            foreach(UIElement rl in Map.Children)
            {
                if(rl is Rectangle rel)
                {
                    Personen prl = (Personen)rel.Tag;
                    if (prl.Id == p.Id)
                    {
                        colour = rel.Fill.ToString();

                    }
                }
               
            }
            foreach (UIElement rl in Map.Children)
            {
                if(rl is Rectangle rel)
                {
                    if (rel.Fill.ToString() == colour)
                    {
                        perso.Add((Personen)rel.Tag);
                    }
                }
              
            }

            int n = perso.Count;
            double[,] distanzmatrix = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    double dx = (double)perso[i].Longitude - (double)perso[j].Longitude;
                    double dy = (double)perso[i].Lattitude - (double)perso[j].Lattitude;
                    distanzmatrix[i, j] = Math.Sqrt(dx * dx + dy * dy);
                }
            }
            int startindex = perso.FindIndex(f => f.Id == (long)selectedplayer);
            var res = NearestNeighbor(distanzmatrix, n, startindex);

            for (int i = 0; i < res.path.Count - 2; i++)
            {
                Personen a = perso[res.path[i]];
                Personen b = perso[res.path[i + 1]];
                /*
                double x1 = Map.ActualWidth * ((double)a.Longitude - LINKS_LONGITUDE) / (RECHTS_LONGITUDE - LINKS_LONGITUDE);
                double y1 = Map.ActualHeight * ((double)a.Lattitude - UNTEN_LATITUDE) / (OBEN_LATITUDE - UNTEN_LATITUDE);
                */
                double x1 = Map.ActualWidth * ((double)a.Longitude - 16.209652) / (16.281017 - 16.209652);
                double y1 = Map.ActualHeight * ((double)a.Lattitude - 47.786898) / (47.846533 - 47.786898);

                double x2 = Map.ActualWidth * ((double)b.Longitude - 16.209652) / (16.281017 - 16.209652);
                double y2 = Map.ActualHeight * ((double)b.Lattitude - 47.786898) / (47.846533 - 47.786898);

                Line line = new Line();
                line.X1 = x1;
                line.Y1 = Map.ActualHeight - y1;
                line.X2 = x2;
                line.Y2 = Map.ActualHeight - y2;
                line.Stroke = (Brush)new BrushConverter().ConvertFromString(colour); //farbe zu brush
                line.StrokeThickness = 2;

                Map.Children.Add(line);
            }


        }
    }
}