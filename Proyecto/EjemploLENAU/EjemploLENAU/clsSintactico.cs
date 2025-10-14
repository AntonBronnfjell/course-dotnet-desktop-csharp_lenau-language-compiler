using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace EjemploLENAU
{
    class clsSintactico
    {

        public static void AnalisisSintactico(DataTable dtTokens, ref string strError)
        {

            //Recorrer tokens generados por el analisis lexico
            DataRow row;
            for (int i = 0; i < dtTokens.Rows.Count; i++)
            {
                row = dtTokens.Rows[i];
                switch (row["Token"].ToString())
                {
                    //Si es identificador
                    case "ID":
                        break;
                    //Cualquier otra cosa es error de sintaxis
                    default:
                        SetError("Error de sintaxis se esperaba identificador.", ref strError, row);
                        break;
                }

            }



        }


        static void Igualacion(int intApuntador, ref string strError, DataTable dtTokens)
        {

            while (dtTokens.Rows[intApuntador].ToString() != "FINLINEA"){



                intApuntador++;
            
            }

        }


        static void SetError(string strMensaje, ref string strError, DataRow row)
        {
            strError += strMensaje + ", Linea: " + row["Linea"].ToString() + ", Columna: " + row["Columna"].ToString() + "\n";
        }

    }
}
