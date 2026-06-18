public class AtividadesSistemas
{
    public static void Atividade19()
    {
        int saldo;
        int operacao;
        int valor;

        Console.WriteLine("Informe o saldo inicial:");
        saldo = Convert.ToInt32(Console.ReadLine());

        operacao = 0;

        while (operacao != 3)
        {
            Console.WriteLine("Escolha a operação:");
            Console.WriteLine("1 - Entrada de dinheiro");
            Console.WriteLine("2 - Saída de dinheiro");
            Console.WriteLine("3 - Encerrar");

            operacao = Convert.ToInt32(Console.ReadLine());

            if (operacao == 1)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                valor = Convert.ToInt32(Console.ReadLine());

                saldo = saldo + valor;

                Console.WriteLine("Entrada registrada. Saldo atual: R$ " + saldo);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                valor = Convert.ToInt32(Console.ReadLine());

                if (valor <= saldo)
                {
                    saldo = saldo - valor;
                    Console.WriteLine("Saída registrada. Saldo atual: R$ " + saldo);
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente.");
                }
            }
            else if (operacao == 3)
            {
                Console.WriteLine("Saldo final: R$ " + saldo);
            }
            else
            {
                Console.WriteLine("Operação inválida.");
            }
        }
    }


    public static void Atividade20()
    {
        int estoque;
        int operacao;
        int quantidade;

        Console.WriteLine("Informe a quantidade inicial em estoque:");
        estoque = Convert.ToInt32(Console.ReadLine());

        operacao = 0;

        while (operacao != 4)
        {
            Console.WriteLine("\nEscolha a operação:");
            Console.WriteLine("1 - Entrada de produtos");
            Console.WriteLine("2 - Saída de produtos");
            Console.WriteLine("3 - Consultar estoque");
            Console.WriteLine("4 - Encerrar");

            operacao = Convert.ToInt32(Console.ReadLine());

            if (operacao == 1)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                quantidade = Convert.ToInt32(Console.ReadLine());

                estoque = estoque + quantidade;

                Console.WriteLine("Entrada registrada. Estoque atual: " + estoque);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                quantidade = Convert.ToInt32(Console.ReadLine());

                if (quantidade <= estoque)
                {
                    estoque = estoque - quantidade;

                    Console.WriteLine("Saída registrada. Estoque atual: " + estoque);
                }
                else
                {
                    Console.WriteLine("Quantidade insuficiente em estoque.");
                }
            }
            else if (operacao == 3)
            {
                Console.WriteLine("Estoque atual: " + estoque);
            }
            else if (operacao == 4)
            {
                Console.WriteLine("Estoque final: " + estoque);
            }
            else
            {
                Console.WriteLine("Operação inválida.");
            }
        }
    }    
}