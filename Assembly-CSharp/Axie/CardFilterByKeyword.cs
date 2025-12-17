using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B63 RID: 2915
	public class CardFilterByKeyword : DataFilterRule<CardInfo>
	{
		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06006B6D RID: 27501 RVA: 0x000D9610 File Offset: 0x000D7810
		public override int Priority
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06006B6E RID: 27502 RVA: 0x000E1940 File Offset: 0x000DFB40
		public override bool IsMatch(CardInfo cardInfo)
		{
			return string.IsNullOrEmpty(this.keyword) || cardInfo.EngName().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetName2L(cardInfo).Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || cardInfo.EngDesc().Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || this.GetDesc2L(cardInfo).Contains(this.keyword, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06006B6F RID: 27503 RVA: 0x000E19B8 File Offset: 0x000DFBB8
		private string GetName2L(CardInfo cardInfo)
		{
			string result;
			if (this._cacheName2L.TryGetValue(cardInfo.Id, out result))
			{
				return result;
			}
			CardVisualInfo visualInfo = cardInfo.GetVisualInfo(null, 0);
			this._cacheName2L[cardInfo.Id] = visualInfo.lName.WithoutRichText();
			this._cacheDesc2L[cardInfo.Id] = visualInfo.lDesc.WithoutRichText();
			return this._cacheName2L[cardInfo.Id];
		}

		// Token: 0x06006B70 RID: 27504 RVA: 0x000E1A2E File Offset: 0x000DFC2E
		private string GetDesc2L(CardInfo cardInfo)
		{
			return this._cacheDesc2L[cardInfo.Id];
		}

		// Token: 0x04002B31 RID: 11057
		public string keyword;

		// Token: 0x04002B32 RID: 11058
		private Dictionary<string, string> _cacheName2L = new Dictionary<string, string>();

		// Token: 0x04002B33 RID: 11059
		private Dictionary<string, string> _cacheDesc2L = new Dictionary<string, string>();
	}
}
