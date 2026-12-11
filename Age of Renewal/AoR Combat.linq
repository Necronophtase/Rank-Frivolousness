<Query Kind="Program" />

void Main()
{
	
}

public void Attack(List<Unit> Attackers, List<Unit> Defenders){
	
}

//The formula that converts initial Might totals into multipliers for each side. 
//The specifics of this formula haven't been established, beyond it going to 0 
// for a side that's outmatched by a factor of 4, and it being symmetrical.
public (double, double) LanchesterAdjustment(double A, double B)
{
	//Base 4 logarithm of the Might ratio is 0 when the match is even, and +/-1 when the ratio is off by x4
	double OutmatchFactor = Math.Log(A / B, 4);
	//clamp these to be non-negative
	return (Math.Max(1 + OutmatchFactor, 0), Math.Max(1 - OutmatchFactor, 0));
}

#region enums
public enum Weapon{
	Bow, Lance, Tome, Axe, Dagger, Sword
}

public bool WeaponTargets(Weapon attacker, Unit u)
	=> attacker switch
	{
		Weapon.Bow => u.Tags.Contains(Tag.Flying),
		Weapon.Lance => u.Weapon == Weapon.Sword || u.Weapon == Weapon.Tome,
		Weapon.Tome => false, //Not implementing the nested set of tome agressions yet
		Weapon.Axe => u.Weapon == Weapon.Lance || u.Weapon == Weapon.Dagger,
		Weapon.Dagger => u.Tags.Contains(Tag.Juicy),
		Weapon.Sword => u.Weapon == Weapon.Axe || u.Weapon == Weapon.Bow,
		_ => throw new Exception("invalid unit!")
	};

public enum Role{
	Skirmisher, Mage, Cavalry, Infantry, Ranged
}


public enum Tag{
	Mounted, Flying, Heavy, Juicy
}

public class Unit{
	public Weapon Weapon {get; set;}
	public Role MainRole {get; set;}
	public Role? HalfRole {get; set;}
	public HashSet<Tag> Tags {get; set;}
	public double Might {get; set;}
	public int WoundsTaken {get; set;}
}
public class MightPools{
	// post-Lanchester but without the Roles
	public double BaseBrute { get; set; }
	public Dictionary<Role, double> Roles { get;} = new();
	public Dictionary<Weapon, double> Weapons {get;} = new();

	public static Dictionary<Weapon, List<Weapon>> WeaponSupression = new()
	{
		[Weapon.Bow] = { Weapon.Dagger, Weapon.Lance },
		[Weapon.Lance] = { Weapon.Sword, Weapon.Tome },
		[Weapon.Tome] = { Weapon.Bow, Weapon.Axe },
		[Weapon.Axe] = { Weapon.Lance, Weapon.Dagger },
		[Weapon.Dagger] = { Weapon.Tome, Weapon.Sword },
		[Weapon.Sword] = { Weapon.Axe, Weapon.Bow },
	};
	public static Dictionary<Role, (Role main, Role spill)> RoleSuppression = new()
	{
		[Role.Skirmisher] = (Role.Ranged, Role.Mage),
		[Role.Mage] = (Role.Infantry, Role.Ranged),
		[Role.Ranged] = (Role.Cavalry, Role.Infantry),
		[Role.Infantry] = (Role.Skirmisher, Role.Cavalry),
		[Role.Cavalry] = (Role.Mage, Role.Skirmisher),
	};

	//returns a new MightPools representing Victim has left after I take a bite
	public MightPools Oppress(MightPools Victim){
		MightPools Result = new(){BaseBrute = Victim.BaseBrute};
		foreach ((Role role, double mt) in this.Roles){
			var targets = RoleSuppression[role];
			double EffMt = 0;
			if (Victim.Roles.TryGetValue(targets.main, out var TargetMt)){
				double CancelledMt = TargetMt - mt;
				if (CancelledMt<0) EffMt = CancelledMt * (-2.0/3.0);
				
			}
		}
	}
}
#endregion

#region constants
// amount of (adjusted) Might required to deal one wound per round.
// The real value of this constant is hidden until the postgame; this is a hypothetical value.
public const double WoundThreshold = 10; 
#endregion
