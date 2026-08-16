class Program
{
    static void Main(string[] args)
    {
        Funcionario obj = new gerente();
        obj.Nome = "Osvaldo";
        obj.Salario = 2100;
        obj.CalcularSalarioFinal();
        Console.WriteLine("-------------------------");
        Funcionario obj2 = new Vendedor();
        obj2.Nome = "Cláudio";
        obj2.Salario = 1621;
        obj2.CalcularSalarioFinal();
    }
   
    
}