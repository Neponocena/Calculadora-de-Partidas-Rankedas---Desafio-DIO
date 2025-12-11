using System;

namespace crankedas
{
    class Program
    {
        static void Main(string[]args)
        {
            Console.Clear();
            Console.WriteLine("Nome do herói?");
            String nome = Console.ReadLine();
            Console.WriteLine("--------------");
            Console.WriteLine("Quantidades de vitorias");
            Console.WriteLine("-------------------");
            var vitorias = int.Parse(Console.ReadLine());
            String nivel = "";
            
            

            if(vitorias < 10)
            {
                nivel = "Ferro"; 
            }

            else if (vitorias >=10 && vitorias<= 20)
            {
                nivel = "Bronze";
            }

            else if(vitorias >=21 && vitorias<=50)
            {
                nivel = "Prata";
            }

            else if(vitorias >=51 && vitorias<=80)
            {
                nivel = "Ouro";
            }

            else if(vitorias>=81 && vitorias<=90)
            {
                nivel = "Diamante";
            }

            else if(vitorias>=91 && vitorias <=100)
            {
                nivel = "Lendario";
            }

            else 
            {
                nivel = "Imortal";
            }    
            
            Console.WriteLine($"O Herói tem de saldo de {vitorias} vitorias está no nível {nivel}");
                
            
        }
        
    }
}