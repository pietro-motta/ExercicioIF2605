string nome;
int mes;
double dinheiro, valor1, valor2;

Console.WriteLine("Digite o seu nome completo: ");
nome = Console.ReadLine();

Console.WriteLine("Digite o número do seu mês de nascimento: ");
mes = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor da compra  ");
dinheiro = double.Parse(Console.ReadLine());

valor1 = dinheiro - (dinheiro * 0.05);
valor2 = dinheiro - (dinheiro * 0.10);

if (mes <= 6)
{
    Console.WriteLine(nome + "o desconto será de 10% = " + valor2);
}
else
{
    Console.WriteLine(nome + "o desconto será de 5% =" + valor2);
}