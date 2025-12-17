using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x02000EEB RID: 3819
	public class AxieConfig : IUserData, IIdentifiable
	{
		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06007B76 RID: 31606 RVA: 0x00113C10 File Offset: 0x00111E10
		[JsonIgnore]
		public string packedId
		{
			get
			{
				return BaseAxieData.ToPackedId(this.axieType, this.axieID, this.userID);
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06007B77 RID: 31607 RVA: 0x00113C2E File Offset: 0x00111E2E
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.packedId;
			}
		}

		// Token: 0x06007B78 RID: 31608 RVA: 0x00113C36 File Offset: 0x00111E36
		public AxieConfig()
		{
		}

		// Token: 0x06007B79 RID: 31609 RVA: 0x00113C54 File Offset: 0x00111E54
		public AxieConfig(BaseAxieData axieData)
		{
			this.axieID = axieData.id;
			this.axieType = axieData.axieType;
			this.userID = axieData.userID;
		}

		// Token: 0x06007B7A RID: 31610 RVA: 0x00113CA1 File Offset: 0x00111EA1
		public AxieConfig(long axieID, AxieType axieType, string userID)
		{
			this.axieID = axieID;
			this.axieType = axieType;
			this.userID = userID;
		}

		// Token: 0x06007B7B RID: 31611 RVA: 0x00113CD4 File Offset: 0x00111ED4
		public CharmInfo GetCharmOfPart(PartType partType)
		{
			CharmPoint charmPoint;
			if (this.charmPoints.TryGetValue(partType, out charmPoint))
			{
				return Locator<DataSystem>.Instance.Get<CharmInfos>(null).Get(charmPoint.charm);
			}
			return null;
		}

		// Token: 0x06007B7C RID: 31612 RVA: 0x00113D09 File Offset: 0x00111F09
		public bool IsUsingExpireRune()
		{
			return this.runes.Any((string runeId) => UnitySingleton<UserItemService>.instance.IsItemExpired(runeId));
		}

		// Token: 0x06007B7D RID: 31613 RVA: 0x00113D35 File Offset: 0x00111F35
		public bool IsUsingExpireCharm()
		{
			return this.charmPoints.Values.Any((CharmPoint charmData) => UnitySingleton<UserItemService>.instance.IsItemExpired(charmData.charm));
		}

		// Token: 0x06007B7E RID: 31614 RVA: 0x00113D68 File Offset: 0x00111F68
		public bool HasCharm(string charmId)
		{
			using (Dictionary<PartType, CharmPoint>.ValueCollection.Enumerator enumerator = this.charmPoints.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.charm == charmId)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06007B7F RID: 31615 RVA: 0x00113DCC File Offset: 0x00111FCC
		public bool HasCharm(string charmId, PartType partType)
		{
			CharmPoint charmPoint;
			return this.charmPoints.TryGetValue(partType, out charmPoint) && charmPoint.charm == charmId;
		}

		// Token: 0x06007B80 RID: 31616 RVA: 0x00113DF8 File Offset: 0x00111FF8
		public int CountCharm(string charmId)
		{
			int num = 0;
			using (Dictionary<PartType, CharmPoint>.ValueCollection.Enumerator enumerator = this.charmPoints.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.charm == charmId)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x0400364E RID: 13902
		public long id;

		// Token: 0x0400364F RID: 13903
		public Dictionary<PartType, CharmPoint> charmPoints = new Dictionary<PartType, CharmPoint>();

		// Token: 0x04003650 RID: 13904
		public List<string> runes = new List<string>();

		// Token: 0x04003651 RID: 13905
		public long axieID;

		// Token: 0x04003652 RID: 13906
		public string userID;

		// Token: 0x04003653 RID: 13907
		public AxieType axieType;

		// Token: 0x04003654 RID: 13908
		public bool isCurrent;
	}
}
