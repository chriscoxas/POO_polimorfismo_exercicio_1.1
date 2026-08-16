class Vendedor : Funcionario
{
    public double Comissao = 50;

    public override void CalcularSalarioFinal()
    {
       base.CalcularSalarioFinal();
       Salario += Comissao;
       Console.WriteLine($"Salário c/ bônus funcinário: {Salario}\n");
       
      
    }

}