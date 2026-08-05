using System.Globalization;

namespace ExamenDeveloper.Utils
{
    
    public class MoneyParts
    {
        private static readonly int[] Denominations = new int[]
          {
        5, 10, 20, 50, 100, 200, 500, 1000, 2000, 5000, 10000, 20000
          };

        // Método principal que recibe el monto como string y devuelve todas las combinaciones posibles
        public List<List<decimal>> build(string amount)
        {
            if (string.IsNullOrWhiteSpace(amount))
                return new List<List<decimal>>();

            // Permite tanto "10.50" como "10,50"
            amount = amount.Trim().Replace(',', '.');
            if (!decimal.TryParse(amount, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed))
                return new List<List<decimal>>();
            if (parsed < 0)
                return new List<List<decimal>>();

            int target = (int)Math.Round(parsed * 100m, MidpointRounding.AwayFromZero);

            var resultsInCents = new List<List<int>>();
            var current = new List<int>();

            GenerateCombinations(target, 0, current, resultsInCents);

            // Convertimos de céntimos a soles
            return resultsInCents
                .Select(combo => combo.Select(c => c / 100m).ToList())
                .ToList();
        }

        // Algoritmo recursivo para generar combinaciones
        private void GenerateCombinations(int remaining, int startIndex, List<int> current, List<List<int>> results)
        {
            if (remaining == 0)
            {
                results.Add(new List<int>(current));
                return;
            }

            for (int i = startIndex; i < Denominations.Length; i++)
            {
                int d = Denominations[i];
                if (d > remaining) break;

                current.Add(d);
                GenerateCombinations(remaining - d, i, current, results); // Permite repetir denominación
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}
