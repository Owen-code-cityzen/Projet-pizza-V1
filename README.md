# 🍕 Projet pizza V1 — catalogue en console

![C#](https://img.shields.io/badge/C%23-512BD4?logo=csharp&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white) ![Console](https://img.shields.io/badge/Interface-Console-333333)

[Français](#français) · [English](#english) · [Profil GitHub / GitHub profile](https://github.com/Owen-code-cityzen)

## Français

Ce projet d’apprentissage lit un catalogue de pizzas en JSON et l’affiche en console. Il met en pratique une classe C#, les collections et la manipulation de données.

### Fonctionnalités

- Lit et désérialise une liste de pizzas depuis `Fichier.json` avec Newtonsoft.Json.
- Affiche les pizzas, leurs ingrédients, les pizzas végétariennes, puis les pizzas les moins et les plus chères.
- Contient des fonctions pour créer une liste en code et la sérialiser avec `System.Text.Json`, mais elles ne sont **pas appelées** dans le parcours actuel.
- Signale une erreur de lecture ou de JSON invalide ; le programme poursuit ensuite avec une liste nulle et peut se terminer par une exception. Une liste vide provoque aussi une erreur.

### Technologies et prérequis

C# et .NET 8 ; [Newtonsoft.Json 13.0.4](https://www.nuget.org/packages/Newtonsoft.Json/13.0.4) pour la désérialisation et `System.Text.Json` pour la fonction de sérialisation non appelée. La restauration NuGet exige un accès à la source du paquet. Installer le [SDK .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) et Git.

### Installation et exécution

**Fichier requis :** avant de lancer le programme, créez `Fichier.json` dans le répertoire `Projet pizza V1` (le répertoire courant de la commande ci-dessous). Il n’est pas fourni dans le dépôt. Exemple minimal non vide :

```json
[
  { "nom": "margherita", "prix": 8, "vegetarienne": true, "ingredients": ["tomate", "mozzarella"] },
  { "nom": "indienne", "prix": 10, "vegetarienne": false, "ingredients": ["boeuf", "oignon"] }
]
```
```bash
git clone https://github.com/Owen-code-cityzen/Projet-pizza-V1.git
cd "Projet-pizza-V1/Projet pizza V1"
dotnet run --project "Projet pizza V1.csproj"
```



### Exemple en console

Exemple avec le fichier JSON ci-dessus ; le format du prix dépend de la culture système.

```text
Margherita (V)  - 8 $
Tomate, Mozzarella

Indienne - 10 $
Boeuf, Oignon

Les pizzas vegetarienne sont:
Margherita (V)  - 8 $
Tomate, Mozzarella

La pizza la moins chere est:
Margherita (V)  - 8 $
Tomate, Mozzarella

La pizza la plus chere est:
Indienne - 10 $
Boeuf, Oignon
```

### Structure du projet

```text
├── Projet pizza V1.sln
├── Projet pizza V1/
│   ├── Projet pizza V1.csproj
│   └── Program.cs
└── README.md
```

### Concepts mis en pratique

Classe et constructeur, propriétés, listes, boucles, LINQ (`Select`), JSON et gestion d’exceptions.

### Perspectives d’amélioration

Fournir un fichier d’exemple, arrêter proprement le programme si la lecture échoue ou si la liste est vide, valider les données et ajouter des tests.

---

## English

This learning project reads a JSON pizza catalogue and displays it in the console. It practises a C# class, collections and data manipulation.

### Features

- Reads and deserializes a list of pizzas from `Fichier.json` using Newtonsoft.Json.
- Displays pizzas and ingredients, vegetarian pizzas, then the least and most expensive pizzas.
- Contains functions to create a list in code and serialize it with `System.Text.Json`, but these are **not called** in the current flow.
- Reports file read or invalid JSON errors; execution then continues with a null list and may throw an exception. An empty list also causes an error.

### Technologies and prerequisites

C# and .NET 8; [Newtonsoft.Json 13.0.4](https://www.nuget.org/packages/Newtonsoft.Json/13.0.4) for deserialization and `System.Text.Json` for the unused serialization function. NuGet restore requires access to the package source. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and Git.

### Installation and execution

**Required file:** before running, create `Fichier.json` in the `Projet pizza V1` directory (the working directory of the command below). It is not included in the repository. Use the non-empty JSON example in the French section above.
```bash
git clone https://github.com/Owen-code-cityzen/Projet-pizza-V1.git
cd "Projet-pizza-V1/Projet pizza V1"
dotnet run --project "Projet pizza V1.csproj"
```



### Console example

Example using the JSON file above; price formatting depends on system culture. The program's prompts are in French.

```text
Margherita (V)  - 8 $
Tomate, Mozzarella

Indienne - 10 $
Boeuf, Oignon

Les pizzas vegetarienne sont:
Margherita (V)  - 8 $
Tomate, Mozzarella

La pizza la moins chere est:
Margherita (V)  - 8 $
Tomate, Mozzarella

La pizza la plus chere est:
Indienne - 10 $
Boeuf, Oignon
```

### Project structure

```text
├── Projet pizza V1.sln
├── Projet pizza V1/
│   ├── Projet pizza V1.csproj
│   └── Program.cs
└── README.md
```

### Concepts practised

Class and constructor, properties, lists, loops, LINQ (`Select`), JSON and exception handling.

### Possible improvements

Provide a sample file, stop cleanly on read failure or an empty list, validate data and add tests.

---

Projet d’apprentissage par [Owen-code-cityzen](https://github.com/Owen-code-cityzen) · Learning project by [Owen-code-cityzen](https://github.com/Owen-code-cityzen)
