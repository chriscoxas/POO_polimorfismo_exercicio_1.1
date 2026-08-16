class Produtos
{
    public string Nome { get ;  set;}   
    public double Preco{get;  set;}
    public int Quantidade{get; set;}

    public void AdicionarEstoque(int quantidade)
    {
        Quantidade += quantidade;
    }

    public void RetirarEstoque(int quantidade)
    {
        Quantidade -= quantidade;
    }

    public virtual void MostrarEstoque()
    {   
        Console.WriteLine($" Nome: {Nome}\n Quantidade: {Preco}\n Preço: {Quantidade} ");
        
    }

}