// Screen Sound
using System.Runtime.Serialization;

string mensagemDeBoasVindas = "Boas vindas ao Screen Sound";
//List<string> listaDasBandas = new List<string> { "matue", "beatles", "Calipso" };

Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("link park", new List<int> { 10, 8, 5 });
bandasRegistradas.Add("beatles", new List<int>());

void exibirLogo()
{
    Console.WriteLine(@"

░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    
}

void ExibirOpcoesDoMenu()
{
    exibirLogo();
    Console.WriteLine(mensagemDeBoasVindas);
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para listar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite 5 para exibir a calculadora (subtração, divisão, adição e multiplicação");
    Console.WriteLine("Digite 6 para exibir o somador de elementos de inteiros em uma lista");
    Console.WriteLine("digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    string OpcaoEscolhida = Console.ReadLine()!;
    int OpcaoEscolhidaNumerica = int.Parse(OpcaoEscolhida);
    switch (OpcaoEscolhidaNumerica)
    {
        case 1:
            registrarbandas();
            break;
        case 2:
            mostrarBandasRegistradas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            mediaNota();
            break;
        case 5: calculadora();
            break;
            case 6: somaDeLista();
            break;
        case -1:
            Console.WriteLine("você escolheu a opção -1");
            break;
        default:
            Console.WriteLine("Tchau Tchauu :3");
            break;
    }
}

void registrarbandas()
{
    
    Console.Clear();
    exibirLogo();
    exibirTituloOpcao("registro das bandas");
    Console.Write("digite o nome da banda que deseja registrar :");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeDaBanda, new List<int>());
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso");
    Thread.Sleep( 2000 );
    Console.Clear();
    ExibirOpcoesDoMenu();
}

void mostrarBandasRegistradas()
{
    Console.Clear();
    exibirLogo();
    exibirTituloOpcao("Exibindo todas as bandas cadastradas");
    //for (int i = 0; i < listaDasBandas.Count; i++)
    //{   
     //   Console.WriteLine($"Banda: {listaDasBandas[i]}");
    //}

    foreach(string banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    
    Console.WriteLine("\ndigite uma tecla para voltar ao menu principal;");
    Console.ReadKey();
    Console.Clear();
    ExibirOpcoesDoMenu();
}

void calculadora()
{
    Console.Clear();

    Console.WriteLine("Digite 1 para fazer uma adição (+)");
    Console.WriteLine("Digite 2 para fazer uma subtração (-)");
    Console.WriteLine("Digite 3 para fazer uma divisão (/)");
    Console.WriteLine("Digite 4 para fazer uma multiplicação (*)");

    int operacaoEscolhida = int.Parse(Console.ReadLine()!);

    switch (operacaoEscolhida)
    {
        case 1: soma();
            break;
        case 2: subtracao();
        break;
        case 3: divisao();
        break;
        case 4: multiplicacao();
        break;
        default:
            ExibirOpcoesDoMenu();
            break;
    }

    void soma()
    {
        Console.Clear();
        Console.WriteLine("informe o primeiro número");
        int a = int.Parse(Console.ReadLine()!);
        Console.Clear();
        Console.WriteLine("informe o segundo número");
        int b = int.Parse(Console.ReadLine()!);
        Console.Clear();
        int resultadosoma = (a + b);
        Console.WriteLine($"o resultado da soma de {a} + {b} = {resultadosoma}");
        Thread.Sleep(2000);
        calculadora();
    }

    void subtracao()
    {
        Console.Clear();
        Console.WriteLine("informe o primeiro número");
        int a = int.Parse(Console.ReadLine()!);
        Console.Clear();
        Console.WriteLine("informe o segundo número");
        int b = int.Parse(Console.ReadLine()!);
        Console.Clear();
        int resultadosubtracao = (a - b);
        if (a < b)
        {
            resultadosubtracao = (b - a);
        } else
        {
            resultadosubtracao = (a - b);
        }
        Console.WriteLine($"o resultado da soma de {a} - {b} = {resultadosubtracao}");
        Thread.Sleep(2000);
        calculadora();
    }

    void divisao()
    {
        Console.Clear();
        Console.WriteLine("informe o primeiro número");
        int a = int.Parse(Console.ReadLine()!);
        Console.Clear();
        Console.WriteLine("informe o segundo número");
        int b = int.Parse(Console.ReadLine()!);
        Console.Clear();
        if (b == 0)
        {
            Console.WriteLine("Não pode ser divido por 0");
            Thread.Sleep(2000);
            calculadora();
        }
        else
        {
            int resultadodivisao = (a / b);
            Console.WriteLine($"o resultado da divisão de {a} / {b} = {resultadodivisao}");
            Thread.Sleep(2000);
            calculadora();
        } 
    }

    void multiplicacao()
    {
        Console.Clear();
        Console.WriteLine("informe o primeiro número");
        int a = int.Parse(Console.ReadLine()!);
        Console.Clear();
        Console.WriteLine("informe o segundo número");
        int b = int.Parse(Console.ReadLine()!);
        Console.Clear();
        int resultadomultiplicacao = (a * b);
        Console.WriteLine($"o resultado da soma de {a} * {b} = {resultadomultiplicacao}");
        Thread.Sleep(2000);
        calculadora();
    }

}

void somaDeLista()
{
    Console.Clear();
    List<int>somandoList = new List<int>{ 1 , 6 , 6 , 5};
    int soma = 0;
    Console.WriteLine(somandoList);
    foreach (int numero in somandoList)
    {
        Console.WriteLine($"Numero: {numero}");
    }

    foreach (int n in somandoList)
    {
        soma += n;
        Console.WriteLine($"A soma total é: {soma}");
    }

}

void exibirTituloOpcao(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string linha = string.Empty.PadLeft(quantidadeDeLetras , '_');
    Console.WriteLine(linha);
    Console.WriteLine(titulo);
    Console.WriteLine(linha + "\n");
}

void AvaliarBanda()
{
    //Digite qual banda deseja avaliar
    // se a banda existir no dicionários >> atribuir nota
    // se não existir, exibe mensagem e volta ao menu

    Console.Clear();
    exibirTituloOpcao("Avaliar Banda");
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Qual a nota que a banda {nomeDaBanda} merece: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine($"\na nota {nota} foi registrada com sucesso para a banda {nomeDaBanda}");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    } else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada");
        Console.WriteLine("Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}

void mediaNota()
{
    Console.Clear();
    exibirLogo();
    exibirTituloOpcao("nota media das bandas");
    Console.Write("Digite o nome da banda que deseja visualizar a media de notas: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        List<int> notasDaBanda = bandasRegistradas[nomeDaBanda];
        double media = notasDaBanda.Average();
        Console.WriteLine($"a media de nota da banda {nomeDaBanda} é {media}");
    }
    else
    {
        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada");
        Console.WriteLine("Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }

}


ExibirOpcoesDoMenu();
