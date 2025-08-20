using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Capa_entidad;
using System.Configuration;

namespace Capa_datos
{
    public class C_edificio
    {
        public void Insertar_admin(E_edificio Edificio_DB)
        {
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string linea = "INSERT INTO Administrador (Nombre, Apellido, Fecha_nacimiento, Contraseña)" +
                                 "VALUES (@A1, @A2, @A3, @A4)";

            SqlCommand inserts = new SqlCommand(linea, conex);
            inserts.Parameters.AddWithValue("@A1", Edificio_DB.Nombre1);
            inserts.Parameters.AddWithValue("@A2", Edificio_DB.Apellido1);
            inserts.Parameters.AddWithValue("@A3", Edificio_DB.Fecha_nacimiento1);
            inserts.Parameters.AddWithValue("@A4", Edificio_DB.Contraseña1);

            inserts.ExecuteNonQuery();
            conex.Close();
        }

        public void Insertar_estudiante(E_edificio Edificio_DB)
        {
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string linea = "INSERT INTO Estudiante (Nombre, Apellido, Fecha_nacimiento, Carrera)" +
                                 "VALUES (@A1, @A2, @A3, @A4)";

            SqlCommand inserts = new SqlCommand(linea, conex);
            inserts.Parameters.AddWithValue("@A1", Edificio_DB.Nombre_est1);
            inserts.Parameters.AddWithValue("@A2", Edificio_DB.Apellido_est1);
            inserts.Parameters.AddWithValue("@A3", Edificio_DB.Fecha_nacimiento_est1);
            inserts.Parameters.AddWithValue("@A4", Edificio_DB.Carrera1);

            inserts.ExecuteNonQuery();
            conex.Close();
        }

        public void Insertar_visitante(E_edificio Edificio_DB)
        {
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string linea = "INSERT INTO Visitante (Nombre, Apellido, Carrera, Correo, Edificio, " +
                "Aula, Hora_entrada, Hora_salida, Motivo_visita)" +
                                 "VALUES (@A1, @A2, @A3, @A4, @A5, @A6, @A7, @A8, @A9)";

            SqlCommand inserts = new SqlCommand(linea, conex);
            inserts.Parameters.AddWithValue("@A1", Edificio_DB.Nombre_vis1);
            inserts.Parameters.AddWithValue("@A2", Edificio_DB.Apellido_vis1);
            inserts.Parameters.AddWithValue("@A3", Edificio_DB.Carrera_vis1);
            inserts.Parameters.AddWithValue("@A4", Edificio_DB.Correo_vis1);
            inserts.Parameters.AddWithValue("@A5", Edificio_DB.Edificio1);
            inserts.Parameters.AddWithValue("@A6", Edificio_DB.Aula1);
            inserts.Parameters.AddWithValue("@A7", Edificio_DB.Hora_entrada1);
            inserts.Parameters.AddWithValue("@A8", Edificio_DB.Hora_salida1);
            inserts.Parameters.AddWithValue("@A9", Edificio_DB.Motivo1);

            inserts.ExecuteNonQuery();
            conex.Close();
        }

        public void Insertar_edit(E_edificio Edificio_DB)
        {
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string linea = "INSERT INTO Edit (Colorfondo, Tipoletra)" +
                                 "VALUES (@A1, @A2)";

            SqlCommand inserts = new SqlCommand(linea, conex);
            inserts.Parameters.AddWithValue("@A1", Edificio_DB.Colorfondo1);
            inserts.Parameters.AddWithValue("@A2", Edificio_DB.Tipoletra1);

            inserts.ExecuteNonQuery();
            conex.Close();
        }

        public List<E_edificio> Lista_administrador()
        {
            SqlDataReader Leer;
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string cadena = "SELECT Nombre, Apellido, Fecha_nacimiento, Codigo, Correo, Contraseña FROM Administrador";
            SqlCommand comando = new SqlCommand(cadena, conex);
            Leer = comando.ExecuteReader();

            List<E_edificio> Lista = new List<E_edificio>();
            while (Leer.Read())
            {
                Lista.Add(new E_edificio
                {
                    Nombre1 = Leer.GetString(0),
                    Apellido1 = Leer.GetString(1),
                    Fecha_nacimiento1 = Leer.GetString(2),
                    Codigo1 = Leer.GetString(3),
                    Correo1 = Leer.GetString(4),
                    Contraseña1 = Leer.GetString(5),
                });
            }
            conex.Close();
            Leer.Close();
            return Lista.ToList();
        }

        public List<E_edificio> Lista_estudiante()
        {
            SqlDataReader Leer;
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string cadena = "SELECT Nombre, Apellido, Fecha_nacimiento, Carrera, Codigo, Correo FROM Estudiante";
            SqlCommand comando = new SqlCommand(cadena, conex);
            Leer = comando.ExecuteReader();

            List<E_edificio> Lista = new List<E_edificio>();
            while (Leer.Read())
            {
                Lista.Add(new E_edificio
                {
                    Nombre_est1 = Leer.GetString(0),
                    Apellido_est1 = Leer.GetString(1),
                    Fecha_nacimiento_est1 = Leer.GetString(2),
                    Carrera1 = Leer.GetString(3),
                    Codigo_est1 = Leer.GetString(4),
                    Correo_est1 = Leer.GetString(5),
                });
            }
            conex.Close();
            Leer.Close();
            return Lista.ToList();
        }

        public List<E_edificio> Lista_visitante()
        {
            SqlDataReader Leer;
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string cadena = "SELECT	Nombre, Apellido, Carrera, Correo, Edificio, Aula, " +
                "Hora_entrada, Hora_salida, Motivo_visita FROM Visitante;";
            SqlCommand comando = new SqlCommand(cadena, conex);
            Leer = comando.ExecuteReader();

            List<E_edificio> Lista = new List<E_edificio>();
            while (Leer.Read())
            {
                Lista.Add(new E_edificio
                {
                    Nombre_vis1 = Leer.GetString(0),
                    Apellido_vis1 = Leer.GetString(1),
                    Carrera_vis1 = Leer.GetString(2),
                    Correo_vis1 = Leer.GetString(3),
                    Edificio1 = Leer.GetString(4),
                    Aula1 = Leer.GetString(5),
                    Hora_entrada1 = Leer.GetString(6),
                    Hora_salida1 = Leer.GetString(7),
                    Motivo1 = Leer.GetString(8),
                });
            }
            conex.Close();
            Leer.Close();
            return Lista.ToList();
        }

        public List<E_edificio> Lista_edit()
        {
            SqlDataReader Leer;
            SqlConnection conex;
            conex = new SqlConnection(Conexion.DB);
            conex.Open();

            string cadena = "SELECT Colorfondo, Tipoletra FROM Edit";
            SqlCommand comando = new SqlCommand(cadena, conex);
            Leer = comando.ExecuteReader();

            List<E_edificio> Lista = new List<E_edificio>();
            while (Leer.Read())
            {
                Lista.Add(new E_edificio
                {
                    Colorfondo1 = Leer.GetString(0),
                    Tipoletra1 = Leer.GetString(1),
                });
            }
            conex.Close();
            Leer.Close();
            return Lista.ToList();
        }
    }
}
