using Banquero.Components;

namespace Banquero.Models
{
    public sealed class Household : IComponent
    {
        public Household()
        {

        }
        public required int Id { get; }
        public required double Income {get; init}
    }
}