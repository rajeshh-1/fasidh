using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000AFF RID: 2815
	public class AxieFilterByKeyword : DataFilterRule<AxieData>
	{
		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x060068EC RID: 26860 RVA: 0x000D98CB File Offset: 0x000D7ACB
		public override int Priority
		{
			get
			{
				return 99;
			}
		}

		// Token: 0x060068ED RID: 26861 RVA: 0x000D98D0 File Offset: 0x000D7AD0
		public override bool IsMatch(AxieData data)
		{
			return string.IsNullOrEmpty(this.keyword) || this.GetName(data).Contains(this.keyword, StringComparison.OrdinalIgnoreCase) || data.id.ToString().Contains(this.keyword);
		}

		// Token: 0x060068EE RID: 26862 RVA: 0x000D9920 File Offset: 0x000D7B20
		private string GetName(AxieData data)
		{
			string result;
			if (!this._cacheNames.TryGetValue(data.Id, out result))
			{
				result = (this._cacheNames[data.Id] = data.Name());
			}
			return result;
		}

		// Token: 0x040029CA RID: 10698
		public string keyword;

		// Token: 0x040029CB RID: 10699
		private Dictionary<string, string> _cacheNames = new Dictionary<string, string>();
	}
}
