public class Poussin_CanGrowUp : IAStateCondition
{
	public Poussin_CanGrowUp(bool expected = true) : base(expected)
	{
	}

	protected override bool Test(IABrain brain)
	{
		if (brain is PoussinBrain poussin)
			return poussin.CanGrowUp();

		return false;
	}
}

