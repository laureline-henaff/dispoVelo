# dispoVelo

> Les vélos dispo à Rennes, en un clic sur la carte.

**dispoVelo** est une application Windows (C# / WinForms) qui affiche sur une carte les stations de vélos en libre-service **LE vélo STAR** de Rennes, avec la disponibilité en temps réel de la station sélectionnée.

![Logo dispoVelo](Images/logoDispoVelo.jpg)

## Fonctionnalités

- Carte interactive (GMap.NET, fond Google Maps)
- Marqueurs pour chaque station (identifiant + nom en infobulle)
- Repères fixes : Mairie de Rennes, Lycée De La Salle
- Clic sur une station : marqueur rouge et affichage de ses informations (adresse, paiement par carte, vélos disponibles, socles disponibles, état)
- Données récupérées depuis un service web (format JSON)
- Calcul de distances entre stations / repères

## Prérequis

- Windows
- MSBuild avec prise en charge de NuGet `PackageReference`
- Références de compilation .NET Framework 4.5
- Accès Internet (chargement des tuiles de la carte)

## Structure du dépôt

| Dossier / fichier | Rôle |
|---|---|
| `dispoVelo/` | Projet principal (`FrmStations`, `ListeStations`) |
| `Release-NETv4.0/` | Archive des bibliothèques GMap.NET |
| `Json130r1/` | Archive des sources Json.NET 13.0 r1 |
| `Images/` | Logos et icônes |
| `dispoVelo.sln` | Solution Visual Studio |

## Installation et lancement

1. Cloner le dépôt :
   ```bash
   git clone https://github.com/laureline-henaff/dispoVelo.git
   ```
2. Restaurer les dépendances du projet principal depuis une invite MSBuild.
   ```powershell
   msbuild dispoVelo\dispoVelo.csproj -t:Restore
   ```
3. Récupérer les sources manquantes avant de compiler. Le projet référence notamment `Program.cs`, `Station.cs`, `Passerelle.cs` et `PasserelleJSON.cs`. La solution référence aussi le projet de tests `UnitTestDispoVelo`, absent du dépôt.

## Mises à jour des dépendances

Dependabot vérifie chaque semaine les références NuGet de `dispoVelo/dispoVelo.csproj` et propose des mises à jour par pull request. Les mises à jour de GMap.NET sont regroupées. Le passage à GMap.NET 2.0.2 ou ultérieur demande d'abord de relever la cible .NET Framework du projet, puis d'ajuster la règle dans `.github/dependabot.yml`.

## Technologies

- C# / Windows Forms
- [GMap.NET](https://github.com/judero01col/GMap.NET)
- [Json.NET](https://www.newtonsoft.com/json)

## Crédits et licences

- GMap.NET : voir `Release-NETv4.0/License.txt`
- Json.NET : voir `Json130r1/license.txt`

## Auteur

Laureline Henaff
