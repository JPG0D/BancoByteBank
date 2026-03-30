using System;

public class Program
{
    public static void Main()
    {
        int opcao = 0;
        decimal saldo = 0;
        decimal valor;

        do
        {
            Console.ResetColor();
            Console.WriteLine("\n----- MENU -----");
            Console.WriteLine("\x1b[1m1. Sacar Dinheiro");
            Console.WriteLine("2. Ver saldo");
            Console.WriteLine("3. Fazer um depósito");
            Console.WriteLine("4. Sair\x1b[0m");
            Console.Write("\nEscolha uma opção: ");

            int.TryParse(Console.ReadLine(),out opcao);
            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o valor do saque: ");
                    valor = decimal.Parse(Console.ReadLine() ?? "");

                    if (valor <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n\x1b[1mValor inválido!\x1b[0m");
                    }
                    else if (saldo >= valor)
                    {
                        saldo -= valor;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n\x1b[1mSaque realizado com sucesso!");
                        if (saldo > 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"\nSeu saldo restante é de: R$ {saldo}\x1b[0m");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\nSeu saldo restante é de: R$ {saldo}\x1b[0m");
                        }
                        
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n\x1b[1mSaldo insuficiente!\x1b[0m");
                    }
                    break;

                case 2:
                    if(saldo >0){
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n\x1b[1mSeu saldo atual é: R$ {saldo}\x1b[0m");
                    }else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\n\x1b[1mSeu saldo atual é: R$ {saldo}\x1b[0m");
                    }
                    break;

                case 3:
                    Console.Write("\nDigite o valor do depósito: ");
                    valor = decimal.Parse(Console.ReadLine() ?? "");

                    if (valor > 0)
                    {
                        saldo += valor;
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("\n\x1b[1mDepósito realizado com sucesso!\x1b[0m");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\n\x1b[1mValor inválido!\x1b[0m");
                    }
                    break;

                case 4:
                    Console.WriteLine("\n\x1b[1mSaindo...\x1b[0m");
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n\x1b[1mOpção inválida!\x1b[0m");
                    break;
            }

        } while (opcao != 4);
    }
}

//Conta gold
//Investimento
//Conta carteira
//tempo da conta aberta 