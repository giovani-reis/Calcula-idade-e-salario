namespace QuartoProj
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Pessoa> pessoas = new List<Pessoa>();
            Pessoa p;

            Console.WriteLine("CALCULA IDADE E VERIFICA O MAIS VELHO\n\n");

            for (int i = 0; i < 2; i++)
            {
                p = new Pessoa();
                Console.Write("Escreva o nome: ");
                p.Nome = Console.ReadLine();
                Console.Write("Escreva a idade: ");
                p.Idade = int.Parse(Console.ReadLine());

                pessoas.Add(p);

            }

            if (pessoas[0].Idade > pessoas[1].Idade)
            {
                Console.WriteLine($"Pessoa mais velha: {pessoas[0].Nome}");
            }
            else
            {
                Console.WriteLine($"Pessoa mais velha: {pessoas[1].Nome}");
            }
            Console.ReadKey();


            //SEÇÃO 2
            Funcionario f1, f2;
            f1 = new Funcionario();           
            f2 = new Funcionario();

            Console.Clear();
            Console.WriteLine("CALCULA SALÁRIO E VERIFICA O MÉDIO\n\n");


            Console.Write("Escreva o nome: ");
            f1.nome = Console.ReadLine();
            Console.Write("Escreva o salário: ");
            f1.salario = decimal.Parse(Console.ReadLine());

            Console.Write("Escreva o nome: ");
            f2.nome = Console.ReadLine();
            Console.Write("Escreva o salário: ");
            f2.salario = decimal.Parse(Console.ReadLine());

            decimal media = (f1.salario + f2.salario)/2;

            Console.WriteLine($"Salário médio {media:F2}");
        }
    }
}