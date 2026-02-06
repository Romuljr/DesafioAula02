using Aula02.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula02.Repositories
{
    public class ProdutoRepositoryJSON
    {      
        public void Exportar(Produto produto)
        {
            string path = $@"C:\Users\USER\Desktop\CursoDotNet\COTI.Informatica\Aula02\Produto_{produto.Id}.json";

            var json = JsonConvert.SerializeObject(produto, Formatting.Indented);

            using (var streamWriter = new StreamWriter(path))
            {
                Console.WriteLine(json);
            }
        }
    }
}
