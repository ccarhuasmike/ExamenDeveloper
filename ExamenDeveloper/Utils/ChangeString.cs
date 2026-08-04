namespace ExamenDeveloper.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ChangeString
    {
        private static readonly char[] Alfabeto =
        {
        'a','b','c','d','e','f','g','h','i','j','k','l','m','n','ñ','o',
        'p','q','r','s','t','u','v','w','x','y','z'
    };

        private static readonly Dictionary<char, char> Mapa = CrearMapa();

        public string build(string input)
        {
            if (input == null) return string.Empty;

            var sb = new StringBuilder(input.Length);

            foreach (char c in input)
            {
                char lower = char.ToLower(c);

                if (Mapa.TryGetValue(lower, out char siguiente))
                {
                    // conservar mayúsculas/minúsculas
                    sb.Append(char.IsUpper(c) ? char.ToUpper(siguiente) : siguiente);
                }
                else
                {
                    // números, espacios, símbolos, etc.
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private static Dictionary<char, char> CrearMapa()
        {
            var map = new Dictionary<char, char>();

            for (int i = 0; i < Alfabeto.Length; i++)
            {
                char actual = Alfabeto[i];
                char siguiente = (i == Alfabeto.Length - 1) ? Alfabeto[0] : Alfabeto[i + 1];
                map[actual] = siguiente;
            }

            return map;
        }
    }
}
