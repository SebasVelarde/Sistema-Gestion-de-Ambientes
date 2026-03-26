using AppAmbientesLista;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppAmbientes
{
    public class cGestionAmbientes
    {
        #region *********************** ATRIBUTOS ************************
        private cListaObjetos Ambientes;
        #endregion *********************** ATRIBUTOS ************************

        #region *********************** METODOS ************************
        public cGestionAmbientes()
        {
            Ambientes = new cListaObjetos();
            CargarDatosIniciales();
        }
        // ======================================================
        public void Menu()
        {
            Console.WriteLine("\n**************************************");
            Console.WriteLine("*       GESTIÓN DE AMBIENTES         *");
            Console.WriteLine("**************************************");
            Console.WriteLine("1.- Agregar Aula");
            Console.WriteLine("2.- Agregar Oficina");
            Console.WriteLine("3.- Agregar Laboratorio");
            Console.WriteLine("4.- Consultar Ambiente");
            Console.WriteLine("5.- Listar Todos los Ambientes");
            Console.WriteLine("6.- Listar Aulas");
            Console.WriteLine("7.- Listar Oficinas");
            Console.WriteLine("8.- Listar Laboratorios");
            Console.WriteLine("9.- Salir");
        }

        // ======================================================
        public void AgregarAula()
        {
            cAula A = new cAula();
            A.Leer();
            string mensaje = Ambientes.Agregar(A);
            if (mensaje != "")
                Console.WriteLine(mensaje);
        }

        public void AgregarOficina()
        {
            cOficina O = new cOficina();
            O.Leer();
            string mensaje = Ambientes.Agregar(O);
            if (mensaje != "")
                Console.WriteLine(mensaje);
        }

        public void AgregarLaboratorio()
        {
            cLaboratorio L = new cLaboratorio();
            L.Leer();
            string mensaje = Ambientes.Agregar(L);
            if (mensaje != "")
                Console.WriteLine(mensaje);
        }
        public void ConsultarAmbiente()
        {
            Console.Write("\nIngrese IdAmbiente: ");
            string id = Console.ReadLine();
            Object obj = Ambientes.GetObjeto(id);
            if (obj != null && obj is cAmbiente)
                (obj as cAmbiente).Mostrar();
            else
                Console.WriteLine("No se encontró el ambiente con ese ID.");
        }
        public void ListarAmbientes()
        {
            Console.WriteLine("\n================= LISTA DE AMBIENTES =================");
            Console.WriteLine("ID".PadRight(12) + "Denominación".PadRight(40) + "Ubicación".PadRight(12) +
                              "Detalle".PadRight(30));
            Console.WriteLine("------------------------------------------------------");

            Ambientes.ProcesarObjetos((Object obj) => {
                if (obj is cAmbiente)
                    (obj as cAmbiente).Escribir();
            });
        }
        public void ListarAulas()
        {
            Console.WriteLine("\n=============== LISTA DE AULAS ===============");
            Console.WriteLine("ID".PadRight(12) + "Denominación".PadRight(40) + "Ubicación".PadRight(12) +
                              "Carpetas".PadRight(12) + "Proyector".PadRight(12));
            Console.WriteLine("------------------------------------------------------------");

            Ambientes.ProcesarObjetos((Object obj) =>
            {
                if (obj is cAula)
                    (obj as cAula).Escribir();
            });
        }

        public void ListarOficinas()
        {
            Console.WriteLine("\n============= LISTA DE OFICINAS ==============");
            Console.WriteLine("ID".PadRight(12) + "Denominación".PadRight(40) + "Ubicación".PadRight(12) +
                              "Escritorios".PadRight(12) + "Responsable".PadRight(20));
            Console.WriteLine("------------------------------------------------------------");

            Ambientes.ProcesarObjetos((Object obj) =>
            {
                if (obj is cOficina)
                    (obj as cOficina).Escribir();
            });
        }

        public void ListarLaboratorios()
        {
            Console.WriteLine("\n========== LISTA DE LABORATORIOS ============");
            Console.WriteLine("ID".PadRight(12) + "Denominación".PadRight(40) + "Ubicación".PadRight(12) +
                              "Equipos".PadRight(12) + "Proyector".PadRight(12));
            Console.WriteLine("------------------------------------------------------------");

            Ambientes.ProcesarObjetos((Object obj) =>
            {
                if (obj is cLaboratorio)
                    (obj as cLaboratorio).Escribir();
            });
        }
        private void CargarDatosIniciales()
        {
            Ambientes.Agregar(new cAula
            {
                IdAmbiente = "A101",
                Denominacion = "Aula de Matemáticas",
                Ubicacion = "1er Piso",
                NroCarpetas = 30,
                TieneProyector = "Sí"
            });

            Ambientes.Agregar(new cOficina
            {
                IdAmbiente = "O201",
                Denominacion = "Oficina de Dirección",
                Ubicacion = "2do Piso",
                NroEscritorios = 3,
                Responsable = "Ing. Pérez"
            });

            Ambientes.Agregar(new cLaboratorio
            {
                IdAmbiente = "L301",
                Denominacion = "Lab. de Computación",
                Ubicacion = "3er Piso",
                NroEquipos = 20,
                TieneProyector = "No"
            });
        }


        // ======================================================
        public void Ejecutar()
        {
            int opcion;
            do
            {
                Menu();
                Console.Write("Ingrese opción: ");
                opcion = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (opcion)
                {
                    case 1: AgregarAula(); break;
                    case 2: AgregarOficina(); break;
                    case 3: AgregarLaboratorio(); break;
                    case 4: ConsultarAmbiente(); break;
                    case 5: ListarAmbientes(); break;
                    case 6: ListarAulas(); break;
                    case 7: ListarOficinas(); break;
                    case 8: ListarLaboratorios(); break;
                }


            } while (opcion != 9);
        }

        #endregion *********************** METODOS ************************
    }

}
