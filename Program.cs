class Program
{
    static void Main(string[] args)
    {
        Pessoas obj = new Pessoas();
        obj.Nome = "Fernando";
        obj.Salario = 1000;
        obj.CalcularSalarioFinal(300);
        obj.MostrarDados();
        
    }
} 