class Alimento : Produtos
{
    public double DataValidade;

    public override void MostrarEstoque()
    {
        DataValidade = 12.03;
        base.MostrarEstoque();
        Console.WriteLine($" Data de validade: {DataValidade}\n");
        //Console.WriteLine($"Nome: {Nome}\n Preço: {Preco}\n Quantidade: {Quantidade}\n Data de validade: {DataValidade}\n");
    }
}