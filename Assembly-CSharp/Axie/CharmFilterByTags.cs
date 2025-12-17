using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000BA4 RID: 2980
	public class CharmFilterByTags : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C88 RID: 27784 RVA: 0x000E4D74 File Offset: 0x000E2F74
		public override bool IsMatch(CharmInfo item)
		{
			List<string> list = this.tags;
			if (list == null || list.Count != 0)
			{
				List<string> list2 = item.tags;
				if (list2 == null || list2.Count != 0)
				{
					foreach (string item2 in item.tags)
					{
						if (this.tags.Contains(item2))
						{
							return true;
						}
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x04002BB9 RID: 11193
		public List<string> tags = new List<string>();
	}
}
