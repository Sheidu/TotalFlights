using TotalFlights.DTOs;
using TotalFlights.Exceptions;
using TotalFlights.Interfaces;

namespace TotalFlights.Services
{
    public class CalculateService : ICalculate
    {
        public ItemDTO CalculatePath(List<ItemDTO> allPairs)
        {
            var allSources = allPairs.Select(pair => pair.SourceCode).ToList();
            var allDestinations = allPairs.Select(pair => pair.DestinationCode).ToList();

            var emptyCodes = allPairs.Where(s => string.IsNullOrWhiteSpace(s.SourceCode) || string.IsNullOrWhiteSpace(s.DestinationCode)).ToList();
            if (emptyCodes.Count > 0)
            {
                throw new InvalidOperationException($"Empty source or destination codes found in pairs: {string.Join(", ", emptyCodes.Select(p => $"({p.SourceCode}, {p.DestinationCode})"))}");
            }

            var duplicatesStarts = allSources.GroupBy(s => s).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            if (duplicatesStarts.Count > 0)
            {
                throw new InvalidOperationException($"Duplicate starts found: {string.Join(", ", duplicatesStarts)}");
            }

            var duplicatesEnds = allDestinations.GroupBy(d => d).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            if (duplicatesEnds.Count > 0)
            {
                throw new InvalidOperationException($"Duplicate ends found: {string.Join(", ", duplicatesEnds)}");
            }

            var uniqueStarts = allSources.Where(s => !allDestinations.Contains(s)).ToList();

            var result = new List<ItemDTO>();
            var paths = new Dictionary<string, string>();

            foreach (var start in uniqueStarts)
            {                
                result.Add(new ItemDTO { SourceCode = start, DestinationCode = FindPath(paths, allPairs, start) });
            }

            if (result.Count == 0)
            {
                throw new FlightNotFoundException("No valid flight path found.");
            }

            if (result.Count > 1)
            {
                throw new InvalidOperationException("Multiple valid flight paths found.");
            }

            if (paths.Count != allPairs.Count)
            {
                throw new InvalidOperationException("The number of unique flight paths does not match the number of provided pairs.");
            }

            return result[0];
        }

        /// <summary>
        /// Traverses source and destination pairs from the specified starting code.
        /// </summary>
        /// <param name="paths">The dictionary that maps source codes to destination codes.</param>
        /// <param name="allPairs">The item pairs used to identify source and destination codes.</param>
        /// <param name="start">The source code from which to begin traversal.</param>
        /// <returns>The destination code reached during traversal.</returns>
        private string FindPath(Dictionary<string, string> paths, List<ItemDTO> allPairs, string start)
        {
            var end = allPairs.FirstOrDefault(p => p.SourceCode == start);
            var trueEnd = end;
            var nextStart = start;
            while (end != null)
            {
                paths[nextStart] = end.DestinationCode;
                trueEnd = end;
                nextStart = end.DestinationCode;
                end = allPairs.FirstOrDefault(p => p.SourceCode == nextStart);
            }

            if (trueEnd == null)
            {
                throw new FlightNotFoundException("No valid flight path found.");
            }

            return trueEnd.DestinationCode;
        }
    }
}