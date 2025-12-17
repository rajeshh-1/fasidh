using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000E5C RID: 3676
	public class RuneInfos : DataDict<RuneInfo>
	{
		// Token: 0x0600796B RID: 31083 RVA: 0x0010E1A4 File Offset: 0x0010C3A4
		protected override void UpdateDict()
		{
			base.UpdateDict();
			this._upgradeRefRunes.Clear();
			foreach (RuneInfo runeInfo in this._items)
			{
				if (!string.IsNullOrEmpty(runeInfo.upgradeRefId))
				{
					List<RuneInfo> list;
					if (!this._upgradeRefRunes.TryGetValue(runeInfo.upgradeRefId, out list))
					{
						list = (this._upgradeRefRunes[runeInfo.upgradeRefId] = new List<RuneInfo>());
					}
					list.Add(runeInfo);
				}
			}
		}

		// Token: 0x0600796C RID: 31084 RVA: 0x0010E244 File Offset: 0x0010C444
		public bool TryGetRunesWithUpgradeRef(string upgradeRefId, out List<RuneInfo> list)
		{
			return this._upgradeRefRunes.TryGetValue(upgradeRefId, out list);
		}

		// Token: 0x040034F5 RID: 13557
		private Dictionary<string, List<RuneInfo>> _upgradeRefRunes = new Dictionary<string, List<RuneInfo>>();
	}
}
