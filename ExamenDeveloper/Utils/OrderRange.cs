namespace ExamenDeveloper.Utils
{
    public class OrderRange
    {
        // Devuelve:
        // Even -> pares ordenados ascendente
        // Odd  -> impares ordenados ascendente
        public (List<int> Even, List<int> Odd) build(IEnumerable<int> input)
        {
            if (input == null)
                return (new List<int>(), new List<int>());

            var even = input
                .Where(n => n > 0 && n % 2 == 0)
                .OrderBy(n => n)
                .ToList();

            var odd = input
                .Where(n => n > 0 && n % 2 != 0)
                .OrderBy(n => n)
                .ToList();

            return (even, odd);
        }
    }
}
