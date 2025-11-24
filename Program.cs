// Screen Sound
// List<string> listaDeBandas = new List<string> { "Helloween", "Megadeth", "Iron Mouse" };

Dictionary <string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("Helloween", new List<int>());
bandasRegistradas.Add("Megadeth", new List<int> { 8, 7, 4, 9 });
bandasRegistradas.Add("Iron Mouse", new List<int> { 10, 10, 8, 5 });


void exibirLogoSubtitulo(string texto)
{
    Console.Clear();
    Console.WriteLine(@"
    █▀ █▀▀ █▀█ █▀▀ █▀▀ █▄░█   █▀ █▀█ █░█ █▄░█ █▀▄
    ▄█ █▄▄ █▀▄ ██▄ ██▄ █░▀█   ▄█ █▄█ █▄█ █░▀█ █▄▀
    ");

    int quantidadeDeLetras = texto.Length;
    string margem = string.Empty.PadLeft(quantidadeDeLetras, '-');
    Console.WriteLine("\n" + margem);
    Console.WriteLine(texto);
    Console.WriteLine(margem);
}

void exibirMenu()
{
    exibirLogoSubtitulo("Boas-vindas ao Screen Sound");

    Console.WriteLine("\n [ 1] - Registrar banda");
    Console.WriteLine(" [ 2] - Mostrar todas as bandas");
    Console.WriteLine(" [ 3] - Avaliar uma banda");
    Console.WriteLine(" [ 4] - Exibir média de uma banda");
    Console.WriteLine(" [-1] - Sair");

    Console.Write("\n Digite uma opcão: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);

    switch (opcaoEscolhidaNumerica)
    {
        case 1:
            registrarBanda();
            break;
        case 2:
            listarBandas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            verificarMediaBanda();
            break;
        case -1:
            Console.WriteLine("\n Fechando o programa, Tchau! :)\n");
            Thread.Sleep(3000);
            break;
        default:
            Console.WriteLine("\n Opção invalida.");
            Thread.Sleep(2000);
            exibirMenu();
            break;
    }
}

void registrarBanda()
{
    exibirLogoSubtitulo("Registro de Bandas");

    Console.Write("\nDigite o nome da banda que deseja registrar: ");
    string nomeBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeBanda, new List<int>());
    Console.WriteLine($"\nA Banda {nomeBanda}, foi registrada com sucesso! :)");

    Thread.Sleep(2000);
    exibirMenu();

}

void listarBandas()
{
    exibirLogoSubtitulo("Lista de Bandas Cadastradas:");
    // for (int i = 0; i < bandasRegistrada.Count; i++)
    // {
    //     Console.WriteLine($"{i + 1} - {bandasRegistradas[i]}");
    // }
    int i = 1;
    foreach (var banda in bandasRegistradas)
    {
        Console.WriteLine($"{i} - {banda.Key}");
        i++;
    }

    Console.WriteLine("\nAperte qualquer tecla para voltar.");
    Console.ReadKey();
    exibirMenu();
}

void AvaliarBanda()
{
    exibirLogoSubtitulo("Avalie Uma Banda");

    Console.Write("\nDigite o nome da banda que deseja avaliar: ");
    string banda = Console.ReadLine()!;

    if (bandasRegistradas.ContainsKey(banda))
    {
        Console.Write($"\nDe 0 a 10 qual nota você da para a banda {banda}: ");
        int nota = int.Parse(Console.ReadLine()!);

        bandasRegistradas[banda].Add(nota);

        Console.WriteLine($"\nVocê deu a nota {nota} para a banda {banda}, obrigado pela avaliação!");
        Thread.Sleep(4000);
        exibirMenu();
    } else
    {
        Console.WriteLine("\nEstá banda não está cadastrada. :(");
        Console.WriteLine("\nAperte qualquer tecla para voltar ao menu principal.");
        Console.ReadKey();
        exibirMenu();
    }
}

void verificarMediaBanda()
{
    exibirLogoSubtitulo("Verificar média de uma banda:");
    Console.Write("\nDigite o nome da banda que deseja verificar a média: ");
    string banda = Console.ReadLine()!;

    if (bandasRegistradas.ContainsKey(banda))
    {

        List<int> notas = bandasRegistradas[banda];
        Console.WriteLine($"\nA média da banda {banda} é {notas.Average()}.");

        Console.WriteLine("\nAperte qualquer tecla para voltar ao menu principal.");
        Console.ReadKey();
        exibirMenu();
    } else
    {
        Console.WriteLine("\nEstá banda não está cadastrada. :(");
        Console.WriteLine("\nAperte qualquer tecla para voltar ao menu principal.");
        Console.ReadKey();
        exibirMenu();
    }

}

exibirMenu();