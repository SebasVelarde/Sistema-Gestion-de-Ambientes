using AppAmbientes;
using AppListaIterativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Gestion_de_Ambientes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            cGestionAmbientes gestor = new cGestionAmbientes();
            gestor.Ejecutar();
        }
    }
}
