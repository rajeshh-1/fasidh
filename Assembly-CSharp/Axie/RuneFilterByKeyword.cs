using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000C57 RID: 3159
	public class RuneFilterByKeyword : DataFilterRule<RuneInfo>
	{
		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x0600701F RID: 28703 RVA: 0x000D9610 File Offset: 0x000D7810
		public override int Priority
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06007020 RID: 28704 RVA: 0x000F218C File Offset: 0x000F038C
		public override bool IsMatch(RuneInfo info)
		{
			if (string.IsNullOrEmpty(this.keyword))
			{
				return true;
			}
			ItemInfo info2 = info.Item();
			return info2.EngName().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetName2L(info).Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || info2.EngDesc().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetDesc2L(info).Contains(this.keyword, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06007021 RID: 28705 RVA: 0x000F220C File Offset: 0x000F040C
		private string GetName2L(RuneInfo info)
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

		// Token: 0x06007022 RID: 28706 RVA: 0x000F2283 File Offset: 0x000F0483
		private string GetDesc2L(RuneInfo info)
		{
			return this._cacheDesc2L[info.Id];
		}

		// Token: 0x04002E56 RID: 11862
		public string keyword;

		// Token: 0x04002E57 RID: 11863
		private Dictionary<string, string> _cacheName2L = new Dictionary<string, string>();

		// Token: 0x04002E58 RID: 11864
		private Dictionary<string, string> _cacheDesc2L = new Dictionary<string, string>();
	}
}
