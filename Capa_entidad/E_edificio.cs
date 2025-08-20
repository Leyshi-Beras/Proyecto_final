using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa_entidad
{
    public class E_edificio
    {
        /*   Administrador   */
        private int Id_admin;
        private string Nombre;
        private string Apellido;
        private string Fecha_nacimiento;
        private string Codigo;
        private string Correo;
        private string Contraseña;

        /*   Estudiante   */
        private int Id_est;
        private string Nombre_est;
        private string Apellido_est;
        private string Fecha_nacimiento_est;
        private string Codigo_est;
        private string Correo_est;
        private string Carrera;

        /*   Visitante   */
        private int Id_vis;
        private string Nombre_vis;
        private string Apellido_vis;
        private string Carrera_vis;
        private string Motivo;
        private string Correo_vis;
        private string Edificio;
        private string Aula;
        private string Hora_entrada;
        private string Hora_salida;

        /*   Edit   */
        private string Colorfondo;
        private string Tipoletra;

        public int Id_admin1 { get => Id_admin; set => Id_admin = value; }
        public string Nombre1 { get => Nombre; set => Nombre = value; }
        public string Apellido1 { get => Apellido; set => Apellido = value; }
        public string Fecha_nacimiento1 { get => Fecha_nacimiento; set => Fecha_nacimiento = value; }
        public string Codigo1 { get => Codigo; set => Codigo = value; }
        public string Correo1 { get => Correo; set => Correo = value; }
        public string Contraseña1 { get => Contraseña; set => Contraseña = value; }
        public int Id_est1 { get => Id_est; set => Id_est = value; }
        public string Nombre_est1 { get => Nombre_est; set => Nombre_est = value; }
        public string Apellido_est1 { get => Apellido_est; set => Apellido_est = value; }
        public string Fecha_nacimiento_est1 { get => Fecha_nacimiento_est; set => Fecha_nacimiento_est = value; }
        public string Codigo_est1 { get => Codigo_est; set => Codigo_est = value; }
        public string Correo_est1 { get => Correo_est; set => Correo_est = value; }
        public string Carrera1 { get => Carrera; set => Carrera = value; }
        public int Id_vis1 { get => Id_vis; set => Id_vis = value; }
        public string Nombre_vis1 { get => Nombre_vis; set => Nombre_vis = value; }
        public string Apellido_vis1 { get => Apellido_vis; set => Apellido_vis = value; }
        public string Carrera_vis1 { get => Carrera_vis; set => Carrera_vis = value; }
        public string Motivo1 { get => Motivo; set => Motivo = value; }
        public string Correo_vis1 { get => Correo_vis; set => Correo_vis = value; }
        public string Edificio1 { get => Edificio; set => Edificio = value; }
        public string Aula1 { get => Aula; set => Aula = value; }
        public string Hora_entrada1 { get => Hora_entrada; set => Hora_entrada = value; }
        public string Hora_salida1 { get => Hora_salida; set => Hora_salida = value; }
        public string Colorfondo1 { get => Colorfondo; set => Colorfondo = value; }
        public string Tipoletra1 { get => Tipoletra; set => Tipoletra = value; }
        public string E11 { get => E1; set => E1 = value; }
        public string E21 { get => E2; set => E2 = value; }
        public string E31 { get => E3; set => E3 = value; }
        public string E41 { get => E4; set => E4 = value; }
        public string A1_E11 { get => A1_E1; set => A1_E1 = value; }
        public string A2_E11 { get => A2_E1; set => A2_E1 = value; }
        public string A1_E21 { get => A1_E2; set => A1_E2 = value; }
        public string A2_E21 { get => A2_E2; set => A2_E2 = value; }
        public string A1_E31 { get => A1_E3; set => A1_E3 = value; }
        public string A2_E31 { get => A2_E3; set => A2_E3 = value; }
        public string A1_E41 { get => A1_E4; set => A1_E4 = value; }
        public string A2_E41 { get => A2_E4; set => A2_E4 = value; }

        private string E1;
        private string E2;
        private string E3;
        private string E4;

        private string A1_E1;
        private string A2_E1;

        private string A1_E2;
        private string A2_E2;

        private string A1_E3;
        private string A2_E3;

        private string A1_E4;
        private string A2_E4;



    }
}
