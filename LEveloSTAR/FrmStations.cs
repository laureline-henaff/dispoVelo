using System;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;

namespace LEveloSTAR
{
    public partial class FrmStations : Form
    {
        private Passerelle laPasserelle;            // la passerelle d'accès aux services web

        private ListeStations laListeStations;      // contiendra l'ensemble des stations
        private String msg;

        private PointLatLng THABOR = new PointLatLng(48.114208, -1.668977);            // Parc du Thabor à Rennes
        private PointLatLng DELASALLE = new PointLatLng(48.12546, -1.668239);          // Lycée de la Salle
        private PointLatLng MAIRIE = new PointLatLng(48.112102, -1.680228);            // Mairie de Rennes

        private GMapOverlay leCalqueDesReperesFixes;            // le calque contenant les repères fixes
        private GMapOverlay leCalqueDesStations;                // le calque contenant les marqueurs des stations
        private GMarkerGoogle unMarqueur;                       // un marqueur de station

        // le constructeur
        public FrmStations()
        {
            InitializeComponent();

            // Chargement et initialisation de la carte
            laCarte.MapProvider = GMap.NET.MapProviders.GoogleMapProvider.Instance;
            GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
            laCarte.DragButton = MouseButtons.Left;

            // modifie les dimensions de la carte pour occuper tout l'espace disponibles du formaulaire
            laCarte.Left = 0;
            laCarte.Top = 0;
            laCarte.Width = this.ClientSize.Width;
            laCarte.Height = this.ClientSize.Height;

            // ajoute un calque sur la carte pour afficher les repères fixes
            leCalqueDesReperesFixes = new GMapOverlay("repères fixes");
            laCarte.Overlays.Add(leCalqueDesReperesFixes);

            // ajoute un calque sur la carte pour afficher les marqueurs des stations
            leCalqueDesStations = new GMapOverlay("marqueurs des stations");
            laCarte.Overlays.Add(leCalqueDesStations);

            // centrage de la carte sur le parc du Thabor et réglage du zoom
            laCarte.Position = THABOR;
            laCarte.Zoom = 13;
            afficherReperesFixes();

            // création de la passerelle en version JSON
            laPasserelle = new PasserelleJSON();

            // charger l'ensemble des stations à partir du service web
            this.laListeStations = new ListeStations();
            msg = laPasserelle.getListeStations(laListeStations);
            if (msg != "")
            {
                MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                afficherMarqueurs(null);
            }
        }

        // modifie les dimensions de la carte pour occuper tout l'espace disponible du formaulaire
        private void FrmStations_Resize(object sender, EventArgs e)
        {
            laCarte.Left = 0;
            laCarte.Top = 0;
            laCarte.Width = this.ClientSize.Width;
            laCarte.Height = this.ClientSize.Height;
        }

        // cette procédure évènementielle est activée par un clic sur un marqueur de station
        private void laCarte_OnMarkerClick(GMapMarker item, MouseEventArgs e)
        {
            String idSation = item.ToolTipText.Substring(0, 4);
            Station laStationChoisie = laListeStations.getLaStation(idSation);

            // affiche les stations avec des marqueurs bleus (sauf pour la station sélectionnée qui est en rouge)
            afficherMarqueurs(laStationChoisie);

            // récupération des informations de disponibilité des vélos par appel du service web
            String msg = laPasserelle.getDetailStation(laStationChoisie);

            // affichage des informations récupérées
            if (msg != "")
            {
                // informations non disponibles
                msg = "Informations indisponibles";
                MessageBox.Show(msg, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                msg = "Station " + laStationChoisie.Id + " - " + laStationChoisie.Nom + "\r\n";
                msg += "Adresse : " + laStationChoisie.Adresse + "\r\n";
                if(laStationChoisie.PossedeTpe == true)
                {
                    msg += "Paiement par carte possible" + "\r\n\r\n";
                }
                else
                {
                    msg += "Pas de paiement par carte" + "\r\n\r\n";
                }
                msg += "Vélos disponibles : " + laStationChoisie.VelosDisponibles.ToString() + "\r\n";
                msg += "Socles disponibles : " + laStationChoisie.SoclesDisponibles.ToString() + "\r\n";
                msg += "Etat : " + laStationChoisie.Etat + "\r\n";

                txtInfosStationChoisie.Text = msg;
            }
        }

        // affiche les repères fixes avec des punaises jaunes
        private void afficherReperesFixes()
        {
            unMarqueur = new GMarkerGoogle(MAIRIE, GMarkerGoogleType.yellow_pushpin);
            unMarqueur.ToolTipText = "Mairie de Rennes";
            leCalqueDesReperesFixes.Markers.Add(unMarqueur);        // ajoute le marqueur au calque

            unMarqueur = new GMarkerGoogle(DELASALLE, GMarkerGoogleType.yellow_pushpin);
            unMarqueur.ToolTipText = "Lycée De La Salle";
            leCalqueDesReperesFixes.Markers.Add(unMarqueur);        // ajoute le marqueur au calque
        }

        // affiche les stations avec des marqueurs bleus (sauf pour la station sélectionnée qui est en rouge)
        private void afficherMarqueurs(Station laStationChoisie)
        {
            // efface les marqueurs précédents
            leCalqueDesStations.Clear();

            // boucle sur toutes les stations
            for (int i = 1; i < this.laListeStations.getNbStations(); i++)
            {
                Station uneStation = this.laListeStations.getLaStation(i);

                // crée un marqueur bleu ou rouge
                if(laStationChoisie != null && uneStation.Id == laStationChoisie.Id){
                    unMarqueur = new GMarkerGoogle(new PointLatLng(uneStation.Latitude, uneStation.Longitude), GMarkerGoogleType.red_dot);
                }
                else
                {
                    unMarqueur = new GMarkerGoogle(new PointLatLng(uneStation.Latitude, uneStation.Longitude), GMarkerGoogleType.blue_dot);
                }

                // ajoute le nom de la station dans une info-bulle
                unMarqueur.ToolTipText = uneStation.Id + "-" + uneStation.Nom;

                // ajoute le marqueur au calque
                leCalqueDesStations.Markers.Add(unMarqueur);
            }
        }

    }
}
