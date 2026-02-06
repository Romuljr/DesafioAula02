using Aula02.Entities;
using Aula02.Repositories;
using Aula02.Inputs;

namespace Aula02;

public class Program
{
    static void Main()
    {
        var produto = new Produto();

        Console.WriteLine(" ~ EXPORTAR PRODUTO ~");

        try
        {
            produto.Id = Guid.NewGuid();
            produto.Nome = ProdutoInput.LerNome();
            produto.Quantidade = ProdutoInput.LerQuantidade();
            produto.Preco = ProdutoInput.LerPreco();

            Console.Write("Informe o tipo de arquivo que você deseja gerar (xml/json): ");
            var opcao = Console.ReadLine();

            if(opcao.Equals("json", StringComparison.OrdinalIgnoreCase))
            {
                var produtoRepositoryJSON = new ProdutoRepositoryJSON();
                produtoRepositoryJSON.Exportar(produto);

                Console.WriteLine("\nArquivo JSON gerado com sucesso.");
            }
            else if(opcao.Equals("xml", StringComparison.OrdinalIgnoreCase))
            {
                var produtoRepositoryXML = new ProdutoRepositoryXML();
                produtoRepositoryXML.Exportar(produto);

                Console.WriteLine("\nArquivo XML gerado com sucesso.");
            }

                
        }
        catch (Exception e)
        {
            Console.WriteLine($"\nOcorreu um erro: {e}\"");
        }
    }
}