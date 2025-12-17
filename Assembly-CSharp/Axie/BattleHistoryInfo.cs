using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using AxieMixer.Unity.Helper;
using AxieMixerHelper;
using Newtonsoft.Json;
using Origin.State;
using SkyMavis.AxieMixer;

namespace Axie
{
	// Token: 0x02000EFC RID: 3836
	public class BattleHistoryInfo : IBattleGameInfo
	{
		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x06007BC0 RID: 31680 RVA: 0x00114849 File Offset: 0x00112A49
		// (set) Token: 0x06007BC1 RID: 31681 RVA: 0x00114851 File Offset: 0x00112A51
		[JsonProperty("battle_uuid")]
		public string uuid { get; set; }

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x06007BC2 RID: 31682 RVA: 0x0011485A File Offset: 0x00112A5A
		// (set) Token: 0x06007BC3 RID: 31683 RVA: 0x00114862 File Offset: 0x00112A62
		[JsonProperty("battle_type_string")]
		public string battleType { get; set; }

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x06007BC4 RID: 31684 RVA: 0x0011486B File Offset: 0x00112A6B
		// (set) Token: 0x06007BC5 RID: 31685 RVA: 0x00114873 File Offset: 0x00112A73
		public string viewerId { get; set; }

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x06007BC6 RID: 31686 RVA: 0x0011487C File Offset: 0x00112A7C
		public List<FighterInHistory> firstTeamFighters
		{
			get
			{
				this.PreprocessFighters();
				if (this.first_client_fighters.Count <= 0)
				{
					return this.user_fighters;
				}
				return this.first_client_fighters;
			}
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x06007BC7 RID: 31687 RVA: 0x0011489F File Offset: 0x00112A9F
		public List<FighterInHistory> secondTeamFighters
		{
			get
			{
				this.PreprocessFighters();
				if (this.second_client_fighters.Count <= 0)
				{
					return this.user_fighters;
				}
				return this.second_client_fighters;
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x06007BC8 RID: 31688 RVA: 0x001148C4 File Offset: 0x00112AC4
		public IFighterInfo[] fighters
		{
			get
			{
				this.PreprocessFighters();
				IEnumerable<IFighterInfo> collection = this.user_fighters.Select(delegate(FighterInHistory x)
				{
					string firstClientId = this.firstClientId;
					AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(x.gene);
					return new IFighterInfo
					{
						@class = (AxieClass)bodyStructure.@class,
						alive = true,
						packedId = string.Format("{0}_{1}_{2}", x.axie_type, x.axie_id, firstClientId)
					};
				});
				IEnumerable<IFighterInfo> collection2 = this.first_client_fighters.Select(delegate(FighterInHistory x)
				{
					string firstClientId = this.firstClientId;
					AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(x.gene);
					return new IFighterInfo
					{
						@class = (AxieClass)bodyStructure.@class,
						alive = true,
						packedId = string.Format("{0}_{1}_{2}", x.axie_type, x.axie_id, firstClientId)
					};
				});
				IEnumerable<IFighterInfo> collection3 = this.second_client_fighters.Select(delegate(FighterInHistory x)
				{
					string secondClientId = this.secondClientId;
					AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(x.gene);
					return new IFighterInfo
					{
						@class = (AxieClass)bodyStructure.@class,
						alive = true,
						packedId = string.Format("{0}_{1}_{2}", x.axie_type, x.axie_id, secondClientId)
					};
				});
				List<IFighterInfo> list = new List<IFighterInfo>();
				list.AddRange(collection);
				list.AddRange(collection2);
				list.AddRange(collection3);
				return list.ToArray();
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x06007BC9 RID: 31689 RVA: 0x0011493E File Offset: 0x00112B3E
		// (set) Token: 0x06007BCA RID: 31690 RVA: 0x00114946 File Offset: 0x00112B46
		public BattleState battleState { get; set; }

		// Token: 0x170015B3 RID: 5555
		// (get) Token: 0x06007BCB RID: 31691 RVA: 0x0011494F File Offset: 0x00112B4F
		public string firstClientId
		{
			get
			{
				return this.client_ids.FirstOrDefault<string>();
			}
		}

		// Token: 0x170015B4 RID: 5556
		// (get) Token: 0x06007BCC RID: 31692 RVA: 0x0011495C File Offset: 0x00112B5C
		public int firstTeamId
		{
			get
			{
				return this.team_ids.FirstOrDefault<int>();
			}
		}

		// Token: 0x170015B5 RID: 5557
		// (get) Token: 0x06007BCD RID: 31693 RVA: 0x00114969 File Offset: 0x00112B69
		public string secondClientId
		{
			get
			{
				if (this.client_ids.Count <= 1)
				{
					return null;
				}
				return this.client_ids[1];
			}
		}

		// Token: 0x170015B6 RID: 5558
		// (get) Token: 0x06007BCE RID: 31694 RVA: 0x00114987 File Offset: 0x00112B87
		public int secondTeamId
		{
			get
			{
				if (this.team_ids.Count <= 1)
				{
					return 0;
				}
				return this.team_ids[1];
			}
		}

		// Token: 0x06007BCF RID: 31695 RVA: 0x001149A8 File Offset: 0x00112BA8
		public void PreprocessFighters()
		{
			foreach (FighterInHistory fighterInHistory in this.first_client_fighters)
			{
				fighterInHistory.user_id = this.firstClientId;
			}
			foreach (FighterInHistory fighterInHistory2 in this.second_client_fighters)
			{
				fighterInHistory2.user_id = this.secondClientId;
			}
			foreach (FighterInHistory fighterInHistory3 in this.user_fighters)
			{
				fighterInHistory3.user_id = this.firstClientId;
			}
		}

		// Token: 0x06007BD0 RID: 31696 RVA: 0x00114A88 File Offset: 0x00112C88
		public void CacheFighterGenes()
		{
			this.user_fighters.ForEach(delegate(FighterInHistory x)
			{
				UnitySingleton<GeneStore>.instance.Cache(x.packedId, x.geneBigInt);
			});
			this.first_client_fighters.ForEach(delegate(FighterInHistory x)
			{
				UnitySingleton<GeneStore>.instance.Cache(x.packedId, x.geneBigInt);
			});
			this.second_client_fighters.ForEach(delegate(FighterInHistory x)
			{
				UnitySingleton<GeneStore>.instance.Cache(x.packedId, x.geneBigInt);
			});
		}

		// Token: 0x06007BD1 RID: 31697 RVA: 0x00114B13 File Offset: 0x00112D13
		public IFighterInfo[] GetFighters()
		{
			return this.fighters;
		}

		// Token: 0x06007BD2 RID: 31698 RVA: 0x00114B1B File Offset: 0x00112D1B
		public int GetTotalFighter()
		{
			if (this.fighters == null)
			{
				return 0;
			}
			return this.fighters.Length;
		}

		// Token: 0x06007BD3 RID: 31699 RVA: 0x00114B2F File Offset: 0x00112D2F
		public IFighterInfo GetFighterIndex(int index)
		{
			IFighterInfo[] fighters = this.fighters;
			if (fighters == null)
			{
				return null;
			}
			return fighters[index];
		}

		// Token: 0x040036A3 RID: 13987
		[JsonProperty]
		public List<string> client_ids = new List<string>();

		// Token: 0x040036A4 RID: 13988
		[JsonProperty]
		public List<int> top_ranks = new List<int>();

		// Token: 0x040036A5 RID: 13989
		[JsonProperty]
		public List<int> team_ids = new List<int>();

		// Token: 0x040036A6 RID: 13990
		[JsonProperty]
		public long created_at;

		// Token: 0x040036A7 RID: 13991
		[JsonProperty]
		public long started_time;

		// Token: 0x040036A8 RID: 13992
		[JsonProperty]
		public long ended_time;

		// Token: 0x040036A9 RID: 13993
		[JsonProperty]
		public int winner;

		// Token: 0x040036AB RID: 13995
		[JsonProperty]
		public List<FighterInHistory> user_fighters = new List<FighterInHistory>();

		// Token: 0x040036AC RID: 13996
		[JsonProperty]
		public List<FighterInHistory> first_client_fighters = new List<FighterInHistory>();

		// Token: 0x040036AD RID: 13997
		[JsonProperty]
		public List<FighterInHistory> second_client_fighters = new List<FighterInHistory>();

		// Token: 0x040036AE RID: 13998
		[JsonProperty]
		public List<string> chimeras = new List<string>();
	}
}
