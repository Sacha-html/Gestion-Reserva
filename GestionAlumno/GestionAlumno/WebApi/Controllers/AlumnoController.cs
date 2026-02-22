using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using System.Data;
using WebApi.Models;

namespace WebApi.Controllers
{
    public class AlumnoController : ApiController
    {
        // GET: api/Alumno
        public DataTable Get()
        {
            Alumno oAlumno = new Alumno();

            return  oAlumno.ListarTodos();
           
        }

        // GET: api/Alumno/5
        public DataTable Get(int id)
        {
            Alumno oAlumno = new Alumno();
            oAlumno.AlumnoId = id;

            return oAlumno.ListarPorId();
        }

        // POST: api/Alumno
        public void Post([FromBody] Alumno value)
        {

            Alumno oAlumno = new Alumno();

            oAlumno.Nombre = value.Nombre;
            oAlumno.Apellido = value.Apellido;
            
            oAlumno.Guardar();


        }

        // PUT: api/Alumno/5
        public void Put(int id, [FromBody] Alumno value)
        {

            Alumno oAlumno = new Alumno();

            oAlumno.AlumnoId = id;
            oAlumno.Nombre = value.Nombre;
            oAlumno.Apellido = value.Apellido;

            oAlumno.Editar();


        }

        // DELETE: api/Alumno/5
        public void Delete(int id)
        {

            Alumno oAlumno = new Alumno();
            oAlumno.AlumnoId = id;

            oAlumno.Eliminar();

        }
    }
}
