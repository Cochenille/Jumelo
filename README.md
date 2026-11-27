# Jumelo

Application de bureau du Service des stages : elle jumelle les finissants en Techniques de l'informatique avec les
offres de stage des entreprises. WPF, C#, .NET 10, MVVM sans cadriciel, SQLite avec Entity Framework Core, tests xUnit
et Moq.

## Mise en situation

> Les personnes, les entreprises et les données sont fictives.

Chaque automne, **Geneviève Lavoie**, coordonnatrice des stages du département d'informatique, doit placer une
soixantaine de finissants dans les stages de la session d'hiver. Les entreprises de la région lui envoient leurs offres
par courriel : un poste, une voie (développement d'applications ou réseaux et sécurité), une moyenne minimale, parfois un
permis de conduire ou l'anglais, et un nombre de places. Jusqu'ici, elle faisait tout dans un fichier Excel partagé, avec
des couleurs pour savoir qui était placé où. Deux fois l'an dernier, un même étudiant a été promis à deux entreprises.

Une équipe de finissants de l'an dernier a commencé **Jumelo** dans le cadre d'un projet de session, puis elle a obtenu
son diplôme. **Vous reprenez l'application.** Personne de l'équipe précédente n'est joignable : le code, les tests et ce
README sont tout ce qu'il reste.

Ce que l'application fait déjà :

| Vue | Ce qu'on y fait |
|---|---|
| Jumelage | Choisir un étudiant sans stage et une offre ; l'application refuse un jumelage incompatible et explique pourquoi |
| Offres de stage | Consulter les offres et leurs stagiaires, annuler un jumelage avant le début des stages |
| Tableau de bord | Voir combien de finissants sont placés, qui ne l'est pas et quelles offres ont encore des places |

Règles convenues avec Geneviève :

- un étudiant n'a qu'un seul stage à la fois ;
- une offre accepte au plus son nombre de places ;
- l'étudiant doit être de la voie demandée, avoir **au moins** la moyenne minimale, et avoir un permis de conduire ou
  parler anglais si l'offre l'exige ;
- un jumelage peut être annulé jusqu'au premier jour des stages (18 janvier 2027) ; il reste alors dans l'historique.

Ce que Geneviève a écrit dans son dernier courriel à l'équipe précédente :

> « Merci pour la première version, ça change ma vie. Quelques affaires pour la suite, quand vous aurez le temps :
> quand je choisis un étudiant, j'aimerais voir tout de suite les offres qui lui conviennent au lieu de les essayer une
> par une. Et l'an prochain, j'aimerais que les étudiants puissent me donner leurs trois choix préférés, puis que
> l'application me propose un jumelage pour tout le monde d'un coup. Je ne sais pas trop comment ça devrait marcher quand
> deux étudiants veulent la même place, on s'en reparlera. Ah, et il y a des petites choses bizarres à l'écran
> des fois, mais je ne saurais pas vous dire quoi exactement. »

## Lancer l'application

SDK .NET 10 (voir `global.json`), puis, à la racine du dépôt :

```powershell
dotnet run --project Jumelo
```

Vous pouvez aussi ouvrir `Jumelo.sln` dans Visual Studio 2026 et lancer le projet `Jumelo`.

Au premier lancement, la base SQLite est créée dans `%APPDATA%\Jumelo\` et remplie avec 12 finissants, 5 entreprises et
6 offres. Pour repartir de zéro, fermez l'application et supprimez le fichier `.db` indiqué dans `Jumelo/appsettings.json`.

### Dans VS Code

1. Ouvrez le dossier du dépôt (`code .`). VS Code propose d'installer les extensions recommandées :
   **C# Dev Kit** et **GitHub Copilot Chat**. Acceptez.
2. `Ctrl+Maj+B` compile la solution ; la tâche `test` (palette de commandes, « Tasks: Run Test Task ») lance les tests.
   L'explorateur de tests de C# Dev Kit les affiche aussi un par un.
3. `F5` compile et lance l'application avec le débogueur.

VS Code n'a pas de designer XAML : pour retoucher une vue visuellement, ouvrez la solution dans Visual Studio.

## Organisation

| Dossier | Contenu |
|---|---|
| `Jumelo/Model` | Entités (`Etudiant`, `Entreprise`, `Offre`, `Jumelage`), `Voie`, `ResultatOperation`, `IHorloge` |
| `Jumelo/Model/Jumelages` | `ServiceJumelage`, `VerificateurCompatibilite`, `ReglesJumelage` |
| `Jumelo/Model/Interfaces` et `Model/DAL` | Interfaces d'accès aux données et leurs implémentations EF Core |
| `Jumelo/Data` | `JumeloDbContext`, `DonneesDeDepart`, `ConfigurationApplication` |
| `Jumelo/ViewModel` | `BaseViewModel` et un ViewModel par vue |
| `Jumelo/View` | Vues XAML |
| `Jumelo/Utils` | `ObservableObject`, `RelayCommand`, services liés à WPF (navigation, dialogues, horloge) |
| `Jumelo.Tests` | Même arborescence que le projet ; `Integration/` utilise SQLite en mémoire |

## Tests

```powershell
dotnet build
dotnet test
```

Le pipeline GitHub Actions compile et exécute les tests à chaque pull request et sur `main`.
