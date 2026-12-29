using Banquero.Components;
using Banquero.Systems.utils;

namespace Banquero.Models
{
    public sealed class Household : IComponent
    {
        public Household(int _id)
        {
            Id = _id;
            Tier = Utils.GetRandomTier(true);
            Expenses = Random.Shared.NextDouble() * 1000;
            Income = Random.Shared.NextDouble() * 1000;
            Savings = Random.Shared.NextDouble() * 1000;
        }
        public int Id { get; init; }
        public Tier Tier { get; set; }
        public double Expenses { get; set; }
        public double Income { get; set; }
        public double Savings { get; set; } = 0.0;
    }

    public enum Tier
    {
        Lower,
        Middle,
        Upper,
        Bankrupt
    }
}