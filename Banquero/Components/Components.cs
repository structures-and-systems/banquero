
namespace Banquero.Components
{
    /// <summary>
    /// Generic Component interface.
    /// <br/>
    /// Specifying the minimum required fields for components.
    /// </summary>
    public interface IComponent
    {
        // This might cause indirection later when I read back the code.
        // I just abstracted the sample component (Borrower) to a generic interface.
        // 06 Dec 2026
        int Id { get; }
    }

    public sealed class ComponentStore<TComponent> where TComponent : IComponent
    {
        /// <summary>
        /// Stores and manages components of a specific type.
        /// </summary>
        public ComponentStore()
        {
            // TODO: placeholder
        }
        public IReadOnlyCollection<TComponent> Components => _components.Values;
        public void Add(TComponent NewComponent)
        {
            if (!_components.TryAdd(NewComponent.Id, NewComponent))
            {
                throw new InvalidOperationException($"Compoent {NewComponent.Id} already exists.");
            }
        }
        public TComponent Get(int componentId)
        {
            if (_components.TryGetValue(componentId, out var component))
            {
                return component;
            }
            throw new KeyNotFoundException($"Component {componentId} not found.");
        }

        public void Remove(int componentId)
        {
            // TODO
        }

        private readonly Dictionary<int, TComponent> _components = [];
    }
}
