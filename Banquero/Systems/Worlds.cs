using Banquero.Components;
using Banquero.Config;
using Banquero.Models;

namespace Banquero.Systems
{
  public sealed class SimpleWorld
  {
    public SimpleWorld(AppSettings _settings)
    {
      int _numberOfEntities = _settings.World.NumberOfEntities;
      int _totalCycles = _settings.World.TotalCycles;
      int _tierCycle = _settings.Household.TierCycle;
      int _incomeFactor = _settings.Household.IncomeFactor;

      HouseholdEntities = new int[_numberOfEntities];
      Households = new ComponentStore<Household>();
      HS = new HouseholdSystems(_tierCycle, _incomeFactor);
      TotalCycles = _totalCycles;
      InitHouseholds(_numberOfEntities);
    }
    public void Start()
    {
      for (int cycle = 0; cycle < TotalCycles; cycle++)
      {
        Step();
      }
    }
    public void End()
    {
      LogStats();
    }
    /// <summary>
    /// This is where everything "happens".
    /// <br/>
    /// We will execute the systems here to operate on our data.
    /// </summary>
    public void Step()
    {
      for (int i = 0; i < HouseholdEntities.Length; i++)
      {
        Household _h = Households.GetById(HouseholdEntities[i]);
        HS.Resolve(_h);
      }
    }

    private void InitHouseholds(int NumberOfEntities)
    {
      // Init household entities and store
      for (int i = 0; i < NumberOfEntities; i++)
      {
        HouseholdEntities[i] = i;
        Households.Add(new Household(i));
      }

      foreach (int _id in HouseholdEntities)
      {
        Household _h = Households.GetById(_id);
        Console.WriteLine($"Household {_h.Id} initialised.");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
        Console.WriteLine($"Tier: {_h.Tier}");
      }
    }
    private void LogStats()
    {
      foreach (int _id in HouseholdEntities)
      {
        Household _h = Households.GetById(_id);
        Console.WriteLine($"Household {_h.Id} stats:");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
        Console.WriteLine($"Tier: {_h.Tier}");
      }
    }
    private readonly int TotalCycles;
    private readonly int[] HouseholdEntities;
    private readonly ComponentStore<Household> Households;
    private readonly HouseholdSystems HS;
  }
}