// Screen Sound
List<string> listaDeBandas = new List<string>{"Helloween","Megadeth","Iron Mouse"};

void exibirLogoSubtitulo(string texto)
{
    Console.Clear();
    Console.WriteLine(@"
    █▀ █▀▀ █▀█ █▀▀ █▀▀ █▄░█   █▀ █▀█ █░█ █▄░█ █▀▄
    ▄█ █▄▄ █▀▄ ██▄ ██▄ █░▀█   ▄█ █▄█ █▄█ █░▀█ █▄▀
    ");
    Console.WriteLine($"\n" + texto);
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
    listaDeBandas.Add(nomeBanda);
    Console.WriteLine($"\nA Banda {nomeBanda}, foi registrada com sucesso! :)");

    Thread.Sleep(2000);
    exibirMenu();

}

void listarBandas()
{
    exibirLogoSubtitulo("Lista de Bandas Cadastradas:\n");
    for (int i = 0; i < listaDeBandas.Count; i++)
    {
        Console.WriteLine($"{i + 1} - {listaDeBandas[i]}");
    }

    Console.WriteLine("\nAperte qualquer tecla para voltar.");
    Console.ReadKey();
    exibirMenu();
}

exibirMenu();