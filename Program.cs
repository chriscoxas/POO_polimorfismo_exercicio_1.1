class Program
{
    static void Main(string[] args)
    {
        Produtos obj = new Pessoas();
        obj.Nome = "Notebook";
        obj.Preco = 2500;
        obj.Quantidade = 10;
        obj.MostrarEstoque();
        
        Produtos obj2 = new  Alimento();
        obj2.Nome = "Arroz";
        obj2.Preco = 10;
        obj2.Quantidade = 15;
        obj2.MostrarEstoque();
    }
}