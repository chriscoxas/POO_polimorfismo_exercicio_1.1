class Funcionario
{
    public string Nome { get; set; }
    public double Salario { get; set; }

    public virtual void CalcularSalarioFinal()
    {
        Console.Write($" Nome: {Nome}\n Salário: {Salario}\n ");
    }
    
}