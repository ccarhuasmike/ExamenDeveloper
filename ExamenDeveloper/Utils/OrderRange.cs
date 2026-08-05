namespace ExamenDeveloper.Utils
{
    public class OrderRange
    {
        // Devuelve:
        // Pares -> pares ordenados ascendente
        // Impares  -> impares ordenados ascendente
        public (List<int> Pares, List<int> Impares) build(IEnumerable<int> input)
        {
            if (input == null)
                return (new List<int>(), new List<int>());

            var pares = input
                .Where(n => n > 0 && n % 2 == 0)
                .OrderBy(n => n)
                .ToList();

            var impares = input
                .Where(n => n > 0 && n % 2 != 0)
                .OrderBy(n => n)
                .ToList();

            return (pares, impares);
        }
    }
}
