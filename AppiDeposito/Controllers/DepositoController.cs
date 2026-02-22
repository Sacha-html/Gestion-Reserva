using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AppiDeposito.Models;
using System.Data;

namespace AppiDeposito.Controllers
{
    public class DepositoController : ApiController
    {
        // GET: api/Deposito
        public DataTable Get()
        {
           Desposito oDeposito = new Desposito();
            return oDeposito.ListarTdos();
        
        }

        // GET: api/Deposito/5
        public DataTable Get(int id)
        {
            Desposito oDeposito = new Desposito();
            oDeposito.Id = id;

            return oDeposito.ListarporID();
        }

        // POST: api/Deposito
        public IHttpActionResult Post([FromBody]Desposito value)
        {
            Desposito oDeposito = new Desposito();
            oDeposito.Nombre = value.Nombre;
            oDeposito.Guardar();
            return Ok("Seguardo Correctamente");
        }

        // PUT: api/Deposito/5
        public void Put(int id, [FromBody]Desposito value)
        {
            Desposito oDeposito = new Desposito();
            oDeposito.Nombre = value.Nombre;

            oDeposito.Id = id;

            oDeposito.Editar();

        }

        // DELETE: api/Deposito/5
        public void Delete(int id)
        {
            Desposito oDeposito = new Desposito();
            oDeposito.Id = id;

            oDeposito.Eliminar();

        }
    }
}
