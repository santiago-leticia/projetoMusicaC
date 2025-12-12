// Screen Sound

//funcao como def 
//primeiro indica se vai ter retorno ou nao
string mesagemDeBoasVidas = "Boas vindas ao Screen Sound";
//List<string> listaDasBandas = new List<string>() { "U2","THE BEACTHE","Pink Floyd"};
//quando nao tem retorno usa o void

//dicionario, depois vamos definir o valor mas vai ser um lista
Dictionary<string, List<int>> bandasRegistrada= new Dictionary<string, List<int>>();
bandasRegistrada.Add("Link Park", new List<int> { 10, 8, 6 });//lista com valores
bandasRegistrada.Add("Vocalord", new List<int>());//lista vazia
void ExibirMensagemDeBoasVindas()
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    //@ para manter a formatação do texto e também para pular linha sem precisar do \n
    //isso é verbaim literal string, no jeito que quer aparecar
    Console.WriteLine(mesagemDeBoasVidas);

}

void ExibirOpcoesDoMenu()
{
    ExibirMensagemDeBoasVindas();
    Console.WriteLine(@"
Digite a opção desejada:

    Digite 1 para registrar uma banda
    Digite 2 para mostrar todas as bandas
    Digite 3 para avaliar uma banda
    Digite 4 para mostrar a média de uma banda
    Digite 0 para sair");

    Console.Write("Digite a sua escolha: ");
    string escolha = Console.ReadLine()!;
    int opcaoNumerica= int.Parse(escolha);
    //vai retornar uma string 

    switch (opcaoNumerica)
    {
        case 1: RegistrarBanda();
            break;
        case 2: MostrarBandasRegistradas();
            break;
        case 3:
            AvaliarUmaBanda();
            break;
        case 4:
            CalcularMediaBanda();
            break;
        case 0:
            FinalizarProgramar();
            break;
        default: Console.WriteLine("Opcao invalida");
            break;
    }


}
void RegistrarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Registro de Bandas");
    Console.Write("Digite o nome da banda que deseja resgistrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistrada.Add(nomeDaBanda, new List<int>());
    Console.WriteLine($"Banda {nomeDaBanda} foi registrada com sucesso.");
    //DEPOIS PARA ELE ESPERAR
    Thread.Sleep(2000);
    Console.Clear();
    ExibirOpcoesDoMenu();

}

void MostrarBandasRegistradas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Bandas Registradas");
    /*for(int i=0; i < listaDasBandas.Count; i++)
    {
        Console.WriteLine($"Banda: {listaDasBandas[i]}");
    }*/
    foreach (string banda in bandasRegistrada.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }
    Console.WriteLine("Digite uma tecla para retornar ao menu");
    Console.ReadKey();
    Console.Clear();
    ExibirOpcoesDoMenu();

}

void ExibirTituloDaOpcao(string titulo)
{      //lenght conta a quantidade de letras
    int quantidadeDeLetras = titulo.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras,'*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");

}
void AvaliarUmaBanda()
{
    //digiyr qual banda deseja avaliar
    // se a banda exitir no dicionario >> atribuir uma nota
    // senao, volta ao menu principal

    Console.Clear();
    ExibirTituloDaOpcao("Avaliar banda");

    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    //pequisar se existe
    if (bandasRegistrada.ContainsKey(nomeDaBanda))
    {
        Console.WriteLine($"Qual a nota que a banda {nomeDaBanda} merece: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistrada[nomeDaBanda].Add(nota);
        Console.WriteLine($"Nota: {nota} foi registrada com sucesso na banda {nomeDaBanda}");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} nao foi encontrada");
        Console.WriteLine("Digite uma tecla para volta");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}

void CalcularMediaBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Média da Banda");
    Console.Write("Digite o nome da banda que deseja calcular a média: ");
    string nomeDaBanda = Console.ReadLine()!;
    if(bandasRegistrada.ContainsKey(nomeDaBanda))
    {
       foreach (int nota in bandasRegistrada[nomeDaBanda])
        {
            Console.WriteLine($"Nota: {nota}");
        }
        //calcular a media
        double media = 0;

        if (bandasRegistrada[nomeDaBanda].Count > 0)
        //Count conta a quantidade de elementos na lista
        {
            media = bandasRegistrada[nomeDaBanda].Average();
            //Average calcula a media dos valores da lista
            Console.WriteLine($"\nA média da banda {nomeDaBanda} é {media}");
        }
        else
        {
            Console.WriteLine("\nEssa banda nao possui notas");
        }
        Console.WriteLine("\nDigite uma tecla para voltar ao menu");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} nao existe no sistema");
        Console.WriteLine("Digite uma tecla para voltar ao menu");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}
void FinalizarProgramar()
{
    Console.Clear();
    ExibirTituloDaOpcao("Finalizando o programa");
    Console.WriteLine("Obrigado por utilizar o Screen Sound");
    Thread.Sleep(2000);
}

//algo bastante dispada, para escrever um texto pode utilizar o "" 
//como o java vai precisa colocar o ponto e vingula la no final de cada linha
ExibirOpcoesDoMenu();



