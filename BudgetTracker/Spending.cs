using System;

public class Spending
{
	public int Amount { get; set; }
	public string Description { get; set; }
	public DateTime TimeStamp { get; set; }

	public Spending(){ }

	public Spending(int amount, string description)
	{
		Amount = amount;
		Description = description;
		TimeStamp = DateTime.Now;
	}


}
