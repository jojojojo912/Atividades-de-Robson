using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("EXERCÍCIO 1: GEOMETRIA E EXPRESSÃO");
        Console.WriteLine("Digite x1 e y1:");
        double x1 = double.Parse(Console.ReadLine());
        double y1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite x2 e y2:");
        double x2 = double.Parse(Console.ReadLine());
        double y2 = double.Parse(Console.ReadLine());

        double distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
        Console.WriteLine($"Distância: {distancia:F2}");

        Console.WriteLine("EXERCÍCIO 2 A, B e C: ");
        Console.Write("Digite A, B e C para a expressão D: ");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());

        double d = (Math.Pow(a + b, 2) + Math.Pow(b + c, 2)) / 2;
        Console.WriteLine($"Resultado D: {d}");

        Console.WriteLine(" EXERCÍCIO 3: PESO IDEAL ");
        Console.Write("Digite sua altura (ex: 1.75): ");
        double h = double.Parse(Console.ReadLine());
        Console.Write("Digite seu sexo (M/F): ");
        char sexo = char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine();

        double pesoIdeal = (sexo == 'M') ? (72.7 * h) - 58 : (62.1 * h) - 44.7;
        
        if (sexo == 'M' || sexo == 'F')
            Console.WriteLine($"Peso ideal: {pesoIdeal:F2} kg");
        else
            Console.WriteLine("Sexo inválido.");

        Console.WriteLine("EXERCÍCIO 4: SÉRIE S");
        double s = 0;
        double numerador = 1;
        for (int denominador = 1; denominador <= 50; denominador++)
        {
            s += numerador / denominador;
            numerador += 2;
        }
        Console.WriteLine($"O valor da série S é: {s:F4}");

        Console.WriteLine("EXERCÍCIO 5: SALÁRIO E HORAS EXTRAS");
        const int horasRegularesMensais = 160;
        Console.Write("Horas trabalhadas: ");
        double horasTrab = double.Parse(Console.ReadLine());
        Console.Write("Valor da hora: ");
        double vHora = double.Parse(Console.ReadLine());

        double salarioFinal = (horasTrab > horasRegularesMensais) 
            ? (horasRegularesMensais * vHora) + ((horasTrab - horasRegularesMensais) * vHora * 1.5)
            : horasTrab * vHora;

        Console.WriteLine($"Salário total: R$ {salarioFinal:F2}");

        Console.WriteLine("EXERCÍCIO 6: REAJUSTE DE PRODUTO");
        Console.Write("Venda média mensal: ");
        int vMedia = int.Parse(Console.ReadLine());
        Console.Write("Preço atual: ");
        double pAtual = double.Parse(Console.ReadLine());

        double pNovo = pAtual;
        if (vMedia < 500 && pAtual < 30.00) pNovo = pAtual * 1.10;
        else if (vMedia >= 500 && pAtual >= 30.00) pNovo = pAtual * 0.80;

        Console.WriteLine($"Novo preço: R$ {pNovo:F2}");

        Console.WriteLine("\nTodos as atividades finalizadas Robson. Pressione qualquer tecla para sair, aproveite o carnaval!");
        Console.ReadKey();
    }
}