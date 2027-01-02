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
      HouseholdSettings _householdSettings = _settings.Household;
      _householdEntities = new int[_numberOfEntities];
      _households = new ComponentStore<Household>();
      _hs = new HouseholdSystems(_householdSettings);
      _totalCycles = _settings.World.TotalCycles;
      InitHouseholds(_numberOfEntities);
    }
    public void Start()
    {
      for (int cycle = 0; cycle < _totalCycles; cycle++)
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
      for (int i = 0; i < _householdEntities.Length; i++)
      {
        Household _h = _households.GetById(_householdEntities[i]);
        _hs.Resolve(_h);
      }
    }

    private void InitHouseholds(int NumberOfEntities)
    {
      // Init household entities and store
      for (int i = 0; i < NumberOfEntities; i++)
      {
        _householdEntities[i] = i;
        _households.Add(new Household(i));
      }

      foreach (int _id in _householdEntities)
      {
        Household _h = _households.GetById(_id);
        Console.WriteLine($"Household {_h.Id} initialised.");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
        Console.WriteLine($"Tier: {_h.Tier}");
      }
    }
    private void LogStats()
    {
      foreach (int _id in _householdEntities)
      {
        Household _h = _households.GetById(_id);
        Console.WriteLine($"Household {_h.Id} stats:");
        Console.WriteLine($"Income: {_h.Income}");
        Console.WriteLine($"Expenses: {_h.Expenses}");
        Console.WriteLine($"Savings: {_h.Savings}");
        Console.WriteLine($"Tier: {_h.Tier}");
      }
    }
    private readonly int _totalCycles;
    private readonly int[] _householdEntities;
    private readonly ComponentStore<Household> _households;
    private readonly HouseholdSystems _hs;
  }
}