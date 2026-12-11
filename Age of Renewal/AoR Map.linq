<Query Kind="Program">
  <Namespace>Microsoft.VisualBasic.CompilerServices</Namespace>
</Query>

void Main()
{
	Dictionary<string, Zone> lZonesByKey = new();
	var lNodeLines = RelReadLines("Nodes.txt");
	foreach (var lLine in lNodeLines)
	{
		var lTokens = lLine.Split('|');
		if (lTokens.Length<2) continue;
		Zone lZone = new(lTokens[0], lTokens[1], lTokens[2..]);
		lZonesByKey[lZone.Key] = lZone;
	}
	var lEdgeLines = RelReadLines("Edges.txt");
	foreach (var lEdge in lEdgeLines)
	{
		var lTokens = lEdge.Split();
		if (lTokens.Length>=3 && Enum.TryParse(typeof(LinkTag), lTokens[2], true, out object lTag)) {
			new Link(lZonesByKey[lTokens[0]], lZonesByKey[lTokens[1]], (LinkTag)lTag);
		}
		else if (lTokens.Length >=2)
		{
			var lLink = new Link(lZonesByKey[lTokens[0]], lZonesByKey[lTokens[1]]);
		}
	}
	lZonesByKey["MB"].Tags.Add(ZoneTag.Owned);
	var lInitialCosts = GetCosts(lZonesByKey["JT"]);
	lInitialCosts.Where(c => c.Value < 4 && !c.Key.Tags.Contains(ZoneTag.Owned))
	.Select(zone =>
	{
		zone.Key.Tags.Add(ZoneTag.Owned);
		var lCosts = GetCosts(lZonesByKey["JT"]);
		zone.Key.Tags.Remove(ZoneTag.Owned);
		return new { 
			Zone = zone.Key.Name + " " + zone.Value,
			Sum = lCosts.Sum(kv => kv.Value),
			Towers = lCosts.Where(kv => kv.Key.Tags.Contains(ZoneTag.Tower)).Select(c => new { key = c.Key.Key, name = c.Key.Name, cost = c.Value })
		};
	}).OrderBy(res => res.Sum).Dump();
	//foreach (var zone in lInitialCosts.Where(c => c.Value<4).Select(c => c.Key)){
	//	zone.Name.Dump();
	//	zone.Tags.Add(ZoneTag.Owned);
	//	var lCosts = GetCosts(lZonesByKey["JT"]);
	//	lCosts.Where(kv => kv.Key.Tags.Contains(ZoneTag.Tower)).Select(c => new { key = c.Key.Key, name = c.Key.Name, cost = c.Value }).OrderBy(o => o.cost).Dump();
	//	lCosts.Sum(kv => kv.Value).Dump();
	//	zone.Tags.Remove(ZoneTag.Owned);
	//}
	
}

Dictionary<Zone, int> GetCosts(Zone root){
	Dictionary<Zone, int> Costs = new();
	List<Zone> Frontier = new();
	Frontier.Add(root);
	Costs[root] = 0;
	while(Frontier.Count()>0){
		Zone lHere = Frontier.MinBy(f => Costs[f]);
		Frontier.Remove(lHere);
		var lStartCost = Costs[lHere];
		foreach (var path in lHere.Links)
		{
			var lEnd = lHere.Follow(path);
			var lEndCost = lStartCost + path.Cost + lEnd.Cost;
			if (lEndCost < Costs.GetValueOrDefault(lEnd, int.MaxValue)){
				Frontier.Add(lEnd);
				Costs[lEnd] = lEndCost;
			}
		}
	}
	return Costs;
}

enum ZoneTag{
	Forest, 
	Castle, 
	Tower,
	Owned
}
enum LinkTag{
	None,
	River,
	Bridge,
	Nautical
}

readonly record struct Zone
{
	public Zone(string k, string n){
		Key = k;
		Name = n;
	}
	public Zone(string k, string n, IEnumerable<string> tags) : this(k, n){
		foreach (var lTag in tags){
			if (Enum.TryParse(typeof(ZoneTag), lTag, true, out object lZoneTag)){
				Tags = new HashSet<ZoneTag>() { (ZoneTag)lZoneTag };
			}
		}
	}
	public string Name { get; }
	public string Key { get; }
	public HashSet<ZoneTag> Tags {get;} = new HashSet<ZoneTag>();
	public HashSet<Link> Links {get;} = new();
	public int Cost { get { 
		if (Tags.Contains(ZoneTag.Owned)) return 0;
		if (Tags.Contains(ZoneTag.Forest)) return 2;
		return 1;
		}
	}
	public Zone Follow(Link link)
	{
		if (link.Ends.Contains(this)) return link.Ends.Except(new Zone[] {this}).First();
		throw new Exception("unrooted path");
	}
	public override string ToString() => Name;
}
readonly record struct Link
{
	public Link(Zone Start, Zone End, LinkTag tag = LinkTag.None){
		if (Start.Key==End.Key) throw new Exception();
		Ends = new HashSet<Zone>(){Start, End};
		Tag = tag;
		Start.Links.Add(this);
		End.Links.Add(this);
	}
	public IReadOnlySet<Zone> Ends { get; }
	public LinkTag Tag { get; }
	public int Cost => Tag switch {
		LinkTag.River => Ends.All(e=>e.Tags.Contains(ZoneTag.Owned))?0:1,
		_ => 0,
	};
	public override string ToString()
	{
		string s = "";
		if (Tag != LinkTag.None) s = $"({Tag})";
		return string.Join(' ', Ends.Select(e => e.Name));
	}
}

static IEnumerable<string> RelReadLines(string relPath)
	=> File.ReadAllLines(Path.Join(Path.GetDirectoryName(Util.CurrentQueryPath), relPath));