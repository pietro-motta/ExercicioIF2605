string nome;
int dia, mes, secret, palpite;
Console.WriteLine("Digite o seu nome completo:");
nome = Console.ReadLine();

Console.WriteLine("Digite o seu ames de nascimento:");
mes = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o seu dia de nascimento:");
dia = int.Parse(Console.ReadLine());

secret = dia * mes;

Console.WriteLine("Tente um palpite dee um número da sorte:");
palpite = int.Parse(Console.ReadLine());

if (palpite == secret)
{
    Console.WriteLine("Incrível" + nome + "! você acertou");
}

else
{
    Console.WriteLine("Que pena," + nome + "! o número correto era" + secret);
}
