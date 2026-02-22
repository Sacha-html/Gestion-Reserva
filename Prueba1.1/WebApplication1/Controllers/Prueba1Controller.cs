using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using System.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class Prueba1Controller : ApiController
    {
        // GET: api/Prueba1
        public DataTable Get()
        {
            Prueba oPrueba = new Prueba();
            return oPrueba.ListarTdos();
        }

        // GET: api/Prueba1/5
        public DataTable Get(int id)
        {
            Prueba oPrueba = new Prueba();
            oPrueba.Id = id;
            return oPrueba.ListarporID();
        }

        // POST: api/Prueba1
        public void Post([FromBody]Prueba value )
        {

            Prueba oPrueba = new Prueba();
            oPrueba.Nombre = value.Nombre;
            oPrueba.Apellido = value.Apellido;
            oPrueba.Calificacion = value.Calificacion;

            oPrueba.Guardar();


        }

        // PUT: api/Prueba1/5
        public void Put(int id, [FromBody] Prueba value)
        {
            Prueba oPrueba = new Prueba();
            oPrueba.Nombre = value.Nombre;
            oPrueba.Apellido = value.Apellido;
            oPrueba.Calificacion = value.Calificacion;

            oPrueba.Id = id;

            oPrueba.Editar();



        }

        // DELETE: api/Prueba1/5
        public void Delete(int id)
        {
            Prueba oPrueba = new Prueba();
            oPrueba.Id = id;
            oPrueba.Eliminar();


        }
    }
}
