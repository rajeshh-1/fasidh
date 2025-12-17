using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000EE4 RID: 3812
	public class AddressBookData : ResponseData
	{
		// Token: 0x06007B5A RID: 31578 RVA: 0x001134B6 File Offset: 0x001116B6
		public IProfileData GetProfile(string userId)
		{
			if (this.items.ContainsKey(userId))
			{
				return this.items[userId];
			}
			return null;
		}

		// Token: 0x06007B5B RID: 31579 RVA: 0x001134D4 File Offset: 0x001116D4
		public void MergeOld(AddressBookData oldData)
		{
			foreach (KeyValuePair<string, IProfileData> keyValuePair in oldData.items)
			{
				if (!this.items.ContainsKey(keyValuePair.Key))
				{
					this.items[keyValuePair.Key] = keyValuePair.Value;
				}
			}
		}

		// Token: 0x04003644 RID: 13892
		public readonly Dictionary<string, IProfileData> items = new Dictionary<string, IProfileData>();
	}
}
