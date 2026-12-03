//jednořádkový komentář


/*
toto je
více řádkový
komentář
*/

// jako první si připravíme smyčku pro opakování programu
Console.Clear();
string again ="a";
//.ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A".
while(again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("**********************************************");
    Console.WriteLine("****** Generátor - max a min + obrazec *******");
    Console.WriteLine("**********************************************");
    Console.WriteLine("************** František Malý ****************");
    Console.WriteLine("**********************************************");
    Console.WriteLine("**********************************************");

    //vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných:");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Nezadali jste kladné celé číslo! Zadejte počet čísel znovu:");
    }


    //vstup pro dolní mez
    Console.Write("Zadejte dolní mez:");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu:");
    }


    //vstup pro horní mez
    Console.Write("Zadejte horní mez, vetší nebo rovno hodnotě pro dolni mez:");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu:");
    }

    //Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==============================");

    //Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet vygenerovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound};");

    Console.WriteLine("==============================");
    Console.WriteLine();


    //Jádro algoritmu


    // deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();
    // Random myRandNumb = new Random(50); // pevný seed pro testovací účely (vždy stejná čísla)

    for(int i = 0; i < myRandNumbs.Length ; i++)
    {
        // generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }


    // Konec jádra algoritmu

    //začátek konkrétního jádra algoritmu
    // hledáni maxima, minima a a jejich umístení
    int max = myRandNumbs[0]; // předpokládáme že nulty prvek v poli je maximem
    int min = myRandNumbs[0]; // předpokládáme že nulty prvek v poli je minimem
    int posMax = 0;
    int posMin = 0;

    for (int i = 1; i < n; i++)
    {
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            posMax = i;
        }
        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            posMin = i;
        }
    }

    Console.WriteLine();
    Console.WriteLine("================================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {posMax}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {posMin}");
    Console.WriteLine("================================================");
    Console.WriteLine();



    // nova cast programu: prevod maxima do binarni(dvojkove) soustavy

    //osetreni specialnich pripadu (nula a zaporna cisla)
    if(max == 0)
    {
        Console.Write($"Binární zápis maxima ({max}): 0");
    }
    else if (max < 0)
    {
        Console.Write("Maximum je zaporné číslo - nebudeme převádět.");
    }
    else
    {
        // Pracovní proměnná, abychom si hodnotu puvodniho maxim neprepsali
        int tempMax = max;

        //pole pro ulozeni zbytku po celociselnem deleni (datovy tym int ma maximalne 32 bitu, velikost 32 tedy vzdy staci)
        int[] remainders = new int[32];
        int count = 0; // pocitadlo kolik bitu jsme ziskali

        //hlavni cyklus pro prevod do binarni
        while(tempMax > 0)
        {
            // zbytek po deleni zakladem soustavy v pripade binarni soustavy je to dvojka
            remainders[count] = tempMax % 2;

            // celociselne deleni 2 (proto abychom se posunuli na dalsi rad)
            tempMax = tempMax / 2;

            // zvyseni poctu nalezenych zbytku
            count++;
        }
        
        
        Console.Write($"Binární zápis maxima ({max}): ");
        //vypis zbytku,  ale v opacnem poradi(od posledniho k prvnimu)
        for(int i = count-1;i >= 0;i--)
        {
            
            Console.Write(remainders[i]);
            

        }
        Console.WriteLine();

    }


         //konec konkrétního jádra algoritmu

     //dotaz směrem k uživateli na opkování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stisknete klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakoukoli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu?");
    again = Console.ReadLine() ?? "";



}

