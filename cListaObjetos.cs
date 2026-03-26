using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppListaIterativa;

namespace AppAmbientes
{
    public class cListaObjetos
    {
        #region *********************** ATRIBUTOS ************************
        private cLista aLista;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************

        #region ==================== CONSTRUCTORES =======================
        public cListaObjetos()
        {
            aLista = new cLista();
        }

        #endregion ==================== CONSTRUCTORES =======================

        #region ==================== PROPIEDADES =======================
        public cLista Lista
        {
            get { return aLista; }
        }

        public Object GetObjeto(Object O)
        {
            int I = Indice(O);
            if (I >= 0)
                return aLista.GetObjeto(I);
            else
                return null;
        }

        public int Longitud
        {
            get { return aLista.Longitud; }
        }

        #endregion ==================== PROPIEDADES =======================

        #region ====================   MÉTODOS DE PROCESO   =======================

        // ==============================================================
        public int Indice(object O)
        {
            int I = -1;
            int K = 0;
            int L = aLista.Longitud;
            while ((I == -1) && (K < L))
            {
                if (aLista.GetObjeto(K).Equals(O))
                    I = K;
                else
                    K++;
            }
            return I;
        }

        // ==============================================================
        public string Agregar(Object Objeto)
        {
            string Mensaje = "";
            // ----- Verificar que objeto no exista en la lista
            if (Indice(Objeto) < 0)
                aLista.Agregar(Objeto);
            else
                // ----- Objeto ya existe en Objetos, por tanto poner mensaje de error 
                Mensaje = "Ya existe en el arreglo, por tanto, no será agregado...";
            return Mensaje;
        }

        // ======================================================
        public void ProcesarObjetos(Action<Object> Modulo = null)
        {
            // -- Mostrar Objetos
            int L = aLista.Longitud;
            for (int K = 0; K < L; K++)
                if (Modulo == null)
                    Console.WriteLine(aLista.GetObjeto(K).ToString());
                else
                    Modulo(aLista.GetObjeto(K));
        }
        #endregion ===================    OTROS     =======================
        #endregion *********************** METODOS ************************
    }
}