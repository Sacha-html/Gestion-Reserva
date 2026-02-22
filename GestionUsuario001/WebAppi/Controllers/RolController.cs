using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using WebAppi.Models;

namespace WebAppi.Controllers
{
    public class RolController : ApiController
    {
        // GET: api/Rol
        public DataTable Get()
        {
            Rol oRol = new Rol();
            return oRol.ListarTdos();
        }

        // GET: api/Rol/5
        public string Get(int id)
        {
            return "value";
        }

        // POST: api/Rol
        public void Post([FromBody]Rol value)
        {
            Rol oRol = new Rol();
            oRol.Nombre = value.Nombre;

            oRol.Guardar();

        }

        // PUT: api/Rol/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Rol/5
        public void Delete(int id)
        {
        }
    }
}
