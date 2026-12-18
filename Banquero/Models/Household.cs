using Banquero.Components;

namespace Banquero.Models
{
    public sealed class Household : IComponent
    {
        public Household()
        {
            // TODO: seed the properties
        }
        public required int Id { get; init; }
        public required double Expenses { get; set; }
        public required double Income { get; set; }
        public required double Savings { get; set; }
        public Tier Tier { get; set; }
    }

    public enum Tier
    {
        Lower,
        Middle,
        Upper,
        Bankrupt
    }
}