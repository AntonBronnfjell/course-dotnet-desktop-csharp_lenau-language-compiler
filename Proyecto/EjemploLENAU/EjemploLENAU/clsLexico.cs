using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Text.RegularExpressions;
namespace EjemploLENAU
{
    class clsLexico
    {

        public static DataTable Lexico(string strCodigo, ref string strErrores)
        {

            DataTable dtTokens = new DataTable();
            //Argegar columnas
            DataColumn dtColumna = new DataColumn("Token");
            dtTokens.Columns.Add(dtColumna);
            dtColumna = new DataColumn("Lexema");
            dtTokens.Columns.Add(dtColumna);
            dtColumna = new DataColumn("Linea");
            dtTokens.Columns.Add(dtColumna);
            dtColumna = new DataColumn("Columna");
            dtTokens.Columns.Add(dtColumna);

            //Loop principal
            string[] lstLineas = strCodigo.Split('\n');

            //Linea
            string strLinea = "";
            //Apuntador
            int intApuntador = 0;
            //Caracter inicial
            string strCaracterInicial = "";


            for (int i = 0; i < lstLineas.Length; i++)
            {
                strLinea = lstLineas[i].Trim();
                //Inicializar apuntador por linea
                intApuntador = 0;
                // si existe codigo
                if (strLinea.Trim().Length > 0)
                {
                    //Loop para recorrer linea
                    while (intApuntador <= strLinea.Length - 1)
                    {

                        //Obtener caracter
                        strCaracterInicial = strLinea.Substring(intApuntador, 1).ToUpper();

                        //Lexema
                        switch (TipoLexema(strCaracterInicial))
                        {

                            //Id
                            case "ID":
                                Identificador(ref intApuntador, strLinea, ref dtTokens, i);
                                break;
                            //igual =
                            case "IGUAL":
                                AsignarToken(ref dtTokens, "IGUAL", "=", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            //Cadena
                            case "STRING":
                                Cadena(ref intApuntador, strLinea, ref dtTokens, i, ref strErrores);
                                break;
                            //Enteros
                            case "ENTERO":
                                Enteros(ref intApuntador, strLinea, ref dtTokens, i, ref strErrores);
                                break;
                            //igual en objeto :
                            case "IGUALOBJ":
                                AsignarToken(ref dtTokens, "IGUALOBJ", ":", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            //inicio objeto 
                            case "INICIOOBJ":
                                AsignarToken(ref dtTokens, "INICIOOBJ", "{", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            //fin objeto 
                            case "FINOBJ":
                                AsignarToken(ref dtTokens, "FINOBJ", "}", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            //coma 
                            case "COMA":
                                AsignarToken(ref dtTokens, "COMA", ",", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            //Fin de linea 
                            case "FINLINEA":
                                AsignarToken(ref dtTokens, "FINLINEA", ";", i, intApuntador + 1);
                                intApuntador++;
                                break;
                            default:
                                //Break loop
                                intApuntador++;
                                if (strCaracterInicial.Trim() != "")
                                    strErrores += "Caracter no valido Linea:" + i.ToString() + " Columna:" + intApuntador.ToString() + "\n";
                                break;

                        }


                    }



                }



            }

            return dtTokens;

        }

        /// <summary>
        /// Funcion para identificar tipo lexema
        /// </summary>
        /// <param name="strCaracterInicial">Caracter inicial de la linea de codigo</param>
        /// <returns></returns>
        static string TipoLexema(string strCaracterInicial)
        {

            string strTipoLexema = "";

            // Define a regular expression for repeated words.
            Regex rx = new Regex(@"[A-Z]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            //Regex rx = new Regex(@"if[ , (]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (rx.IsMatch(strCaracterInicial) == true)
                return "ID";

            // Define a regular expression for repeated words.
            rx = new Regex(@"[0-9]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            //Regex rx = new Regex(@"if[ , (]", RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (rx.IsMatch(strCaracterInicial) == true)
                return "ENTERO";

            if (strCaracterInicial == "\"")
                return "STRING";

            if (strCaracterInicial == "=")
                return "IGUAL";

            if (strCaracterInicial == ":")
                return "IGUALOBJ";

            if (strCaracterInicial == "{")
                return "INICIOOBJ";

            if (strCaracterInicial == "}")
                return "FINOBJ";

            if (strCaracterInicial == ",")
                return "COMA";

            if (strCaracterInicial == ";")
                return "FINLINEA";

            return strTipoLexema;

        }


        static void Identificador(ref int intApuntador, string strLinea, ref DataTable dtTokens, int intLinea)
        {

            //strVariable = “Hola Covid-19”;
            string strIdentificador = strLinea.Substring(intApuntador, 1);
            intApuntador++;
            //Apuntador 
            //int intApuntadorInicio = 1;
            //Caracter
            string strCaracter = "";

            //Terminales
            List<string> lstTerminales = new List<string>();
            lstTerminales.Add(" ");
            lstTerminales.Add(";");
            lstTerminales.Add("=");
            lstTerminales.Add(":");

            //Loop para buscar terminales.
            while (intApuntador <= strLinea.Length - 1)
            {
                strCaracter = strLinea.Substring(intApuntador, 1);
                //Validar terminal
                if (lstTerminales.Contains(strCaracter) == false)
                {
                    strIdentificador += strCaracter;
                    intApuntador++;
                }
                else
                    break;

            }

            //Asignar Token identificador
            AsignarToken(ref dtTokens, "ID", strIdentificador, intLinea, intApuntador);

        }

        static void Cadena(ref int intApuntador, string strLinea, ref DataTable dtTokens, int intLinea, ref string strErrores)
        {

            //strVariable = “Hola Covid-19";
            string strCadena = strLinea.Substring(intApuntador, 1);
            intApuntador++;
            //Apuntador 
            //int intApuntadorInicio = 1;
            //Caracter
            string strCaracter = "";

            //Terminales
            List<string> lstTerminales = new List<string>();
            lstTerminales.Add("\"");

            //Loop para buscar terminales.
            while (intApuntador <= strLinea.Length - 1)
            {
                strCaracter = strLinea.Substring(intApuntador, 1);
                //Validar terminal
                if (lstTerminales.Contains(strCaracter) == false)
                {
                    strCadena += strCaracter;
                    intApuntador++;
                }
                else
                {
                    //Asignar ultima comilla doble
                    strCadena += strCaracter;
                    intApuntador++;
                    break;
                }

            }

            //Verificar si se cerro la cadena
            if (strCadena.Substring(strCadena.Length - 1, 1) == "\"")
                //Asignar Token identificador
                AsignarToken(ref dtTokens, "STRING", strCadena, intLinea, intApuntador);
            else
                strErrores += "Se esperaba cierre de cadena \" Linea:" + intLinea.ToString() + " Columna:" + intApuntador + "\n";



        }

        static void Enteros(ref int intApuntador, string strLinea, ref DataTable dtTokens, int intLinea, ref string strErrores)
        {

            //intVariable = 4582
            string strEntero = strLinea.Substring(intApuntador, 1);
            intApuntador++;

            //Validar si es el ultimo caracter y es entero
            if (!(intApuntador <= strLinea.Length - 1))
            {
                //Asignar Token identificador
                AsignarToken(ref dtTokens, "ENTERO", strEntero, intLinea, intApuntador);
                return;
            }
            //Apuntador 
            //int intApuntadorInicio = 154256A;
            //Caracter
            string strCaracter = "";

            //Terminales
            List<string> lstTerminales = new List<string>();
            lstTerminales.Add(" ");
            lstTerminales.Add(";");
            lstTerminales.Add(",");
            //Variable para validar caracter numerico
            int intNumero = 0;

            //Loop para buscar terminales.
            while (intApuntador <= strLinea.Length - 1)
            {
                strCaracter = strLinea.Substring(intApuntador, 1);

                //Validar caracter numerico
                if (int.TryParse(strCaracter, out intNumero) == true)
                {
                    strEntero += strCaracter;
                    intApuntador++;
                }
                else
                {
                    //Validar terminal
                    if (lstTerminales.Contains(strCaracter) == true)
                    {
                        //Asignar Token identificador
                        AsignarToken(ref dtTokens, "ENTERO", strEntero, intLinea, intApuntador);
                        break;
                    }
                    else
                    {
                        strErrores += "Caracter invalido Linea:" + intLinea.ToString() + " Columna:" + intApuntador + "\n";
                        break;

                    }
                }

                //Validar si es el ultimo caracter y es entero
                if (!(intApuntador <= strLinea.Length - 1))
                    //Asignar Token identificador
                    AsignarToken(ref dtTokens, "ENTERO", strEntero, intLinea, intApuntador);

            }

        }


        static void AsignarToken(ref DataTable dtTokens, string strToken, string strLexema, int intLinea, int intColumna)
        {
            //Crear row
            DataRow drToken = dtTokens.NewRow();
            drToken["Token"] = strToken;
            drToken["Lexema"] = strLexema;
            drToken["Linea"] = intLinea;
            drToken["Columna"] = intColumna;
            //Agregar token a tabla
            dtTokens.Rows.Add(drToken);

        }



    }
}
