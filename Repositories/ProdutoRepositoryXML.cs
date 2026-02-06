using Aula02.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Aula02.Repositories
{
    public class ProdutoRepositoryXML
    {
        public void Exportar(Produto produto)
        {
            var xml = new XmlSerializer(produto.GetType());

            string path = $@"C:\Users\USER\Desktop\CursoDotNet\COTI.Informatica\Aula02\Produto_{produto.Id}.xml";
          
            using (var streamWriter = new StreamWriter(path))
            {
                xml.Serialize(streamWriter, produto);
            }
        }
    }
}
