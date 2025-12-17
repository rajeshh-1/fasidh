using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000DE0 RID: 3552
	public class BaseCardInfo : TooltipRefInfo
	{
		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06007894 RID: 30868 RVA: 0x0010D50B File Offset: 0x0010B70B
		[JsonIgnore]
		public ReadOnlyCollection<string> Tags
		{
			get
			{
				List<string> list = this.tags;
				if (list == null)
				{
					return null;
				}
				return list.AsReadOnly();
			}
		}

		// Token: 0x0400333F RID: 13119
		public int attack;

		// Token: 0x04003340 RID: 13120
		public int defense;

		// Token: 0x04003341 RID: 13121
		public int healing;

		// Token: 0x04003342 RID: 13122
		public string abilityId;

		// Token: 0x04003343 RID: 13123
		public AttackType attackType;

		// Token: 0x04003344 RID: 13124
		public AbilityType abilityType;

		// Token: 0x04003345 RID: 13125
		[DefaultValue(true)]
		public bool collectionDisplay = true;

		// Token: 0x04003346 RID: 13126
		[CSVIgnore]
		[JsonProperty("tags")]
		public List<string> tags = new List<string>();
	}
}
