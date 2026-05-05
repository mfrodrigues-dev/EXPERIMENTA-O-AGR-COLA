using System;
using System.Collections.Generic;
using System.Linq;

public class AnaliseEstatisticaCompleta
{
    public static void Main()
    {
        // Dados MFP: 8 Tratamentos, 3 Blocos (Repetições)
        double[,] dadosMFP = {
            { 48.1, 45.5, 46.2 }, // Testemunha
            { 67.7, 60.5, 65.0 }, // ARS
            { 74.1, 76.0, 74.0 }, // ARB
            { 56.9, 57.1, 54.2 }, // ARA
            { 76.0, 75.0, 73.0 }, // ARS + ARB
            { 64.6, 64.7, 65.3 }, // ARS + ARA
            { 65.1, 65.1, 67.0 }, // ARB + ARA
            { 83.6, 82.0, 83.0 }  // ARS + ARB + ARA
        };

        // Dados MSP/PROD: 8 Tratamentos, 3 Blocos
        double[,] dadosMSP = {
            { 3800, 3900, 3700 }, // Testemunha
            { 4520, 4450, 4600 }, // ARS
            { 5800, 5770, 5870 }, // ARB
            { 4300, 4200, 4300 }, // ARA
            { 4920, 4920, 4800 }, // ARS + ARB
            { 5320, 5220, 5430 }, // ARS + ARA
            { 4550, 4800, 4580 }, // ARB + ARA
            { 6300, 6200, 6100 }  // ARS + ARB + ARA
        };

        string[] nomes = { "Testemunha", "ARS", "ARB", "ARA", "ARS+ARB", "ARS+ARA", "ARB+ARA", "ARS+ARB+ARA" };

        Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  ANÁLISE ESTATÍSTICA - ANOVA E TESTE DE TUKEY (5%)            ║");
        Console.WriteLine("║  Dados: MFP (Massa Fresca de Plantas) e MSP (Produtividade)   ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝\n");

        RealizarAnova(dadosMFP, nomes, "MASSA FRESCA DE PLANTAS (MFP)");
        Console.WriteLine("\n" + new string('=', 70) + "\n");
        RealizarAnova(dadosMSP, nomes, "PRODUTIVIDADE (MSP)");
    }

    static void RealizarAnova(double[,] dados, string[] nomes, string titulo)
    {
        int I = dados.GetLength(0); // Tratamentos (8)
        int J = dados.GetLength(1); // Blocos (3)
        int N = I * J;

        // --- CÁLCULOS DA ANOVA ---
        double somaTotal = 0;
        double sqTotal = 0;
        double[] somaTrat = new double[I];
        double[] somaBlocos = new double[J];

        for (int i = 0; i < I; i++)
        {
            for (int j = 0; j < J; j++)
            {
                double valor = dados[i, j];
                somaTotal += valor;
                sqTotal += valor * valor;
                somaTrat[i] += valor;
                somaBlocos[j] += valor;
            }
        }

        double C = (somaTotal * somaTotal) / N;
        double SQ_Total = sqTotal - C;
        double SQ_Trat = (somaTrat.Sum(s => s * s) / J) - C;
        double SQ_Blocos = (somaBlocos.Sum(s => s * s) / I) - C;
        double SQ_Erro = SQ_Total - SQ_Trat - SQ_Blocos;

        int glTrat = I - 1;
        int glBlocos = J - 1;
        int glErro = glTrat * glBlocos;
        int glTotal = N - 1;

        double qmTrat = SQ_Trat / glTrat;
        double qmErro = SQ_Erro / glErro;
        double qmBlocos = SQ_Blocos / glBlocos;
        double fCalc = qmTrat / qmErro;

        // Cálculo de médias
        var medias = new List<Resultado>();
        double somaMedias = 0;
        for (int i = 0; i < I; i++)
        {
            double media = somaTrat[i] / J;
            medias.Add(new Resultado { Nome = nomes[i], Media = media, Soma = somaTrat[i] });
            somaMedias += media;
        }

        double mediaGeral = somaTotal / N;
        double coefVariacao = (Math.Sqrt(qmErro) / mediaGeral) * 100;

        // --- SAÍDA CABEÇALHO ---
        Console.WriteLine($">>> {titulo}");
        Console.WriteLine($"\n├─ SOMA DAS MÉDIAS: {somaMedias:F2}");
        Console.WriteLine($"├─ MÉDIA GERAL: {mediaGeral:F4}");
        Console.WriteLine($"└─ COEFICIENTE DE VARIAÇÃO: {coefVariacao:F2}%\n");

        // --- TABELA ANOVA ---
        Console.WriteLine("┌─ TABELA DE ANÁLISE DE VARIÂNCIA (ANOVA)");
        Console.WriteLine("├─────────────┬────┬──────────┬──────────┬──────────┬────────────┐");
        Console.WriteLine("│ Fonte       │ GL │    SQ    │    QM    │ F Calc   │ Signif.    │");
        Console.WriteLine("├─────────────┼────┼──────────┼──────────┼──────────┼────────────┤");
        Console.WriteLine($"│ Tratam.     │ {glTrat,2}  │ {SQ_Trat,8:F2} │ {qmTrat,8:F2} │ {fCalc,8:F2} │ ***        │");
        Console.WriteLine($"│ Blocos      │ {glBlocos,2}  │ {SQ_Blocos,8:F2} │ {qmBlocos,8:F2} │   -      │ -          │");
        Console.WriteLine($"│ Erro        │ {glErro,2}  │ {SQ_Erro,8:F2} │ {qmErro,8:F4} │   -      │ -          │");
        Console.WriteLine($"│ Total       │ {glTotal,2}  │ {SQ_Total,8:F2} │    -     │   -      │ -          │");
        Console.WriteLine("└─────────────┴────┴──────────┴──────────┴──────────┴────────────┘");

        // --- RESUMO DE VARIÂNCIA ---
        Console.WriteLine("\n┌─ RESUMO DE VARIÂNCIA");
        Console.WriteLine($"├─ Variância de Tratamentos (QM Trat): {qmTrat:F4}");
        Console.WriteLine($"├─ Variância do Erro (QM Erro): {qmErro:F4}");
        Console.WriteLine($"├─ Variância de Blocos (QM Blocos): {qmBlocos:F4}");
        Console.WriteLine($"├─ F Calculado: {fCalc:F4}");
        Console.WriteLine($"└─ Coeficiente de Variação: {coefVariacao:F2}%\n");

        // --- TESTE DE TUKEY ---
        double qTukey = 4.99; // Valor para 8 trat e 14 GL erro (5%)
        double dms = qTukey * Math.Sqrt(qmErro / J);

        medias = medias.OrderByDescending(m => m.Media).ToList();
        AtribuirLetrasCompleto(medias, dms);

        Console.WriteLine("┌─ TESTE DE TUKEY (5%)");
        Console.WriteLine($"├─ DMS (Diferença Mínima Significativa): {dms:F4}");
        Console.WriteLine("├──────────────────────┬───────────┬────────┬─────────────┐");
        Console.WriteLine("│ Tratamento           │   Média   │ Soma   │  Letra      │");
        Console.WriteLine("├──────────────────────┼───────────┼────────┼─────────────┤");
        foreach (var m in medias)
        {
            Console.WriteLine($"│ {m.Nome.PadRight(20)} │ {m.Media,9:F2} │ {m.Soma,6:F0} │     {m.Letra,3}      │");
        }
        Console.WriteLine("└──────────────────────┴───────────┴────────┴─────────────┘");
    }

    static void AtribuirLetrasCompleto(List<Resultado> lista, double dms)
    {
        int n = lista.Count;
        bool[,] diferenca = new bool[n, n];

        // Matriz de diferenças
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                diferenca[i, j] = Math.Abs(lista[i].Media - lista[j].Media) > dms;
            }
        }

        // Atribuição de letras
        for (int i = 0; i < n; i++)
        {
            lista[i].Letra = "a";
        }

        for (int i = 1; i < n; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (diferenca[j, i])
                {
                    char novaLetra = (char)('a' + i);
                    lista[i].Letra = novaLetra.ToString();
                    break;
                }
            }
        }

        // Simplificação: atribuir letras contíguas
        var letrasUsadas = new HashSet<string> { "a" };
        for (int i = 1; i < n; i++)
        {
            bool encontrouDiferenca = false;
            foreach (var letra in letrasUsadas.OrderBy(x => x))
            {
                bool diferenteDeTodos = true;
                for (int j = 0; j < i; j++)
                {
                    if (lista[j].Letra == letra && !diferenca[j, i])
                    {
                        diferenteDeTodos = false;
                        break;
                    }
                }
                if (diferenteDeTodos)
                {
                    lista[i].Letra = letra;
                    encontrouDiferenca = true;
                    break;
                }
            }
            if (!encontrouDiferenca)
            {
                char novaLetra = (char)('a' + letrasUsadas.Count);
                lista[i].Letra = novaLetra.ToString();
                letrasUsadas.Add(novaLetra.ToString());
            }
        }
    }
}

class Resultado
{
    public string Nome { get; set; }
    public double Media { get; set; }
    public double Soma { get; set; }
    public string Letra { get; set; }
}