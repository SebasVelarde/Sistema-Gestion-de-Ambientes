using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAmbientesLista
{
    public class cLaboratorio : cAmbiente
    {
        #region *********************** ATRIBUTOS ************************
        protected int aNroEquipos;
        protected string aTieneProyector;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************
        #region ==================== CONSTRUCTORES =======================
        // ----------------------------------------------------------------
        public cLaboratorio()
        {
            aNroEquipos = 0;
            aTieneProyector = "";
        }

        // ----------------------------------------------------------------
        public cLaboratorio(int pNroEquipos, string pTieneProyector)
        {
            aNroEquipos = pNroEquipos;
            aTieneProyector = pTieneProyector;
        }
        #endregion ==================== CONSTRUCTORES =======================

        #region ==================== PROPIEDADES =======================
        // ----------------------------------------------------------------
        public int NroEquipos
        {
            get { return aNroEquipos; }
            set { aNroEquipos = value; }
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
            Console.Write("Ingrese NroEquipos: ");
            NroEquipos = int.Parse(Console.ReadLine());
            Console.Write("Ingrese TieneProyector: ");
            TieneProyector = Console.ReadLine();
        }

        // ----------------------------------------------------------------
        public override void Leer()
        {
            Console.WriteLine("INGRESAR DATOS DE LABORATORIO");
            Console.WriteLine("=============================");
            LeerDatos();
        }

        // ----------------------------------------------------------------
        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine("NroEquipos = " + NroEquipos.ToString());
            Console.WriteLine("TieneProyector =" + TieneProyector);
        }

        // ----------------------------------------------------------------
        public override void Mostrar()
        {
            Console.WriteLine("DATOS DE LABORATORIO");
            Console.WriteLine("====================");
            MostrarDatos();
        }

        // ----------------------------------------------------------------
        public override void Escribir()
        {
            Console.WriteLine(IdAmbiente.PadRight(12) + Denominacion.PadRight(40) + Ubicacion.PadRight(12) +
                              NroEquipos.ToString().PadLeft(20) + " " + TieneProyector.PadRight(20));
        }

        #endregion ==================== MÉTODOS PROCESO =======================

        #endregion *********************** METODOS ************************
    }
}