using System;

// O array nossosAnimais armazenará as seguintes informações:
string especieAnimal = "";
string idAnimal = "";
string idadeAnimal = "";
string descricaoFisicaAnimal = "";
string descricaoPersonalidadeAnimal = "";
string apelidoAnimal = "";

// Variáveis para entrada de dados
int maxAnimais = 8;
string? resultadoLeitura;
string opcaoMenu = "";

// Array usado para armazenar dados em tempo de execução, não há dados persistidos
string[,] nossosAnimais = new string[maxAnimais, 6];

// Cria algumas entradas iniciais no array nossosAnimais
for (int i = 0; i < maxAnimais; i++)
{
    switch (i)
    {
        case 0:
            especieAnimal = "cachorro";
            idAnimal = "d1";
            idadeAnimal = "2";
            descricaoFisicaAnimal = "retriever dourado fêmea de tamanho médio, cor creme, pesando cerca de 29 kg. treinada para fazer necessidades fora.";
            descricaoPersonalidadeAnimal = "adora ter a barriga coçada e gosta de correr atrás do próprio rabo. dá muitos beijos.";
            apelidoAnimal = "lola";
            break;

        case 1:
            especieAnimal = "cachorro";
            idAnimal = "d2";
            idadeAnimal = "9";
            descricaoFisicaAnimal = "retriever dourado macho grande, cor marrom avermelhada, pesando cerca de 38 kg. treinado para fazer necessidades fora.";
            descricaoPersonalidadeAnimal = "adora ter as orelhas coçadas quando você o cumprimenta na porta, ou a qualquer momento! adora se inclinar e dar abraços de cachorro.";
            apelidoAnimal = "loki";
            break;

        case 2:
            especieAnimal = "gato";
            idAnimal = "c3";
            idadeAnimal = "1";
            descricaoFisicaAnimal = "fêmea pequena, branca, pesando cerca de 3,6 kg. treinada para usar a caixa de areia.";
            descricaoPersonalidadeAnimal = "amigável";
            apelidoAnimal = "puss";
            break;

        case 3:
            especieAnimal = "gato";
            idAnimal = "c4";
            idadeAnimal = "?";
            descricaoFisicaAnimal = "";
            descricaoPersonalidadeAnimal = "";
            apelidoAnimal = "";
            break;

        default:
            especieAnimal = "";
            idAnimal = "";
            idadeAnimal = "";
            descricaoFisicaAnimal = "";
            descricaoPersonalidadeAnimal = "";
            apelidoAnimal = "";
            break;
    }

    nossosAnimais[i, 0] = "ID #: " + idAnimal;
    nossosAnimais[i, 1] = "Espécie: " + especieAnimal;
    nossosAnimais[i, 2] = "Idade: " + idadeAnimal;
    nossosAnimais[i, 3] = "Apelido: " + apelidoAnimal;
    nossosAnimais[i, 4] = "Descrição física: " + descricaoFisicaAnimal;
    nossosAnimais[i, 5] = "Personalidade: " + descricaoPersonalidadeAnimal;
}

do
{
    // Exibe as opções do menu principal
    Console.Clear();

    Console.WriteLine("Bem-vindo ao aplicativo PetFriends. As opções do menu principal são:");
    Console.WriteLine(" 1. Listar todas as informações dos nossos animais");
    Console.WriteLine(" 2. Adicionar um novo amigo animal à lista");
    Console.WriteLine(" 3. Garantir que as idades e descrições físicas dos animais estejam completas");
    Console.WriteLine(" 4. Garantir que os apelidos e descrições de personalidade dos animais estejam completas");
    Console.WriteLine(" 5. Editar a idade de um animal");
    Console.WriteLine(" 6. Editar a descrição de personalidade de um animal");
    Console.WriteLine(" 7. Exibir todos os gatos com uma característica especificada");
    Console.WriteLine(" 8. Exibir todos os cachorros com uma característica especificada");
    Console.WriteLine(" 9. Exibir todos os cachorros");
    Console.WriteLine(" 10. Exibir todos os gatos");
    Console.WriteLine();
    Console.WriteLine("Digite o número da opção desejada (ou digite 'sair' para encerrar o programa)");

    resultadoLeitura = Console.ReadLine();
    if (resultadoLeitura != null)
    {
        opcaoMenu = resultadoLeitura.ToLower();
    }

    // Usa switch-case para processar a opção selecionada
    switch (opcaoMenu)
    {
        case "1":
            // Listar todas as informações dos nossos animais
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 0] != "ID #: ")
                {
                    Console.WriteLine();
                    for (int j = 0; j < 6; j++)
                    {
                        Console.WriteLine(nossosAnimais[i, j]);
                    }
                }
            }
            Console.WriteLine("\nPressione Enter para continuar");
            resultadoLeitura = Console.ReadLine();
            break;

        case "2":
            // Adicionar um novo amigo animal à lista
            string outroAnimal = "s";
            int totalAnimais = 0;
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 0] != "ID #: ")
                {
                    totalAnimais += 1;
                }
            }

            if (totalAnimais < maxAnimais)
            {
                Console.WriteLine($"Atualmente temos {totalAnimais} animais que precisam de um lar. Podemos cadastrar mais {(maxAnimais - totalAnimais)}.");
            }

            while (outroAnimal == "s" && totalAnimais < maxAnimais)
            {
                bool entradaValida = false;

                // Obter espécie (gato ou cachorro) - campo obrigatório
                do
                {
                    Console.WriteLine("\nDigite 'cachorro' ou 'gato' para iniciar um novo cadastro");
                    resultadoLeitura = Console.ReadLine();
                    if (resultadoLeitura != null)
                    {
                        especieAnimal = resultadoLeitura.ToLower();
                        entradaValida = (especieAnimal == "cachorro" || especieAnimal == "gato");
                    }
                } while (!entradaValida);

                // Gerar o ID do animal - exemplo: C1, C2, D3
                idAnimal = especieAnimal.Substring(0, 1) + (totalAnimais + 1).ToString();

                // Obter idade do animal. Pode ser ? no cadastro inicial.
                do
                {
                    int idadeTemp;
                    Console.WriteLine("Digite a idade do animal ou '?' se não souber");
                    resultadoLeitura = Console.ReadLine();
                    if (resultadoLeitura != null)
                    {
                        idadeAnimal = resultadoLeitura;
                        entradaValida = (idadeAnimal == "?") || int.TryParse(idadeAnimal, out idadeTemp);
                    }
                } while (!entradaValida);

                // Obter descrição física do animal - pode ficar em branco
                do
                {
                    Console.WriteLine("Digite uma descrição física do animal (tamanho, cor, sexo, peso, se é treinado)");
                    resultadoLeitura = Console.ReadLine();
                    if (resultadoLeitura != null)
                    {
                        descricaoFisicaAnimal = resultadoLeitura.ToLower();
                        if (descricaoFisicaAnimal == "")
                        {
                            descricaoFisicaAnimal = "a definir";
                        }
                        entradaValida = true;
                    }
                } while (!entradaValida);

                // Obter descrição de personalidade - pode ficar em branco
                do
                {
                    Console.WriteLine("Digite uma descrição da personalidade do animal (gostos, truques, nível de energia)");
                    resultadoLeitura = Console.ReadLine();
                    if (resultadoLeitura != null)
                    {
                        descricaoPersonalidadeAnimal = resultadoLeitura.ToLower();
                        if (descricaoPersonalidadeAnimal == "")
                        {
                            descricaoPersonalidadeAnimal = "a definir";
                        }
                        entradaValida = true;
                    }
                } while (!entradaValida);

                // Obter apelido do animal - pode ficar em branco
                do
                {
                    Console.WriteLine("Digite um apelido para o animal");
                    resultadoLeitura = Console.ReadLine();
                    if (resultadoLeitura != null)
                    {
                        apelidoAnimal = resultadoLeitura.ToLower();
                        if (apelidoAnimal == "")
                        {
                            apelidoAnimal = "a definir";
                        }
                        entradaValida = true;
                    }
                } while (!entradaValida);

                // Armazena as informações do animal no array
                nossosAnimais[totalAnimais, 0] = "ID #: " + idAnimal;
                nossosAnimais[totalAnimais, 1] = "Espécie: " + especieAnimal;
                nossosAnimais[totalAnimais, 2] = "Idade: " + idadeAnimal;
                nossosAnimais[totalAnimais, 3] = "Apelido: " + apelidoAnimal;
                nossosAnimais[totalAnimais, 4] = "Descrição física: " + descricaoFisicaAnimal;
                nossosAnimais[totalAnimais, 5] = "Personalidade: " + descricaoPersonalidadeAnimal;

                // Incrementa o contador
                totalAnimais = totalAnimais + 1;

                // Verifica limite
                if (totalAnimais < maxAnimais)
                {
                    // Outro animal?
                    Console.WriteLine("Deseja cadastrar outro animal? (s/n)");
                    do
                    {
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            outroAnimal = resultadoLeitura.ToLower();
                        }
                    } while (outroAnimal != "s" && outroAnimal != "n");
                }
            }

            if (totalAnimais >= maxAnimais)
            {
                Console.WriteLine("Atingimos o limite de animais que podemos gerenciar.");
                Console.WriteLine("Pressione Enter para continuar.");
                resultadoLeitura = Console.ReadLine();
            }

            break;

        case "3":
            // Garantir que as idades e descrições físicas estejam completas
            for (int i = 0; i < maxAnimais; i++)
            {
                bool entradaValida = false;
                if (nossosAnimais[i, 2] == "Idade: ?" && nossosAnimais[i, 0] != "ID #: ")
                {
                    do
                    {
                        Console.WriteLine($"Digite a idade para {nossosAnimais[i, 0]}");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            idadeAnimal = resultadoLeitura;
                            entradaValida = int.TryParse(idadeAnimal, out _);
                        }
                    } while (!entradaValida);
                    nossosAnimais[i, 2] = "Idade: " + idadeAnimal;
                }

                entradaValida = false;
                if (nossosAnimais[i, 4] == "Descrição física: " && nossosAnimais[i, 0] != "ID #: ")
                {
                    do
                    {
                        Console.WriteLine($"Digite uma descrição física para {nossosAnimais[i, 0]} (tamanho, cor, sexo, peso, se é treinado)");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            descricaoFisicaAnimal = resultadoLeitura.ToLower();
                            entradaValida = descricaoFisicaAnimal != "";
                        }
                    } while (!entradaValida);

                    nossosAnimais[i, 4] = "Descrição física: " + descricaoFisicaAnimal;
                }
            }
            Console.WriteLine("\nCampos de idade e descrição física estão completos para todos os animais. \nPressione Enter para continuar");
            resultadoLeitura = Console.ReadLine();

            break;

        case "4":
            // Garantir que apelidos e descrições de personalidade estejam completas
            for (int i = 0; i < maxAnimais; i++)
            {
                bool entradaValida = false;
                if (nossosAnimais[i, 3] == "Apelido: " && nossosAnimais[i, 0] != "ID #: ")
                {
                    do
                    {
                        Console.WriteLine($"Digite um apelido para {nossosAnimais[i, 0]}");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            apelidoAnimal = resultadoLeitura;
                            entradaValida = apelidoAnimal != "";
                        }
                    } while (!entradaValida);

                    nossosAnimais[i, 3] = "Apelido: " + apelidoAnimal;
                }

                entradaValida = false;
                if (nossosAnimais[i, 5] == "Personalidade: " && nossosAnimais[i, 0] != "ID #: ")
                {
                    do
                    {
                        Console.WriteLine($"Digite uma descrição de personalidade para {nossosAnimais[i, 0]} (gostos, truques, nível de energia)");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            descricaoPersonalidadeAnimal = resultadoLeitura.ToLower();
                            entradaValida = descricaoPersonalidadeAnimal != "";
                        }
                    } while (!entradaValida);

                    nossosAnimais[i, 5] = "Personalidade: " + descricaoPersonalidadeAnimal;
                }
            }
            Console.WriteLine("\nCampos de apelido e personalidade estão completos para todos os animais. \nPressione Enter para continuar");
            resultadoLeitura = Console.ReadLine();

            break;

        case "5":
            // Editar a idade de um animal
            Console.WriteLine("Digite o ID do animal que deseja editar a idade:");
            resultadoLeitura = Console.ReadLine();
            string idBusca = resultadoLeitura != null ? resultadoLeitura.ToLower() : "";
            bool encontrado = false;
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 0].ToLower().Contains(idBusca) && nossosAnimais[i, 0] != "ID #: ")
                {
                    encontrado = true;
                    bool entradaValida = false;
                    do
                    {
                        Console.WriteLine($"Digite a nova idade para {nossosAnimais[i, 3]} (apelido):");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            idadeAnimal = resultadoLeitura;
                            entradaValida = int.TryParse(idadeAnimal, out _);
                        }
                    } while (!entradaValida);
                    nossosAnimais[i, 2] = "Idade: " + idadeAnimal;
                    Console.WriteLine("Idade atualizada com sucesso!");
                    break;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("Animal não encontrado.");
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;

        case "6":
            // Editar a descrição de personalidade de um animal
            Console.WriteLine("Digite o ID do animal que deseja editar a personalidade:");
            resultadoLeitura = Console.ReadLine();
            idBusca = resultadoLeitura != null ? resultadoLeitura.ToLower() : "";
            encontrado = false;
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 0].ToLower().Contains(idBusca) && nossosAnimais[i, 0] != "ID #: ")
                {
                    encontrado = true;
                    bool entradaValida = false;
                    do
                    {
                        Console.WriteLine($"Digite a nova descrição de personalidade para {nossosAnimais[i, 3]} (apelido):");
                        resultadoLeitura = Console.ReadLine();
                        if (resultadoLeitura != null)
                        {
                            descricaoPersonalidadeAnimal = resultadoLeitura.ToLower();
                            entradaValida = descricaoPersonalidadeAnimal != "";
                        }
                    } while (!entradaValida);
                    nossosAnimais[i, 5] = "Personalidade: " + descricaoPersonalidadeAnimal;
                    Console.WriteLine("Personalidade atualizada com sucesso!");
                    break;
                }
            }
            if (!encontrado)
            {
                Console.WriteLine("Animal não encontrado.");
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;

        case "7":
            // Exibir todos os gatos com uma característica especificada
            Console.WriteLine("Digite uma característica para buscar nos gatos:");
            resultadoLeitura = Console.ReadLine();
            string caracteristica = resultadoLeitura != null ? resultadoLeitura.ToLower() : "";
            bool algumGato = false;
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 1].ToLower().Contains("gato") && nossosAnimais[i, 0] != "ID #: ")
                {
                    for (int j = 0; j < 6; j++)
                    {
                        if (nossosAnimais[i, j].ToLower().Contains(caracteristica))
                        {
                            Console.WriteLine();
                            for (int k = 0; k < 6; k++)
                            {
                                Console.WriteLine(nossosAnimais[i, k]);
                            }
                            algumGato = true;
                            break;
                        }
                    }
                }
            }
            if (!algumGato)
            {
                Console.WriteLine("Nenhum gato encontrado com essa característica.");
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;

        case "8":
            // Exibir todos os cachorros com uma característica especificada
            Console.WriteLine("Digite uma característica para buscar nos cachorros:");
            resultadoLeitura = Console.ReadLine();
            caracteristica = resultadoLeitura != null ? resultadoLeitura.ToLower() : "";
            bool algumCachorro = false;
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 1].ToLower().Contains("cachorro") && nossosAnimais[i, 0] != "ID #: ")
                {
                    for (int j = 0; j < 6; j++)
                    {
                        if (nossosAnimais[i, j].ToLower().Contains(caracteristica))
                        {
                            Console.WriteLine();
                            for (int k = 0; k < 6; k++)
                            {
                                Console.WriteLine(nossosAnimais[i, k]);
                            }
                            algumCachorro = true;
                            break;
                        }
                    }
                }
            }
            if (!algumCachorro)
            {
                Console.WriteLine("Nenhum cachorro encontrado com essa característica.");
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;
        case "9":
            // Exibir todos os cachorros
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 1].ToLower().Contains("cachorro") && nossosAnimais[i, 0] != "ID #: ")
                {
                    Console.WriteLine();
                    for (int j = 0; j < 6; j++)
                    {
                        Console.WriteLine(nossosAnimais[i, j]);
                    }
                }
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;
        case "10":
            //Exibir todos os gatos
            for (int i = 0; i < maxAnimais; i++)
            {
                if (nossosAnimais[i, 1].ToLower().Contains("gato") && nossosAnimais[i, 0] != "ID #: ")
                {
                    Console.WriteLine();
                    for (int j = 0; j < 6; j++)
                    {
                        Console.WriteLine(nossosAnimais[i, j]);
                    }
                }
            }
            Console.WriteLine("Pressione Enter para continuar.");
            resultadoLeitura = Console.ReadLine();
            break;

        default:
            break;
    }

} while (opcaoMenu != "sair");
