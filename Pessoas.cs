class Pessoas : Produtos
{
    public double garantia;

    public override void MostrarEstoque()
    {
        garantia += 5;
        base.MostrarEstoque();
        Console.WriteLine($" Garantia {garantia}\n");
        //Console.WriteLine($"Nome: {Nome}\n Preço: {Preco}\n Quantidade: {Quantidade}\n Garantia: {garantia}\n");
        
    }
}



