using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAmbientesLista
{
    public class cAmbiente
    {
        #region *********************** ATRIBUTOS ************************
        protected string aIdAmbiente;
        protected string aDenominacion;
        protected string aUbicacion;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************
        #region ==================== CONSTRUCTORES =======================
        // ----------------------------------------------------------------
        public cAmbiente()
        {
            aIdAmbiente = "";
            aDenominacion = "";
            aUbicacion = "";
        }

        // ----------------------------------------------------------------
        public cAmbiente(string pIdAmbiente, string pDenominacion, string pUbicacion)
        {
            aIdAmbiente = pIdAmbiente;
            aDenominacion = pDenominacion;
            aUbicacion = pUbicacion;
        }

        #endregion ==================== CONSTRUCTORES =======================

        #region ==================== PROPIEDADES =======================
        // ----------------------------------------------------------------
        public string IdAmbiente
        {
            get { return aIdAmbiente; }
            set { aIdAmbiente = value; }
        }
        // ----------------------------------------------------------------
        public string Denominacion
        {
            get { return aDenominacion; }
            set { aDenominacion = value; }
        }
        // ----------------------------------------------------------------
        public string Ubicacion
        {
            get { return aUbicacion; }
            set { aUbicacion = value; }
        }
        #endregion ==================== PROPIEDADES =======================

        #region ==================== MÉTODOS PROCESO =======================
        // ----------------------------------------------------------------
        public override string ToString()
        {
            return aIdAmbiente;
        }

        // ----------------------------------------------------------------
        public override bool Equals(object Objeto)
        {
            return Objeto.ToString().ToUpper() == aIdAmbiente.ToUpper();
        }
        // ----------------------------------------------------------------
        public virtual void LeerDatos()
        {
            Console.Write("Ingrese IdAmbiente: ");
            IdAmbiente = Console.ReadLine();
            Console.Write("Ingrese Denominacion: ");
            Denominacion = Console.ReadLine();
            Console.Write("Ingrese Ubicacion: ");
            Ubicacion = Console.ReadLine();

        }

        // ----------------------------------------------------------------
        public virtual void Leer()
        {
            Console.WriteLine("INGRESAR DATOS DE AMBIENTE");
            Console.WriteLine("==========================");
            LeerDatos();
        }

        // ----------------------------------------------------------------
        public virtual void MostrarDatos()
        {
            Console.WriteLine("IdAmbiente = " + IdAmbiente);
            Console.WriteLine("Denominacion = " + Denominacion);
            Console.WriteLine("Ubicacion = " + Ubicacion);
        }

        // ----------------------------------------------------------------
        public virtual void Mostrar()
        {
            Console.WriteLine("DATOS DE AMBIENTE");
            Console.WriteLine("=================");
            MostrarDatos();
        }

        // ----------------------------------------------------------------
        public virtual void Escribir()
        {
            Console.WriteLine(IdAmbiente.PadRight(12) + Denominacion.PadRight(40) + Ubicacion.PadRight(12));

        }

        #endregion ==================== MÉTODOS PROCESO =======================

        #endregion *********************** METODOS ************************
    }
}
