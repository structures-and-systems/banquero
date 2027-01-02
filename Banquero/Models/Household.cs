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
    public int NegativeCycles = 0;
    public double Expenses, Income, Savings = 0.0;
    public Tier Tier;
  }

  public enum Tier
  {
    Bankrupt,
    Lower,
    Middle,
    Upper
  }
}