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
    public class UsuarioController : ApiController
    {
        // GET: api/Usuario
        public DataTable Get()
        {
           Usuario oUsuario = new Usuario();

           return oUsuario.ListarTdos();

        }

        // GET: api/Usuario/5
        public DataTable Get(int id)
        {
            Usuario oUsuario = new Usuario();
            oUsuario.Id = id;

            return oUsuario.ListarporID();
        }

        // POST: api/Usuario
        public void Post([FromBody]Usuario value)
        {
            Usuario oUsuario = new Usuario();
            oUsuario.Nick = value.Nick;
            oUsuario.Password = value.Password;
            oUsuario.Email = value.Email;

            oUsuario.Guardar();


        }

        // PUT: api/Usuario/5
        public void Put(int id, [FromBody]Usuario value)
        {
            Usuario oUsuario = new Usuario();
            oUsuario.Nick = value.Nick;
            oUsuario.Password = value.Password;
            oUsuario.Email = value.Email;
            oUsuario.Id = id;

            oUsuario.Editar();

        }

        // DELETE: api/Usuario/5
        public void Delete(int id)
        {
            Usuario oUsuario = new Usuario();
            oUsuario.Id = id;

            oUsuario.Eliminar();



        }
    }
}
