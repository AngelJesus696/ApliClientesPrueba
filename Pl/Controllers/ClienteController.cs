using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;

namespace Pl.Controllers
{
    public class ClienteController : ApiController
    {
        public ML.Result GetAll()
        {
            ML.Result result = BL.Cliente.GetAll();

            return result;
        }
        public ML.Result GetById(int IdCliente)
        {
            ML.Result result = BL.Cliente.GetById(IdCliente);

            return result;
        }
        public ML.Result Delete(int IdCliente)
        {
            ML.Result result = BL.Cliente.Delete(IdCliente);

            return result;
        }
        public ML.Result Add([FromBody]ML.Cliente cliente)
        {
            ML.Result result = BL.Cliente.Add(cliente);

            return result;
        }
        public ML.Result Update(int idCLiente, [FromBody]ML.Cliente cliente)
        {
            cliente.IdCliente = idCLiente;
            ML.Result result = BL.Cliente.Update(cliente);

            return result;
        }

        
    }
}
