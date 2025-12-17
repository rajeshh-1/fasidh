using System;
using System.Collections.Generic;
using System.Linq;

namespace Axie
{
	// Token: 0x02000E66 RID: 3686
	public class StarterAxieInfos : DataDict<StarterAxieInfo>
	{
		// Token: 0x06007980 RID: 31104 RVA: 0x0010E2D8 File Offset: 0x0010C4D8
		protected override void UpdateDict()
		{
			base.UpdateDict();
			this._cacheByItemId = this._items.ToDictionary((StarterAxieInfo item) => item.itemId);
		}

		// Token: 0x06007981 RID: 31105 RVA: 0x0010E310 File Offset: 0x0010C510
		public StarterAxieInfo GetByItemId(string id)
		{
			StarterAxieInfo result;
			this.TryGetByItemId(id, out result);
			return result;
		}

		// Token: 0x06007982 RID: 31106 RVA: 0x0010E328 File Offset: 0x0010C528
		public bool TryGetByItemId(string id, out StarterAxieInfo item)
		{
			if (id == null)
			{
				item = null;
				return false;
			}
			return this._cacheByItemId.TryGetValue(id, out item);
		}

		// Token: 0x0400351B RID: 13595
		private Dictionary<string, StarterAxieInfo> _cacheByItemId;
	}
}
