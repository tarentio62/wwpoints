using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Windows.Data.Json;
using Windows.Storage;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// Le modèle de données défini par ce fichier sert d'exemple représentatif d'un modèle fortement typé
// modèle.  Les noms de propriétés choisis correspondent aux liaisons de données dans les modèles d'élément standard.
//
// Les applications peuvent utiliser ce modèle comme point de départ et le modifier à leur convenance, ou le supprimer complètement et
// le remplacer par un autre correspondant à leurs besoins. L'utilisation de ce modèle peut vous permettre d'améliorer votre application 
// réactivité en lançant la tâche de chargement des données dans le code associé à App.xaml lorsque l'application 
// est démarrée pour la première fois.

namespace WWPoints.Data
{
    /// <summary>
    /// Modèle de données d'élément générique.
    /// </summary>
    public class AlimentDataItem
    {
        public AlimentDataItem(int id, String libelle, String quantite, Decimal points, String categorie)
        {
            this.Id = id;
            this.Libelle = libelle;
            this.Quantite = quantite;
            this.Points = points;
            this.Categorie = categorie;
     
        }

        public int Id { get; set; }

        private string _libelle;
        public string Libelle
        {
            get
            {
                return _libelle.Replace("&#39;", "'");
            }
            set
            {
                _libelle = value;
            }
        }

        public string Quantite { get; set; }

        public decimal Points { get; set; }

        public string Categorie { get; set; }


        public static async Task<AlimentDataItem> GetAlimentAsync(int Id)
        {
            string url = "http://www.tirosor.fr/WPService.php";


            url += "/?id=" + Id.ToString();

            HttpClient httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url);

            var responseString = await response.Content.ReadAsStringAsync();
            var serializer = new JsonSerializer();
            var values = serializer.Deserialize<List<AlimentDataItem>>(
                                                   new JsonTextReader(new StringReader(responseString)));



            return values.First();
        }

        public static async Task<List<AlimentDataItem>> GetAliments(string recherche="")
        {
            string url = "http://www.tirosor.fr/WPService.php";

              if (recherche != "")
                  url += "/?search="+recherche;

            HttpClient httpClient = new HttpClient();
            var response = await httpClient.GetAsync(url);

            var responseString = await response.Content.ReadAsStringAsync();
            var serializer = new JsonSerializer();
            var values = serializer.Deserialize<List<AlimentDataItem>>(
                                                   new JsonTextReader(new StringReader(responseString)));

            return values;


        }



    }



}