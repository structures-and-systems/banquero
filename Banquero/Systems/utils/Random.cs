using Banquero.Models;

namespace Banquero.Systems.utils
{
  public static class Utils
  {
    public static Tier GetRandomTier(bool _exludeBankrupt)
    {
      Tier[] tiers = Enum.GetValues<Tier>();
      if (_exludeBankrupt)
      {
        tiers = tiers.Where(t => t != Tier.Bankrupt).ToArray();
      }
      return tiers[Random.Shared.Next(tiers.Length)];
    }
  }
}