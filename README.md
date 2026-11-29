# dispoVelo

> Les vélos dispo à Rennes, en un clic sur la carte.

**dispoVelo** (anciennement *veloStar*) est une application Windows (C# / WinForms) qui affiche sur une carte les stations de vélos en libre-service **LE vélo STAR** de Rennes, avec la disponibilité en temps réel de la station sélectionnée.

![Logo dispoVelo](Images/logoVeloStar.jpg)

## Fonctionnalités

- Carte interactive (GMap.NET, fond Google Maps)
- Marqueurs pour chaque station (identifiant + nom en infobulle)
- Repères fixes : Mairie de Rennes, Lycée De La Salle
- Clic sur une station : marqueur rouge et affichage de ses informations (adresse, paiement par carte, vélos disponibles, socles disponibles, état)
- Données récupérées depuis un service web (format JSON)
- Calcul de distances entre stations / repères

## Prérequis

- Windows
- Visual Studio 2013 ou plus récent
- .NET Framework 4.0
- Accès Internet (chargement des tuiles de la carte)

## Structure du dépôt

| Dossier / fichier | Rôle |
|---|---|
| `LEveloSTAR/` | Projet principal (`FrmStations`, `ListeStations`) |
| `UnitTestLEveloSTAR/` | Projet de tests unitaires (référencé dans la solution) |
| `Release-NETv4.0/` | Bibliothèques GMap.NET (Core, WindowsForms, WindowsPresentation) |
| `Json130r1/` | Bibliothèque Json.NET 13.0 r1 |
| `Images/` | Logos et icônes |
| `LEveloSTAR.sln` | Solution Visual Studio |

## Installation et lancement

1. Cloner le dépôt :
   ```bash
   git clone https://github.com/laurelinehenaff/velostar.git
   ```
2. Ouvrir `LEveloSTAR.sln` dans Visual Studio.
3. Vérifier que les références `GMap.NET.Core` et `GMap.NET.WindowsForms` pointent vers `Release-NETv4.0/`.
4. Compiler et lancer (F5).

## Technologies

- C# / Windows Forms
- [GMap.NET](https://github.com/judero01col/GMap.NET)
- [Json.NET](https://www.newtonsoft.com/json)

## Crédits et licences

- GMap.NET : voir `Release-NETv4.0/License.txt`
- Json.NET : voir `Json130r1/license.txt`

## Auteur

Laureline Henaff
