namespace aula11;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("======Dia da Semana======");
        Console.Write("Digite um número entre 1 e 7 : ");

        var num = Convert.ToInt32(Console.ReadLine());

        switch (num)
        {
            case 1:
                Console.WriteLine("O dia da semana é Segunda!");
                break;

            case 2:
                Console.WriteLine("O dia da semana é terça-feira !");
                break;

            case 3:
                Console.WriteLine("O dia da semana é Quarta-Feira!");
                break;

            case 4:
                Console.WriteLine("O dia da Semana é quinta-feira!");
                break;

            case 5:
                Console.WriteLine("O dia da semana é sexta-feira!");
                break;

            case 6:
                Console.WriteLine("O dia da semana é Sabado!");
                break;

            case 7:
                Console.WriteLine("O dia da semana é Domingo1 ");
                break;



               

        } 
        
    }
}