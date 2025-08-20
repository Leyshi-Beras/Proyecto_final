using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Capa_entidad;
using Capa_datos;

namespace Capa_negocio
{
    public class N_edificio
    {
        C_edificio objedificio = new C_edificio();

        public List<E_edificio> Lista_Administrador()
        {
            return objedificio.Lista_administrador();
        }

        public List<E_edificio> Lista_Estudiante()
        {
            return objedificio.Lista_estudiante();
        }

        public List<E_edificio> Lista_Visitante()
        {
            return objedificio.Lista_visitante();
        }

        public List<E_edificio> Lista_Edit()
        {
            return objedificio.Lista_edit();
        }

        public void Isert_Admin(E_edificio edificio)
        {
            objedificio.Insertar_admin(edificio);
        }

        public void Isert_Estudiante(E_edificio edificio)
        {
            objedificio.Insertar_estudiante(edificio);
        }

        public void Isert_Visitante(E_edificio edificio)
        {
            objedificio.Insertar_visitante(edificio);
        }

        public void Isert_Edit(E_edificio edificio)
        {
            objedificio.Insertar_edit(edificio);
        }

        public List<string> Edificios { get; set; } = new List<string>();

        public List<string> E1 { get; set; } = new List<string>();
        public List<string> E2 { get; set; } = new List<string>();
        public List<string> E3 { get; set; } = new List<string>();
        public List<string> E4 { get; set; } = new List<string>();
    }
}
