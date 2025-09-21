using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string cuentoPath = "Cuento.txt";
        string resultadoPath = "resultado.txt";
        string cuento = File.ReadAllText(cuentoPath);

        var resultados = new List<string>();

        // Reto 1: string.Concat()
        string nombre = cuento.Contains("Bitín") ? "Bitín" : "(Bitín no encontrado)";
        string profesion = cuento.Contains("Explorador") ? "Explorador" : "(Explorador no encontrado)";
        string resultado1 = string.Concat(nombre, profesion);
        resultados.Add("1. Une el nombre del personaje \"Bitín\" con la palabra \"Explorador\":");
        resultados.Add(resultado1);
        resultados.Add("");

        // Reto 2: string.Join()
        string[] oraciones = cuento.Split('.', StringSplitOptions.RemoveEmptyEntries);
        string resultado2 = string.Join(" | ", oraciones.Select(o => o.Trim()));
        resultados.Add("2. Separa el cuento en oraciones por \".\" y únelas con \" | \":");
        resultados.Add(resultado2);
        resultados.Add("");

        // Reto 3: string.Format()
        int numCaracteres = cuento.Length;
        int numPalabras = cuento.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
        string resultado3 = string.Format("El cuento tiene {0} caracteres y {1} palabras", numCaracteres, numPalabras);
        resultados.Add("3. El cuento tiene X caracteres y Y palabras:");
        resultados.Add(resultado3);
        resultados.Add("");

        // Reto 4: string interpolation
        string meta = "encontrar un lugar mítico llamado \"la Nube\""; // Puedes ajustar esto según el cuento
        string resultado4 = $"El protagonista es {nombre} y busca {meta}";
        resultados.Add("4. El protagonista es {nombre} y busca {meta}:");
        resultados.Add(resultado4);
        resultados.Add("");

        // Reto 5: Convert.ToString()
        string resultado5 = "La longitud del cuento es: " + Convert.ToString(numCaracteres);
        resultados.Add("5. Convierte un número a cadena y muéstralo concatenado con un mensaje:");
        resultados.Add(resultado5);
        resultados.Add("");

        // Reto 6: IndexOf()
        int posMundo = cuento.IndexOf("mundo", StringComparison.OrdinalIgnoreCase);
        string resultado6 = posMundo >= 0
            ? $"La palabra \"mundo\" aparece por primera vez en la posición {posMundo}."
            : "La palabra \"mundo\" no se encontró en el cuento.";
        resultados.Add("6. Encuentra la primera posición donde aparece la palabra \"mundo\":");
        resultados.Add(resultado6);
        resultados.Add("");

        // Reto 7: LastIndexOf()
        int posCeros = cuento.LastIndexOf("ceros", StringComparison.OrdinalIgnoreCase);
        string resultado7 = posCeros >= 0
            ? $"La palabra \"ceros\" aparece por última vez en la posición {posCeros}."
            : "La palabra \"ceros\" no se encontró en el cuento.";
        resultados.Add("7. Encuentra la última vez que aparece la palabra \"ceros\":");
        resultados.Add(resultado7);
        resultados.Add("");

        // Reto 8: Contains()
        bool contieneNube = cuento.Contains("Nube", StringComparison.OrdinalIgnoreCase);
        string resultado8 = contieneNube
            ? "El cuento SI menciona la palabra \"Nube\"."
            : "El cuento NO menciona la palabra \"Nube\".";
        resultados.Add("8. Verifica si el cuento menciona la palabra \"Nube\":");
        resultados.Add(resultado8);
        resultados.Add("");

        // Reto 9: StartsWith()
        bool iniciaCon = cuento.StartsWith("En el vasto universo", StringComparison.OrdinalIgnoreCase);
        string resultado9 = iniciaCon
            ? "El cuento SI inicia con \"En el vasto universo\"."
            : "El cuento NO inicia con \"En el vasto universo\".";
        resultados.Add("9. Comprueba si el cuento inicia con \"En el vasto universo\":");
        resultados.Add(resultado9);
        resultados.Add("");

        // Reto 10: EndsWith()
        bool terminaCon = cuento.TrimEnd().EndsWith("ceros y unos", StringComparison.OrdinalIgnoreCase);
        string resultado10 = terminaCon
            ? "El cuento SI termina con \"ceros y unos\"."
            : "El cuento NO termina con \"ceros y unos\".";
        resultados.Add("10. Comprueba si el cuento termina con \"ceros y unos\":");
        resultados.Add(resultado10);
        resultados.Add("");

        // Reto 11: Substring() - Extrae "ciudades luminosas"
        int idxCiudad = cuento.IndexOf("ciudades luminosas", StringComparison.OrdinalIgnoreCase);
        string resultado11 = idxCiudad >= 0
            ? cuento.Substring(idxCiudad, "ciudades luminosas".Length)
            : "\"ciudades luminosas\" no encontrada en el cuento.";
        resultados.Add("11. Extrae la palabra \"ciudades luminosas\" del texto original:");
        resultados.Add(resultado11);
        resultados.Add("");

        // Reto 12: Remove() - Elimina los primeros 15 caracteres
        string resultado12 = cuento.Length > 15 ? cuento.Remove(0, 15) : "(El cuento tiene menos de 15 caracteres)";
        resultados.Add("12. Elimina los primeros 15 caracteres del cuento y muestra el resto:");
        resultados.Add(resultado12);
        resultados.Add("");

        // Reto 13: Replace() - Sustituye "Bitín" por "Programax"
        string resultado13 = cuento.Replace("Bitín", "Programax");
        resultados.Add("13. Sustituye todas las apariciones de \"Bitín\" por \"Programax\":");
        resultados.Add(resultado13);
        resultados.Add("");

        // Reto 14: Insert() - Inserta "(IMPORTANTE)" después de "firewall"
        int idxFirewall = cuento.IndexOf("firewall", StringComparison.OrdinalIgnoreCase);
        string resultado14;
        if (idxFirewall >= 0)
        {
            int insertPos = idxFirewall + "firewall".Length;
            resultado14 = cuento.Insert(insertPos, "(IMPORTANTE)");
        }
        else
        {
            resultado14 = "\"firewall\" no encontrado en el cuento.";
        }
        resultados.Add("14. Inserta la palabra \"(IMPORTANTE)\" después de la palabra \"firewall\":");
        resultados.Add(resultado14);
        resultados.Add("");

        // Reto 15: PadLeft() - Rellena la palabra "Bitín" encontrada en el cuento
        string palabraBitin = cuento.Contains("Bitín") ? "Bitín" : null;
        string resultado15 = palabraBitin != null ? palabraBitin.PadLeft(10, '*') : "\"Bitín\" no encontrada en el cuento.";
        resultados.Add("15. Rellena la palabra \"Bitín\" a la izquierda con \"*\" hasta tener 10 caracteres:");
        resultados.Add(resultado15);
        resultados.Add("");

        // Reto 16: PadRight() - Rellena la palabra "Nube" encontrada en el cuento
        string palabraNube = cuento.Contains("Nube") ? "Nube" : null;
        string resultado16 = palabraNube != null ? palabraNube.PadRight(12, '-') : "\"Nube\" no encontrada en el cuento.";
        resultados.Add("16. Rellena la palabra \"Nube\" a la derecha con \"-\" hasta tener 12 caracteres:");
        resultados.Add(resultado16);
        resultados.Add("");

        // Reto 17: Trim() - Busca la palabra "firewall" con espacios en el cuento y elimina los espacios
        int idxFirewallTrim = cuento.IndexOf("firewall", StringComparison.OrdinalIgnoreCase);
        string resultado17;
        if (idxFirewallTrim >= 0)
        {
            int inicio = idxFirewallTrim;
            int fin = idxFirewallTrim + "firewall".Length;
            while (inicio > 0 && char.IsWhiteSpace(cuento[inicio - 1])) inicio--;
            while (fin < cuento.Length && char.IsWhiteSpace(cuento[fin])) fin++;
            string fragmento = cuento.Substring(inicio, fin - inicio);
            resultado17 = $"'{fragmento.Trim()}'";
        }
        else
        {
            resultado17 = "\"firewall\" no encontrada en el cuento.";
        }
        resultados.Add("17. Toma un fragmento con espacios extras alrededor de \"firewall\" y elimina los espacios:");
        resultados.Add(resultado17);
        resultados.Add("");

        // Reto 18: TrimStart() - Busca la frase " Mundo binario" en el cuento y elimina solo los espacios iniciales
        int idxMundoBinario = cuento.IndexOf("Mundo binario", StringComparison.OrdinalIgnoreCase);
        string resultado18;
        if (idxMundoBinario > 0)
        {
            int inicio = idxMundoBinario;
            while (inicio > 0 && char.IsWhiteSpace(cuento[inicio - 1])) inicio--;
            string fragmento = cuento.Substring(inicio, "Mundo binario".Length + (idxMundoBinario - inicio));
            resultado18 = $"'{fragmento.TrimStart()}'";
        }
        else
        {
            resultado18 = "\"Mundo binario\" no encontrada en el cuento.";
        }
        resultados.Add("18. Elimina solo los espacios iniciales de la frase \" Mundo binario\" encontrada en el cuento:");
        resultados.Add(resultado18);
        resultados.Add("");

        // Reto 19: TrimEnd() - Busca la frase "Bitín explorador " en el cuento y elimina solo los espacios finales
        int idxBitinExplorador = cuento.IndexOf("Bitín explorador", StringComparison.OrdinalIgnoreCase);
        string resultado19;
        if (idxBitinExplorador >= 0)
        {
            int inicio = idxBitinExplorador;
            int fin = idxBitinExplorador + "Bitín explorador".Length;
            while (fin < cuento.Length && char.IsWhiteSpace(cuento[fin])) fin++;
            string fragmento = cuento.Substring(inicio, fin - inicio);
            resultado19 = $"'{fragmento.TrimEnd()}'";
        }
        else
        {
            resultado19 = "\"Bitín explorador\" no encontrada en el cuento.";
        }
        resultados.Add("19. Elimina solo los espacios finales de la frase \"Bitín explorador \" encontrada en el cuento:");
        resultados.Add(resultado19);
        resultados.Add("");

        // Reto 20: Split() - Divide el cuento en palabras y muestra las primeras 10
        string[] palabras = cuento.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        string resultado20 = palabras.Length > 0 ? string.Join(", ", palabras.Take(10)) : "(No se encontraron palabras en el cuento)";
        resultados.Add("20. Divide el cuento en palabras individuales y muestra las primeras 10:");
        resultados.Add(resultado20);
        resultados.Add("");

        // Reto 21: Equals()
        bool resultado21 = "Nube".Equals("nube");
        resultados.Add("21. Compara si \"Nube\" y \"nube\" son iguales (sensible a mayúsculas/minúsculas):");
        resultados.Add(resultado21 ? "Son iguales." : "No son iguales.");
        resultados.Add("");

        // Reto 22: Compare()
        int resultado22 = string.Compare("Bitín", "Firewall", StringComparison.Ordinal);
        string mensaje22 = resultado22 < 0
            ? "\"Bitín\" va antes que \"Firewall\" alfabéticamente."
            : resultado22 > 0
                ? "\"Firewall\" va antes que \"Bitín\" alfabéticamente."
                : "Ambas palabras son iguales.";
        resultados.Add("22. Compara alfabéticamente \"Bitín\" y \"Firewall\":");
        resultados.Add(mensaje22);
        resultados.Add("");

        // Reto 23: CompareTo()
        int resultado23 = "Nube".CompareTo("Cielo");
        string mensaje23 = resultado23 < 0
            ? "\"Nube\" va antes que \"Cielo\" alfabéticamente (resultado: " + resultado23 + ")."
            : resultado23 > 0
                ? "\"Nube\" va después que \"Cielo\" alfabéticamente (resultado: " + resultado23 + ")."
                : "Ambas palabras son iguales (resultado: 0).";
        resultados.Add("23. Aplica CompareTo() entre \"Nube\" y \"Cielo\" y explica el resultado numérico:");
        resultados.Add(mensaje23);
        resultados.Add("");

        // Reto 24: IsNullOrEmpty()
        string cadenaVacia = "";
        bool resultado24 = string.IsNullOrEmpty(cadenaVacia);
        resultados.Add("24. Declara una cadena vacía y verifica si lo es:");
        resultados.Add(resultado24 ? "La cadena está vacía o es null." : "La cadena NO está vacía.");
        resultados.Add("");

        // Reto 25: IsNullOrWhiteSpace()
        string cadenaEspacios = "   ";
        bool resultado25 = string.IsNullOrWhiteSpace(cadenaEspacios);
        resultados.Add("25. Declara una cadena con solo espacios y valida el resultado:");
        resultados.Add(resultado25 ? "La cadena es null, vacía o solo contiene espacios." : "La cadena contiene otros caracteres.");
        resultados.Add("");

        // Reto 26: ToLower()
        string resultado26 = cuento.ToLower();
        resultados.Add("26. Convierte todo el cuento a minúsculas:");
        resultados.Add(resultado26);
        resultados.Add("");

        // Reto 27: ToUpper()
        string resultado27 = cuento.ToUpper();
        resultados.Add("27. Convierte todo el cuento a mayúsculas:");
        resultados.Add(resultado27);
        resultados.Add("");

        // Reto 28: ToLowerInvariant() - Busca "NUBE" en el cuento y la convierte a minúsculas
        string resultado28;
        var matchNube = Regex.Match(cuento, @"\bNUBE\b", RegexOptions.IgnoreCase);
        if (matchNube.Success)
        {
            string palabraNubeEncontrada = matchNube.Value;
            resultado28 = palabraNubeEncontrada.ToLowerInvariant();
        }
        else
        {
            resultado28 = "\"NUBE\" no encontrada en el cuento.";
        }
                resultados.Add("28. Busca la palabra \"NUBE\" en el cuento y conviértela a minúsculas con ToLowerInvariant():");
        resultados.Add(resultado28);
        resultados.Add("");

        // Reto 29: ToUpperInvariant() - Busca "bitín" en el cuento y la convierte a mayúsculas
        string resultado29;
        var matchBitin = Regex.Match(cuento, @"\bbitín\b", RegexOptions.IgnoreCase);
        if (matchBitin.Success)
        {
            string palabraBitinEncontrada = matchBitin.Value;
            resultado29 = palabraBitinEncontrada.ToUpperInvariant();
        }
        else
        {
            resultado29 = "\"bitín\" no encontrada en el cuento.";
        }
        resultados.Add("29. Busca la palabra \"bitín\" en el cuento y conviértela a mayúsculas con ToUpperInvariant():");
        resultados.Add(resultado29);
        resultados.Add("");

        // Guardar todos los resultados en resultado.txt
        File.WriteAllLines(resultadoPath, resultados);

        // (Opcional) Mostrar mensaje final
        Console.WriteLine("Todos los resultados han sido guardados en resultado.txt");
    }
}