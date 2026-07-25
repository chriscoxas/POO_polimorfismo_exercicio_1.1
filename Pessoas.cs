class Pessoas : Produtos
{
        public int Bonus;

    public void CalcularSalarioFinal( int bonus)
    {
        Bonus = bonus;
        Salario += Bonus;
    }
}
