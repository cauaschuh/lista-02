public class AtividadesRepeticao
{
    public static void Atividade11()
    {
        
        Console.WriteLine("Informe o número final da contagem:");

        int numeroFinal = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= numeroFinal; i++)
        {
            Console.WriteLine(i);
        }
    }


    public static void Atividade12()
    {
        
        Console.WriteLine("Informe o número inicial da contagem regressiva:");

        int numero = Convert.ToInt32(Console.ReadLine());

        for (int i = numero; i >= 0; i--)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Fim da contagem.");
    }


    public static void Atividade13()
    {
        
         Console.WriteLine("Informe o número da tabuada:");

        int numero = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(numero + " * " + i + " = " + (numero * i));
        }
    }


    public static void Atividade14()
    {
        Console.WriteLine("Informe o primeiro valor:");
        int valor1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o segundo valor:");
        int valor2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o terceiro valor:");
        int valor3 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o quarto valor:");
        int valor4 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe o quinto valor:");
        int valor5 = Convert.ToInt32(Console.ReadLine());

        int soma = valor1 + valor2 + valor3 + valor4 + valor5;

        double media = soma / 5.0;

        Console.WriteLine("Soma dos valores: " + soma);
        Console.WriteLine("Média dos valores: " + media);
    
    }


    public static void Atividade15()
    {
        int positivos = 0;
        int negativos = 0;
        int zeros = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Informe um número:");

            int numero = Convert.ToInt32(Console.ReadLine());

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                zeros++;
            }
        }

        Console.WriteLine("Quantidade de positivos: " + positivos);
        Console.WriteLine("Quantidade de negativos: " + negativos);
        Console.WriteLine("Quantidade de zeros: " + zeros);
    
    }


    public static void Atividade16()
    {
        const int senhaCorreta = 1234;

        Console.WriteLine("Digite a senha numérica para acesso:");

        int senha = Convert.ToInt32(Console.ReadLine());

        if (senha == senhaCorreta)
        {
            Console.WriteLine("Acesso permitido.");
        }
        else
        {
            Console.WriteLine("Acesso negado. Senha incorreta.");
        }
    }


    public static void Atividade17()
    {
      
        int nota;

        Console.WriteLine("Informe uma nota de 0 a 10:");
        nota = Convert.ToInt32(Console.ReadLine());

        while (nota < 0 || nota > 10)
        {
            Console.WriteLine("Nota inválida. Informe novamente.");
            nota = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Nota registrada: " + nota);
    
    }


    public static void Atividade18()
    { 
        int quantidadeClientes;
        int tempoAtendimento;
        int tempoTotal = 0;
        int tempoMedio;

        Console.WriteLine("Informe a quantidade de clientes atendidos:");
        quantidadeClientes = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= quantidadeClientes; i++)
        {
            Console.WriteLine("Informe o tempo do atendimento:");
            tempoAtendimento = Convert.ToInt32(Console.ReadLine());

            tempoTotal = tempoTotal + tempoAtendimento;
        }

        tempoMedio = tempoTotal / quantidadeClientes;

        Console.WriteLine("Tempo total de atendimento: " + tempoTotal + " minutos");
        Console.WriteLine("Tempo médio por cliente: " + tempoMedio + " minutos");
    }
}