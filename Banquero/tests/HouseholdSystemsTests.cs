using Banquero.Config;
using Banquero.Models;
using Banquero.Systems;

namespace Banquero.Tests
{
  public class HouseholdSystemsTests
  {
    private const int TierCycle = 2;

    [Fact]
    public void Resolve_NegativeSavings_IncrementsNegativeCycles()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Middle, income: 0, expenses: 10, savings: 0);

      systems.Resolve(household);

      Assert.Equal(1, household.NegativeCycles);
      Assert.Equal(Tier.Middle, household.Tier);
    }

    [Fact]
    public void Resolve_PositiveSavings_ResetsNegativeCycles()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Middle, income: 500, expenses: 100, savings: 0, negativeCycles: TierCycle);

      systems.Resolve(household);

      Assert.Equal(0, household.NegativeCycles);
    }

    [Fact]
    public void Resolve_TooManyNegativeCycles_FallsOneTier()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Middle, income: 0, expenses: 10, savings: 0, negativeCycles: TierCycle);

      systems.Resolve(household);

      Assert.Equal(Tier.Lower, household.Tier);
    }

    [Fact]
    public void Resolve_LowerHouseholdWithTooManyNegativeCycles_GoesBankrupt()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Lower, income: 0, expenses: 10, savings: 0, negativeCycles: TierCycle);

      systems.Resolve(household);

      Assert.Equal(Tier.Bankrupt, household.Tier);
    }

    [Fact]
    public void Resolve_BankruptHousehold_StaysBankrupt()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Bankrupt, income: 500, expenses: 100, savings: 0);

      systems.Resolve(household);

      Assert.Equal(Tier.Bankrupt, household.Tier);
      Assert.Equal(0, household.Savings);
    }

    [Fact]
    public void Resolve_SavingsAboveThreshold_RisesOneTier()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Middle, income: 500, expenses: 100, savings: 0);

      systems.Resolve(household);

      Assert.Equal(Tier.Upper, household.Tier);
    }

    [Fact]
    public void Resolve_UpperHousehold_DoesNotRise()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Upper, income: 500, expenses: 100, savings: 0);

      systems.Resolve(household);

      Assert.Equal(Tier.Upper, household.Tier);
    }

    [Fact]
    public void Resolve_PositiveSavingsAfterNegativeStreak_DoesNotFall()
    {
      var systems = CreateSystems();
      var household = CreateHousehold(Tier.Middle, income: 150, expenses: 100, savings: 0, negativeCycles: TierCycle + 1);

      systems.Resolve(household);

      Assert.Equal(Tier.Middle, household.Tier);
      Assert.Equal(0, household.NegativeCycles);
    }

    private static HouseholdSystems CreateSystems()
    {
      return new HouseholdSystems(new HouseholdSettings { TierCycle = TierCycle, IncomeFactor = 1 });
    }

    private static Household CreateHousehold(Tier tier, double income, double expenses, double savings, int negativeCycles = 0)
    {
      var household = new Household(1)
      {
        Tier = tier,
        Income = income,
        Expenses = expenses,
        Savings = savings,
        NegativeCycles = negativeCycles
      };
      return household;
    }
  }
}
