using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AF8 RID: 2808
	public class AxieFilterByCollection : DataFilterRule<AxieData>
	{
		// Token: 0x170011D9 RID: 4569
		// (get) Token: 0x060068D1 RID: 26833 RVA: 0x000D93CF File Offset: 0x000D75CF
		public override int Priority
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x060068D2 RID: 26834 RVA: 0x000D93D4 File Offset: 0x000D75D4
		public AxieFilterByCollection()
		{
			foreach (string item in AxieFilterByCollection.sListCollectibleTags)
			{
				this.tags.Add(item);
			}
		}

		// Token: 0x060068D3 RID: 26835 RVA: 0x000D9448 File Offset: 0x000D7648
		public override bool IsMatch(AxieData item)
		{
			HashSet<string> hashSet;
			if (!this._cacheTags.TryGetValue(item, out hashSet))
			{
				hashSet = (this._cacheTags[item] = item.GetCollectibleTags());
			}
			if (this.tags.Contains(string.Empty) && hashSet.Count == 0)
			{
				return true;
			}
			if (this.tags.Contains(AxieFilterByCollection.TAG_ALL))
			{
				return true;
			}
			foreach (string item2 in this.tags)
			{
				if (hashSet.Contains(item2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040029BD RID: 10685
		public static readonly List<string> sListCollectibleTags = new List<string>
		{
			"Nightmare",
			"NightmareShiny",
			"AgamoGenesis",
			"Mystic",
			"Summer2022",
			"Shiny2022",
			"Japanese",
			"Xmas2018",
			"Xmas2019",
			"Origin",
			"MeoCorp",
			"MeoCorpII",
			string.Empty
		};

		// Token: 0x040029BE RID: 10686
		public static readonly string TAG_ALL = "all";

		// Token: 0x040029BF RID: 10687
		public HashSet<string> tags = new HashSet<string>();

		// Token: 0x040029C0 RID: 10688
		private Dictionary<AxieData, HashSet<string>> _cacheTags = new Dictionary<AxieData, HashSet<string>>();
	}
}
