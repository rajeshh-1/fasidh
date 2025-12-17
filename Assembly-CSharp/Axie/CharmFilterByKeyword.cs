using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B91 RID: 2961
	public class CharmFilterByKeyword : DataFilterRule<CharmInfo>
	{
		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06006C54 RID: 27732 RVA: 0x000D9610 File Offset: 0x000D7810
		public override int Priority
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06006C55 RID: 27733 RVA: 0x000E47F4 File Offset: 0x000E29F4
		public override bool IsMatch(CharmInfo info)
		{
			if (string.IsNullOrEmpty(this.keyword))
			{
				return true;
			}
			ItemInfo info2 = info.Item();
			return info2.EngName().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetName2L(info).Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || info2.EngDesc().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetDesc2L(info).Contains(this.keyword, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06006C56 RID: 27734 RVA: 0x000E4874 File Offset: 0x000E2A74
		private string GetName2L(CharmInfo info)
		{
			string result;
			if (this._cacheName2L.TryGetValue(info.Id, out result))
			{
				return result;
			}
			this._cacheName2L[info.Id] = info.Item().LName().WithoutRichText();
			this._cacheDesc2L[info.Id] = info.Item().LDesc().WithoutRichText();
			return this._cacheName2L[info.Id];
		}

		// Token: 0x06006C57 RID: 27735 RVA: 0x000E48EB File Offset: 0x000E2AEB
		private string GetDesc2L(CharmInfo info)
		{
			return this._cacheDesc2L[info.Id];
		}

		// Token: 0x04002BAD RID: 11181
		public string keyword;

		// Token: 0x04002BAE RID: 11182
		private Dictionary<string, string> _cacheName2L = new Dictionary<string, string>();

		// Token: 0x04002BAF RID: 11183
		private Dictionary<string, string> _cacheDesc2L = new Dictionary<string, string>();
	}
}
