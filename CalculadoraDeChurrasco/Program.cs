
// Calculadora de Churrasco

Console.Write("Digite a quantidade de convidados: ");
int convidados = int.Parse(Console.ReadLine());

// Consumo por pessoa

double carnePorPessoaKg = 0.5;
int cervejaPorPessoa = 6;

// Preços
double precoCarneKg = 35.0;
double precoCerveja = 2.49;

// Quantidade totais
double totalCarneKg = convidados * carnePorPessoaKg;
int totalCerveja =  convidados * cervejaPorPessoa;

// Custos
double custoCarne = totalCarneKg * precoCarneKg;
double custoCerveja = totalCerveja * precoCerveja;
double totalBruto = custoCarne + custoCerveja;

// Desconto

double desconto = 0;

if (totalBruto > 500 && totalBruto <= 1000)
{
    desconto = 0.5;
}
else if (totalBruto > 1000)
{
    desconto = 0.10;
}

double valorFinal = totalBruto - (totalBruto * desconto);


// Saídas
Console.WriteLine($"\nQuantidade de carne: {totalCarneKg:F2} Kg");
Console.WriteLine($"Quantidade de cervejas: {totalCerveja} latas");
Console.WriteLine($"Valor bruto: R$ {totalBruto:F2}");
Console.WriteLine($"Desconto aplicado: {desconto * 100}%");
Console.WriteLine($"Valor final: R$ {valorFinal:F2}");