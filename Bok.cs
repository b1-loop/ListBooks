using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListBooks
{
    //📚 Övning 2 – LISTA(List<Bok>)
    //🎯 Syfte:
    //Träna på att skapa klasser och använda listor för att lagra objekt.
    //💻 Uppgift:
    //Skapa en konsolapplikation som hanterar en samling böcker.
    //I menyn ska användaren kunna:
    //📗 Lägga till en bok(be om titel, författare och årtal).
    //📖 Visa alla böcker i samlingen.
    //🔍 Söka efter en bok genom titel och visa dess detaljer.
    //💡 Tips:
    //Använd foreach för att visa alla böcker.
    //Använd if och ToLower() för enkel sökning utan att vara känslig för stora / små bokstäver.


    //Skapa en klass Bok med egenskaper:
    //Titel(string)
    //Författare(string)
    //YearPublished(int)
    //Skapa en List<Bok> för att lagra böcker.
    public class Bok
    {
        public string Writer { get; set; }
        public string Titel { get; set; }
        public int YearPublished {get; set;}

        public Bok(string writer, string titel, int yearpublished) 
        {
            Writer = writer;
            Titel = titel;
            YearPublished = yearpublished;
        }

        public void ShowInfo() 
        {
            Console.WriteLine($"Booktitel is {Titel} pulished {YearPublished} from {Writer}");
            
        }
    }
}
