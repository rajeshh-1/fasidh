using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200098E RID: 2446
	[Serializable]
	public class AbilityCardFilterParams
	{
		// Token: 0x060062E6 RID: 25318 RVA: 0x000C4058 File Offset: 0x000C2258
		private void InitCacheIfNeed()
		{
			if (this.isCacheInitted)
			{
				return;
			}
			this.isCacheInitted = true;
			this.allClasses = GameDefines.AxieClasses;
			this.allParts = GameDefines.AxieParts;
			foreach (string s in GameDefines.DisplayableAttributes)
			{
				string item = s.SnakeCase().Split('_', StringSplitOptions.None)[0].ToTitleCase();
				if (!this.allAttributes.Contains(item))
				{
					this.allAttributes.Add(item);
				}
			}
			this.allAttributes.Remove("Unplayable");
		}

		// Token: 0x060062E7 RID: 25319 RVA: 0x000C4108 File Offset: 0x000C2308
		public int GetTotalFiltersApply()
		{
			this.InitCacheIfNeed();
			int num = 0;
			if (this.classes != null && this.classes.Count > 0)
			{
				num++;
			}
			if (this.parts != null && this.parts.Count > 0)
			{
				num++;
			}
			if (this.attributes != null && this.attributes.Count > 0)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060062E8 RID: 25320 RVA: 0x000C416C File Offset: 0x000C236C
		public bool IsMatched(CardInfo cardInfo)
		{
			this.InitCacheIfNeed();
			if (this.classes != null && !((this.classes.Count == 0) ? this.allClasses : this.classes).Contains(cardInfo.partClass))
			{
				return false;
			}
			if (this.parts != null && !((this.parts.Count == 0) ? this.allParts : this.parts).Contains(cardInfo.partType))
			{
				return false;
			}
			if (this.attributes != null)
			{
				bool flag = false;
				List<string> list = (this.attributes.Count == 0) ? this.allAttributes : this.attributes;
				foreach (string s in cardInfo.attributes)
				{
					string item = s.SnakeCase().Split('_', StringSplitOptions.None)[0].ToTitleCase();
					if (list.Contains(item))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040024DE RID: 9438
		public List<AxieClass> classes;

		// Token: 0x040024DF RID: 9439
		public List<PartType> parts;

		// Token: 0x040024E0 RID: 9440
		public List<string> attributes;

		// Token: 0x040024E1 RID: 9441
		private bool isCacheInitted;

		// Token: 0x040024E2 RID: 9442
		private List<AxieClass> allClasses = new List<AxieClass>();

		// Token: 0x040024E3 RID: 9443
		private List<PartType> allParts = new List<PartType>();

		// Token: 0x040024E4 RID: 9444
		private List<string> allAttributes = new List<string>();
	}
}
