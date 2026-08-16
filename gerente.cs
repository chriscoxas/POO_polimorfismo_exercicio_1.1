class gerente : Funcionario
{
    public double Bonus = 200;

    public override void CalcularSalarioFinal()
    {
        base.CalcularSalarioFinal();
        Salario += Bonus;
        Console.WriteLine($"Salário c/ Bônus Gerente: {Salario}");
    }
}
 


