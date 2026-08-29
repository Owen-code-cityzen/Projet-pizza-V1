//var pizza1 = new Pizza("4 fromage", 11.5f, true);
//pizza1.Afficher();

var listePizzas = new List<Pizza>() {

   new Pizza("4 fromage", 11.5f, true,new List<string> {"cantal","mozzarela","gruyere","fromage de chevre"}),
   new Pizza("margherita", 8f, true, new List<string> {"sauce tomate","basilic", "mozzarela","poivron","coriande"}),
   new Pizza("indienne", 10f, false, new List<string>{"boeuf","oeuf","mais","coriande","oignon"}),
   new Pizza ("calzone", 12f,false, new List<string>{"tomate","jambon","persil","oignons"}),
   new Pizza ("mexicaine", 13f,false, new List<string>{"jambon","oeuf","fromage","poulet"}),
   new Pizza("hawai pure",10.5f,true,new List<string>{"ananas","basilic","pois chiche","champignons","tomates"})
};

//listePizzas = listePizzas.OrderBy(p => p.prix).ToList();
//listePizzas = listePizzas.Where(p => p.ingredients.Contains("tomate")).ToList();

float prixMin, prixMax;
Pizza pizzaPrixMin = null;
Pizza pizzaPrixMax = null;

prixMin = listePizzas[0].prix;
prixMax = listePizzas[0].prix;

pizzaPrixMin = listePizzas[0];
pizzaPrixMax = listePizzas[0];

//pizza (V)

var pizzasVegetarienne = new List<Pizza>();

foreach(var v in listePizzas)
{
    if(v.vegetarienne == true)
    {
        pizzasVegetarienne.Add(v);
    }
}

foreach(var pizza in listePizzas)
{
    if(pizza.prix < prixMin)
    {
        prixMin = pizza.prix;
        pizzaPrixMin = pizza;
    }
    if (pizza.prix > prixMax)
    {
        prixMax = pizza.prix;
        pizzaPrixMax = pizza;
    }
}

foreach (var pizza in listePizzas)
{
    pizza.Afficher();
}

Console.WriteLine();
Console.WriteLine("Les pizzas vegetarienne sont:");

foreach (var pizza in pizzasVegetarienne)
{
    pizza.Afficher();
}


Console.WriteLine();
Console.WriteLine("La pizza la moins chere est: ");
pizzaPrixMin.Afficher();

Console.WriteLine();
Console.WriteLine("La pizza la plus chere est: ");
pizzaPrixMax.Afficher();


class Pizza
{
    string nom;
    public float prix { get; private set; }
    public bool vegetarienne { get; private set; }
    public List<string> ingredients { get; private set; }

    public Pizza ( string nom, float prix, bool vegetarienne, List<string> ingredients)
    {
        this.nom = nom;
        this.prix = prix;
        this.vegetarienne = vegetarienne;
        this.ingredients = ingredients;
    }

    public void Afficher()
    {
        /* string badgeVegetarienne = "(V)";

         if (!vegetarienne)

         {
             badgeVegetarienne = "";
         }*/ //Ancienne implementation (trop longue)
        string badgeVegetarienne = vegetarienne ? " (V) " : "";// (nouvelle implementation plus simple)

        string nomAfficher = FormatpremiereLettreMajuscule(nom);


        /* var ingredientsAfficher = new List<string>();

         foreach(var ingredient in ingredients)
         {
             ingredientsAfficher.Add(FormatpremiereLettreMajuscule(ingredient));
         }*/

        var ingredientsAfficher = ingredients.Select(i => FormatpremiereLettreMajuscule(i)).ToList();

        Console.WriteLine(nomAfficher + badgeVegetarienne+ " - " + prix + " $");
        Console.WriteLine(string.Join(", ", ingredientsAfficher));
        Console.WriteLine();

    }
    private static string FormatpremiereLettreMajuscule(string s)
    {
        if (string.IsNullOrEmpty(s))
            return s;

        string minuscule = s.ToLower();
        string majuscule = s.ToUpper();

        string resultat = majuscule[0] + minuscule[1..];

        return resultat;
    }
}


