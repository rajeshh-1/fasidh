using System;
using System.Linq;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F26 RID: 3878
	public class IProfileData : ResponseData, IRankTier
	{
		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x06007C9C RID: 31900 RVA: 0x00115FA3 File Offset: 0x001141A3
		// (set) Token: 0x06007C9D RID: 31901 RVA: 0x00115FAB File Offset: 0x001141AB
		public string userID { get; set; }

		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06007C9E RID: 31902 RVA: 0x00115FB4 File Offset: 0x001141B4
		// (set) Token: 0x06007C9F RID: 31903 RVA: 0x00115FBC File Offset: 0x001141BC
		public string name { get; set; }

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06007CA0 RID: 31904 RVA: 0x00115FC5 File Offset: 0x001141C5
		// (set) Token: 0x06007CA1 RID: 31905 RVA: 0x00115FCD File Offset: 0x001141CD
		public string avatar { get; set; } = "0;0";

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06007CA2 RID: 31906 RVA: 0x00115FD6 File Offset: 0x001141D6
		// (set) Token: 0x06007CA3 RID: 31907 RVA: 0x00115FDE File Offset: 0x001141DE
		public SeasonRank rank { get; set; }

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06007CA4 RID: 31908 RVA: 0x00115FE7 File Offset: 0x001141E7
		// (set) Token: 0x06007CA5 RID: 31909 RVA: 0x00115FEF File Offset: 0x001141EF
		public int tier { get; set; } = 4;

		// Token: 0x06007CA6 RID: 31910 RVA: 0x00115FF8 File Offset: 0x001141F8
		public IProfileData fixTier()
		{
			if (this.rank == SeasonRank.Challenger)
			{
				this.tier = 0;
			}
			return this;
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06007CA7 RID: 31911 RVA: 0x0011600C File Offset: 0x0011420C
		[JsonIgnore]
		public AvatarInfo avatarInfo
		{
			get
			{
				if (this.userID == "chimera")
				{
					return new AvatarInfo
					{
						image = "avatar/chimera.png"
					};
				}
				string index = this.avatar.Split(';', StringSplitOptions.None).FirstOrDefault<string>() ?? "0";
				AvatarInfos source = Locator<DataSystem>.Instance.Get<AvatarInfos>(null);
				AvatarInfo avatarInfo = source.FirstOrDefault((AvatarInfo x) => x.GetIndex() == index);
				if (avatarInfo != null)
				{
					return avatarInfo;
				}
				avatarInfo = source.FirstOrDefault((AvatarInfo x) => x.itemId == index);
				if (avatarInfo != null)
				{
					return avatarInfo;
				}
				avatarInfo = source.FirstOrDefault((AvatarInfo x) => x.itemId.Contains(index));
				return avatarInfo ?? source.FirstOrDefault<AvatarInfo>();
			}
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06007CA8 RID: 31912 RVA: 0x001160C0 File Offset: 0x001142C0
		public BorderInfo borderInfo
		{
			get
			{
				string index = this.avatar.Split(';', StringSplitOptions.None).LastOrDefault<string>() ?? "0";
				if (Locator<DataSystem>.Instance == null)
				{
					return null;
				}
				BorderInfos source = Locator<DataSystem>.Instance.Get<BorderInfos>(null);
				BorderInfo borderInfo = source.FirstOrDefault((BorderInfo x) => x.GetIndex() == index);
				if (borderInfo != null)
				{
					return borderInfo;
				}
				borderInfo = source.FirstOrDefault((BorderInfo x) => x.itemId == index);
				if (borderInfo != null)
				{
					return borderInfo;
				}
				borderInfo = source.FirstOrDefault((BorderInfo x) => x.itemId.Contains(index));
				return borderInfo ?? source.FirstOrDefault<BorderInfo>();
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06007CA9 RID: 31913 RVA: 0x00116158 File Offset: 0x00114358
		public string avatarIndex
		{
			get
			{
				return this.avatar.Split(';', StringSplitOptions.None).FirstOrDefault<string>() ?? "0";
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06007CAA RID: 31914 RVA: 0x00116176 File Offset: 0x00114376
		public string borderIndex
		{
			get
			{
				return this.avatar.Split(';', StringSplitOptions.None).LastOrDefault<string>() ?? "0";
			}
		}
	}
}
