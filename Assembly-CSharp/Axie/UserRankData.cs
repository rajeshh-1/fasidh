using System;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x0200110D RID: 4365
	public class UserRankData : DataDict<UserRank>
	{
		// Token: 0x0600846F RID: 33903 RVA: 0x00131BD0 File Offset: 0x0012FDD0
		public void ProcessRank(string myUserId)
		{
			this.yourRank = base.Get(myUserId);
			if (this.yourRank != null)
			{
				this._items.Remove(this.yourRank);
			}
			this._items.Sort((UserRank entry1, UserRank entry2) => entry1.topRank.CompareTo(entry2.topRank));
		}

		// Token: 0x04003E05 RID: 15877
		[JsonIgnore]
		public UserRank yourRank;
	}
}
