using Banquero.Models;

namespace Banquero.Components
{
    public sealed class ComponentStore
    {
        private readonly Dictionary<int, Borrower> _borrowers = [];

        public IReadOnlyCollection<Borrower> Borrowers => _borrowers.Values;

        public void Add(Borrower borrower)
        {
            if (!_borrowers.TryAdd(borrower.Id, borrower))
            {
                throw new InvalidOperationException($"Borrower {borrower.Id} already exists.");
            }
        }
    }
}
