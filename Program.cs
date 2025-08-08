using DesafioExplorando.Models;
using Newtonsoft.Json;

bool menu = true;

List<Pessoa> hospedes = new List<Pessoa>();
List<Suite> suites = new List<Suite>();
List<Reserva> reservas = new List<Reserva>();

if (File.Exists("Arquivos/suites.json"))
{
    string suitesJson = File.ReadAllText("Arquivos/suites.json");
    suites = JsonConvert.DeserializeObject<List<Suite>>(suitesJson) ?? new List<Suite>();
}
if (File.Exists("Arquivos/reservas.json"))
{
    string reservasJson = File.ReadAllText("Arquivos/reservas.json");
    reservas = JsonConvert.DeserializeObject<List<Reserva>>(reservasJson) ?? new List<Reserva>();
}


while (menu)
{
    Console.WriteLine("Bem-vindo ao sistema de reservas de hotel!");
    Console.WriteLine("Escolha uma opção:");
    Console.WriteLine("1 - Cadastrar suíte");
    Console.WriteLine("2 - Cadastrar hóspedes");
    Console.WriteLine("3 - Fazer reserva");
    Console.WriteLine("4 - Obter quantidade de hóspedes");
    Console.WriteLine("5 - Calcular valor da diária");
    Console.WriteLine("6 - Sair");

    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Digite o nome da suíte:");
            string nomeSuite = Console.ReadLine();

            Console.WriteLine("Digite o valor da diária:");
            decimal valorDiaria = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Digite a capacidade da suíte:");
            int capacidade = int.Parse(Console.ReadLine());

            Suite novaSuite = new Suite(nomeSuite, capacidade, valorDiaria);
            suites.Add(novaSuite);
            Console.WriteLine($"Suíte '{novaSuite.TipoSuite}' cadastrada com sucesso!");

            break;
        case "2":
            Console.WriteLine("Digite o nome do hóspede:");
            string nomeHospede = Console.ReadLine();

            Console.WriteLine("Digite o sobrenome do hóspede:");
            string sobrenomeHospede = Console.ReadLine();

            Pessoa novoHospede = new Pessoa(nomeHospede, sobrenomeHospede);
            hospedes.Add(novoHospede);

            Console.WriteLine($"Hóspede '{novoHospede.Nome} {novoHospede.Sobrenome}' cadastrado com sucesso!");
            break;
        case "3":
            if (suites.Count == 0)
            {
                Console.WriteLine("Nenhuma suíte cadastrada. Por favor, cadastre uma suíte primeiro.");
                break;
            }
            else
            {
                if (hospedes.Count == 0)
                {
                    Console.WriteLine("Nenhum hóspede cadastrado. Por favor, cadastre um hóspede primeiro.");
                    break;
                }
                else
                {
                    Console.WriteLine("Selecione uma suíte para reserva:");
                    for (int i = 0; i < suites.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} - {suites[i].TipoSuite} (Capacidade: {suites[i].Capacidade}, Diária: {suites[i].ValorDiaria:C})");
                    }

                    int suiteIndex = int.Parse(Console.ReadLine()) - 1;

                    if (suiteIndex < 0 || suiteIndex >= suites.Count)
                    {
                        Console.WriteLine("Índice de suíte inválido.");
                        break;
                    }

                    Suite suiteSelecionada = suites[suiteIndex];

                    if (suiteSelecionada.Capacidade < hospedes.Count)
                    {
                        string suitesSalvas = JsonConvert.SerializeObject(suites, Formatting.Indented);
                        File.WriteAllText("Arquivos/suites.json", suitesSalvas);

                        string reservasSalvas = JsonConvert.SerializeObject(reservas, Formatting.Indented);
                        File.WriteAllText("Arquivos/reservas.json", reservasSalvas);

                        throw new Exception($"A suíte '{suiteSelecionada.TipoSuite}' não comporta a quantidade de hóspedes cadastrados. Capacidade máxima: {suiteSelecionada.Capacidade}, Hóspedes cadastrados: {hospedes.Count}");
                    }

                    Console.WriteLine("Digite o numero de dias da reserva: ");
                    int numeroDias = int.Parse(Console.ReadLine());

                    Reserva novaReserva = new Reserva(numeroDias);
                    novaReserva.cadastrarSuite(suiteSelecionada);
                    novaReserva.cadastrarHospedes(new List<Pessoa>(hospedes)); // Passa uma cópia da lista de hóspedes
                    reservas.Add(novaReserva);

                    Console.WriteLine($"Reserva feita com sucesso para a suíte '{suiteSelecionada.TipoSuite}' por {numeroDias} dias.");
                    hospedes.Clear();

                }




            }
            break;
        case "4":
            Console.WriteLine("Quantidade de hóspedes por reserva:");
            foreach (var reserva in reservas)
            {
                Console.WriteLine($"Reserva para a suíte '{reserva.suite.TipoSuite}': {reserva.Hospedes.Count} hóspedes.");
            }

            break;
        case "5":
            Console.WriteLine("Selecione uma reserva para calcular o valor da diária:");
            for (int i = 0; i < reservas.Count; i++)
            {
                Console.WriteLine($"{i + 1} - Suíte: {reservas[i].suite.TipoSuite}, Dias Reservados: {reservas[i].DiasReservados}");
            }

            int reservaIndex = int.Parse(Console.ReadLine()) - 1;

            if (reservaIndex < 0 || reservaIndex >= reservas.Count)
            {
                Console.WriteLine("Índice de reserva inválido.");
                break;
            }

            Reserva reservaSelecionada = reservas[reservaIndex];
            decimal valorDiariaCalculado = reservaSelecionada.calcularValorDiaria();
            Console.WriteLine($"Valor da diária para a reserva na suíte '{reservaSelecionada.suite.TipoSuite}': {valorDiariaCalculado:C}");
            break;
        case "6":
            menu = false;
            Console.WriteLine("Saindo do sistema. Até logo!");

            string suitesSerializada = JsonConvert.SerializeObject(suites, Formatting.Indented);
            File.WriteAllText("Arquivos/suites.json", suitesSerializada);

            string reservasSerializadas = JsonConvert.SerializeObject(reservas, Formatting.Indented);
            File.WriteAllText("Arquivos/reservas.json", reservasSerializadas);


            break;
        default:
            Console.WriteLine("Opção inválida. Tente novamente.");
            break;
    }

    Console.WriteLine();
}
