using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAmbientesLista
{
    public class cOficina : cAmbiente
    {
        #region *********************** ATRIBUTOS ************************
        protected int aNroEscritorios;
        protected string aResponsable;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************
        #region ==================== CONSTRUCTORES =======================
        // ----------------------------------------------------------------
        public cOficina()
        {
            aNroEscritorios = 0;
            aResponsable = "";
        }

        // ----------------------------------------------------------------
        public cOficina(int pNroEscritorios, string pResponsable)
        {
            aNroEscritorios = pNroEscritorios;
            aResponsable = pResponsable;
        }
        #endregion ==================== CONSTRUCTORES =======================

        #region ==================== PROPIEDADES =======================
        // ----------------------------------------------------------------
        public int NroEscritorios
        {
            get { return aNroEscritorios; }
            set { aNroEscritorios = value; }
        }
        // ----------------------------------------------------------------
        public string Responsable
        {
            get { return aResponsable; }
            set { aResponsable = value; }
        }
        #endregion ==================== PROPIEDADES =======================

        #region ==================== MÉTODOS PROCESO =======================
        // ----------------------------------------------------------------
        public override void LeerDatos()
        {
            base.LeerDatos();
            Console.Write("Ingrese NroEscritorios: ");
            NroEscritorios = int.Parse(Console.ReadLine());
            Console.Write("Ingrese Responsable: ");
            Responsable = Console.ReadLine();
        }

        // ----------------------------------------------------------------
        public override void Leer()
        {
            Console.WriteLine("INGRESAR DATOS DE OFICINA");
            Console.WriteLine("=========================");
            LeerDatos();
        }

        // ----------------------------------------------------------------
        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine("NroEscritorios = ", NroEscritorios.ToString());
            Console.WriteLine("Responsable = ", Responsable);
        }

        // ----------------------------------------------------------------
        public override void Mostrar()
        {
            Console.WriteLine("DATOS DE OFICINA");
            Console.WriteLine("================");
            MostrarDatos();
        }

        // ----------------------------------------------------------------
        public override void Escribir()
        {
            Console.WriteLine(IdAmbiente.PadRight(12) + Denominacion.PadRight(40) + Ubicacion.PadRight(12) +
                              NroEscritorios.ToString().PadLeft(20) + " " + Responsable.PadRight(20));
        }

        #endregion ==================== MÉTODOS PROCESO =======================

        #endregion *********************** METODOS ************************
    }
}