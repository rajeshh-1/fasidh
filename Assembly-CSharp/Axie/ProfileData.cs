using System;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Axie
{
	// Token: 0x02000F29 RID: 3881
	public class ProfileData : IProfileData
	{
		// Token: 0x06007CB4 RID: 31924 RVA: 0x00116220 File Offset: 0x00114420
		public string GetSeedPhraseAddress()
		{
			List<RoninAddress> list = this.addresses;
			if (list != null && list.Count > 0)
			{
				RoninAddress roninAddress = this.addresses.FirstOrDefault((RoninAddress addr) => addr.type == "seedphrase");
				if (roninAddress != null)
				{
					return roninAddress.address;
				}
			}
			return this.roninAddress;
		}

		// Token: 0x06007CB5 RID: 31925 RVA: 0x00116280 File Offset: 0x00114480
		public string GetMPCAddress()
		{
			List<RoninAddress> list = this.addresses;
			if (list != null && list.Count > 0)
			{
				RoninAddress roninAddress = this.addresses.FirstOrDefault((RoninAddress addr) => addr.type == "mpc");
				if (roninAddress != null)
				{
					return roninAddress.address;
				}
			}
			return null;
		}

		// Token: 0x06007CB6 RID: 31926 RVA: 0x001162DC File Offset: 0x001144DC
		public bool ReloadLevel()
		{
			int num = this.level;
			UserItem userItem = GameServerAPI.UserItems.Find("exp");
			DataSystem instance = Locator<DataSystem>.Instance;
			if (userItem == null || instance == null)
			{
				this.level = 1;
			}
			else
			{
				int totalExp = (userItem != null) ? userItem.quantity : 0;
				ExpLevelInfos.LevelProgress levelProgress = Locator<DataSystem>.Instance.Get<ExpLevelInfos>(null).GetLevelProgress(totalExp);
				if (((levelProgress != null) ? levelProgress.curLevelInfo : null) == null || ((levelProgress != null) ? levelProgress.nextLevelInfo : null) == null)
				{
					return false;
				}
				this.level = levelProgress.curLevelInfo.level;
			}
			return this.level != num;
		}

		// Token: 0x04003775 RID: 14197
		public int level = 1;

		// Token: 0x04003776 RID: 14198
		public string roninAddress;

		// Token: 0x04003777 RID: 14199
		public int craftingLevel;

		// Token: 0x04003778 RID: 14200
		public int timesOfNameChanged;

		// Token: 0x04003779 RID: 14201
		public long banUntil;

		// Token: 0x0400377A RID: 14202
		public long lastOnline;

		// Token: 0x0400377B RID: 14203
		public bool isScholar;

		// Token: 0x0400377C RID: 14204
		public List<RoninAddress> addresses;
	}
}
