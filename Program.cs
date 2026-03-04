using System;
   namespace Cardapio
{
     public class Program
    {
        
     
    static void Main(string[] args)
      {  
           decimal totalGeral = 0;
           bool exibirMenu = true;
            while (exibirMenu)
            {
    
             Console.Clear();
             Console.WriteLine("***********************************************");
             Console.WriteLine("*                  Menu                       *");
             Console.WriteLine("*            Faça seu pedido                  *");
             Console.WriteLine("*            1 Lanche                         *");
             Console.WriteLine("*            2 Acompanhamento                 *");
             Console.WriteLine("*            3 Bebida                         *");
             Console.WriteLine("*            4 Sair do pedido                 *");
             Console.WriteLine("***********************************************");

             int opcao;                              
            if (! int.TryParse (Console.ReadLine(), out opcao))
 
             {
               Console.WriteLine("Opção inválida!");
               Console.ReadKey();
               continue;
             }

               switch (opcao)

               {
                 case 1:
                 MenuLanches(ref totalGeral);
                 break;

                 case 2:
                 MenuAcompanhamentos(ref totalGeral);
                 break;

                 case 3:
                 MenuBebidas(ref totalGeral);
                 break;

                 case 4:
                 exibirMenu = false;
                 Console.WriteLine("\nPedido finalizado!");
                 break;
       
                 default:
                 Console.WriteLine("Opção inválida!");
                 break;
            
                 Console.ReadKey();
                 break;
                }
                
                   }  

          Console.WriteLine($"\nTotal do pedido:R$ {totalGeral}");       
       }    
    
          
static void MenuLanches(ref decimal totalGeral)

{
  bool exibirMenu = true;

  while (exibirMenu)
  {
    
    Console.Clear();
    Console.WriteLine("***********************************************");
    Console.WriteLine("*            1 Misto quente           R$6,50  *");
    Console.WriteLine("*            2 Hamburguer             R$10,25 *");
    Console.WriteLine("*            3 X-Salada               R$12,10 *");
    Console.WriteLine("*            4 X-bacon                R$14,10 *");
    Console.WriteLine("*            5 X-egg bacon            R$16,05 *");
    Console.WriteLine("*            6 vegetariano            R$15,15 *");
    Console.WriteLine("*            7 X-Tudo                 R$25,10 *");
    Console.WriteLine("*            0 Voltar ao Menu principal       *");
    Console.WriteLine("*            Escolha uma opção:               *"); 
    Console.WriteLine("***********************************************");

      int opcao;                              
    if (! int.TryParse (Console.ReadLine(), out opcao))
 
     {
     Console.WriteLine("Opção inválida!");
     Console.ReadKey();
     continue;
     }

      switch (opcao)
       {
        case 1:
            totalGeral += 6.50m;
            break;

        case 2:
              totalGeral += 10.25m;
            break;

        case 3:
              totalGeral += 12.10m;
            break;

        case 4:
            totalGeral += 14.10m;
            break;
             
        case 5:
             totalGeral += 16.05m;
            break;

        case 6:
           totalGeral += 15.15m;
            break;

        case 7:
           totalGeral += 25.10m;
            break;
        
        case 0:
           exibirMenu = false;
            break;
       default:
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            break;

        }    
    
    }
}  


static void MenuAcompanhamentos(ref decimal totalGeral)

{
  
    bool exibirMenu = true;
    while (exibirMenu)
    {

 Console.Clear();
 Console.WriteLine("***********************************************");
 Console.WriteLine("*            1 Batata frita           R$10,10 *");
 Console.WriteLine("*            2 Anéis de cebola        R$12,20 *");
 Console.WriteLine("*            3 Palitos de queijo      R$12,15 *");
 Console.WriteLine("*            4 Nuggets                R$14,05 *");
 Console.WriteLine("*            5 Batata doce frita      R$14,10 *");
 Console.WriteLine("*            6 Nachos                 R$14,20 *");
 Console.WriteLine("*            7 Guacamole              R$12,10 *");
 Console.WriteLine("*            0 Voltar ao Menu principal       *");
 Console.WriteLine("*            Escolha:                         *"); 
 Console.WriteLine("***********************************************");

      int opcao;                              
    if (! int.TryParse (Console.ReadLine(), out opcao))
     {
     Console.WriteLine("Opção inválida!");
     Console.ReadKey();
     continue;
     }

        switch (opcao)
       {
        case 1:
            totalGeral += 10.10m;
            break;

        case 2:
             totalGeral += 12.20m;
            break;

        case 3:
            totalGeral += 12.15m;
            break;

        case 4:
            totalGeral += 14.05m;
            break;
             
        case 5:
             totalGeral += 14.10m;
            break;

        case 6:
           totalGeral += 14.20m;
            break;

        case 7:
            totalGeral += 12.10m;
            break;

        case 0:
           exibirMenu = false;
            break; 
        default:
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            break;
        
            
        }
    }         

}

          static void MenuBebidas(ref decimal totalGeral)
          {
             bool exibirMenu = true;
             while (exibirMenu)
               {

 Console.Clear();
 Console.WriteLine("***********************************************");
 Console.WriteLine("*        1 Refri Lata                  R$6,50 *");
 Console.WriteLine("*        2 Suco Lata                   R$6,50 *");
 Console.WriteLine("*        3 Refri 1L                    R$9,10 *");
 Console.WriteLine("*        4 Refri 1,5L                  R$14,20*");
 Console.WriteLine("*        5 Coca cola 600ML             R$7,15 *");
 Console.WriteLine("*        6 Guaraná Antarctica 2L       R$13,05*");
 Console.WriteLine("*        7 Refri 2L                    R$16,05*");
 Console.WriteLine("*            0 Voltar ao Menu principal       *");
 Console.WriteLine("*            Escolha:                         *"); 
 Console.WriteLine("***********************************************");

      int opcao;                              
    if (! int.TryParse (Console.ReadLine(), out opcao))

         {
           Console.WriteLine("Opçao inválida!");
           Console.ReadKey();
           continue;
         } 

         switch (opcao)
        {
        case 1:
            totalGeral += 6.50m;
            break;

        case 2:
             totalGeral += 6.50m;
            break;

        case 3:
            totalGeral += 9.10m;
            break;

        case 4:
            totalGeral += 14.20m;
            break;
             
        case 5:
             totalGeral += 7.15m;
            break;

        case 6:
            totalGeral += 13.05m;
            break;

        case 7:
            totalGeral += 16.05m;
            break;
        
        case 0:
           exibirMenu = false;
            break;
        default:
            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            break;
        }      
               }
       }
    }  
}       