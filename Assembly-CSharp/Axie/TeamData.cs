using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000F3B RID: 3899
	public class TeamData : IUserData
	{
		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06007CEF RID: 31983 RVA: 0x00116889 File Offset: 0x00114A89
		public string Id
		{
			get
			{
				return this.id.ToString();
			}
		}

		// Token: 0x06007CF0 RID: 31984 RVA: 0x00116896 File Offset: 0x00114A96
		public void SortMembers()
		{
			this.fighters.Sort((TeamMemberData x, TeamMemberData y) => y.position.CompareTo(x.position));
		}

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06007CF1 RID: 31985 RVA: 0x001168C2 File Offset: 0x00114AC2
		[JsonIgnore]
		public int roninSpirit
		{
			get
			{
				return this.fighters.Count((TeamMemberData r) => !r.IsLocked && !r.bannedInfo.isBanned && AxieTypeUtils.IsRonin(r.axieType));
			}
		}

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06007CF2 RID: 31986 RVA: 0x001168EE File Offset: 0x00114AEE
		[JsonIgnore]
		public bool haveAxieLocked
		{
			get
			{
				return this.fighters.Any((TeamMemberData r) => r.IsLocked);
			}
		}

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06007CF3 RID: 31987 RVA: 0x0011691A File Offset: 0x00114B1A
		[JsonIgnore]
		public bool haveAxieBanned
		{
			get
			{
				return this.fighters.Any((TeamMemberData r) => r.bannedInfo.isBanned);
			}
		}

		// Token: 0x040037B2 RID: 14258
		public int id;

		// Token: 0x040037B3 RID: 14259
		public string name;

		// Token: 0x040037B4 RID: 14260
		public string owner;

		// Token: 0x040037B5 RID: 14261
		public List<TeamMemberData> fighters = new List<TeamMemberData>();
	}
}
