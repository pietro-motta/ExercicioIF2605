/*Crie um sistema automático para controlar
 * a catraca do laboratório de TI com base no
 * número de chamada do aluno.*/

/*Declare duas variáveis: uma para o nome e outra para o número de chamada. 
 * (Dica: string para texto, int para número inteiro).*/


string nome;
int nChamada;

/*Peça ao usuário para digitar o seu Nome Completo. (Dica: use Console.ReadLine()).*/
Console.WriteLine("digite seu nome completo");
nome = Console.ReadLine();

/*Peça ao usuário para digitar o seu Número de Chamada. (Dica: lembre - se de converter
 * o texto para inteiro usando int.Parse() ou Convert.ToInt32()).*/

Console.WriteLine("Digite seu número da chamada:");
nChamada = int.Parse(Console.ReadLine());

if (nChamada  % 2 == 0)
{
    Console.WriteLine(nome + " acesso liberado as Terças e Quintas");
}
else
{
    Console.WriteLine(nome + "acesso liberado as Segundas e Quintas");

}