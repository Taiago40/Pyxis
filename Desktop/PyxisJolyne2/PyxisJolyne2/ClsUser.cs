using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PyxisJolyne2
{
    public static class ClsUser
    {
        public static int Id { get; set; }
        public static int IdCargo { get; set; }


        public static bool AcessarDispositivo()
        {
            return IdCargo == 3 || IdCargo == 1;
        }

        public static bool AcessarPedido()
        {
            return IdCargo == 3 || IdCargo == 4;
        }

        public static bool AcessarSuporte()
        {
            return IdCargo == 3 || IdCargo == 2;
        }

        public static bool AcessarFuncionarios()
        {
            return IdCargo == 3 || IdCargo == 5;
        }

        public static bool Acessar()
        {
            return IdCargo == 1 || IdCargo == 3;
        }
    }
}

