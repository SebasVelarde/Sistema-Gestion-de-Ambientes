using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAmbientesLista
{
    public class cAula : cAmbiente
    {
        #region *********************** ATRIBUTOS ************************
        protected int aNroCarpetas;
        protected string aTieneProyector;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************
        #region ==================== CONSTRUCTORES =======================
        // ----------------------------------------------------------------
        public cAula()
        {
            aNroCarpetas = 0;
            aTieneProyector = "";
        }

        // ----------------------------------------------------------------
        public cAula(int pNroCarpetas, string pTieneProyector)
        {
            aNroCarpetas = pNroCarpetas;
            aTieneProyector = pTieneProyector;
        }
        #endregion ==================== CONSTRUCTORES =======================

        #region ==================== PROPIEDADES =======================
        // ----------------------------------------------------------------
        public int NroCarpetas
        {
            get { return aNroCarpetas; }
            set { aNroCarpetas = value; }
        }
        // ----------------------------------------------------------------
        public string TieneProyector
        {
            get { return aTieneProyector; }
            set { aTieneProyector = value; }
        }
        #endregion ==================== PROPIEDADES =======================

        #region ==================== MÉTODOS PROCESO =======================
        // ----------------------------------------------------------------
        public override void LeerDatos()
        {
            base.LeerDatos();
            Console.Write("Ingrese NroCarpetas: ");
            NroCarpetas = int.Parse(Console.ReadLine());
            Console.Write("Ingrese TieneProyector: ");
            TieneProyector = Console.ReadLine();
        }

        // ----------------------------------------------------------------
        public override void Leer()
        {
            Console.WriteLine("INGRESAR DATOS DE AULA");
            Console.WriteLine("======================");
            LeerDatos();

        }

        // ----------------------------------------------------------------
        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine("NroCarpetas = ", NroCarpetas.ToString());
            Console.WriteLine("TieneProyector = ", TieneProyector);
        }

        // ----------------------------------------------------------------
        public override void Mostrar()
        {
            Console.WriteLine("DATOS DE AULA");
            Console.WriteLine("=============");
            MostrarDatos();
        }

        // ----------------------------------------------------------------
        public override void Escribir()
        {
            Console.WriteLine(IdAmbiente.PadRight(12) + Denominacion.PadRight(40) + Ubicacion.PadRight(12) +
                              NroCarpetas.ToString().PadLeft(20) + " " + TieneProyector.PadRight(20));

        }

        #endregion ==================== MÉTODOS PROCESO =======================

        #endregion *********************** METODOS ************************
    }
}