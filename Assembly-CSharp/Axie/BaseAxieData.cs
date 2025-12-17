using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using AxieMixerHelper;
using Core;
using Newtonsoft.Json;
using SkyMavis.AxieMixer;

namespace Axie
{
	// Token: 0x02000EF5 RID: 3829
	public class BaseAxieData : IUserData
	{
		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06007B94 RID: 31636 RVA: 0x00113F9E File Offset: 0x0011219E
		[JsonIgnore]
		public string PackedId
		{
			get
			{
				if (string.IsNullOrEmpty(this._packedId))
				{
					this._packedId = BaseAxieData.ToPackedId(this.axieType, this.id, this.userID);
				}
				return this._packedId;
			}
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06007B95 RID: 31637 RVA: 0x00113FD5 File Offset: 0x001121D5
		[JsonIgnore]
		public string Id
		{
			get
			{
				return this.PackedId;
			}
		}

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x06007B96 RID: 31638 RVA: 0x00113FDD File Offset: 0x001121DD
		[JsonIgnore]
		public bool IsLocked
		{
			get
			{
				return AxieTypeUtils.IsRonin(this.axieType) && this.TimeToUnlockAxie() > DateTime.UtcNow;
			}
		}

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x06007B97 RID: 31639 RVA: 0x00113FFE File Offset: 0x001121FE
		[JsonIgnore]
		public DateTime UnlockTime
		{
			get
			{
				return this.TimeToUnlockAxie();
			}
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x06007B98 RID: 31640 RVA: 0x00114008 File Offset: 0x00112208
		[JsonIgnore]
		public List<Part> parts
		{
			get
			{
				if (this._parts != null)
				{
					return this._parts;
				}
				List<Part> item = BaseAxieData.ParseGenes(this.axieType, this.genes).Item2;
				List<Part> result;
				if ((result = this._parts) == null)
				{
					result = (this._parts = item);
				}
				return result;
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06007B99 RID: 31641 RVA: 0x00114054 File Offset: 0x00112254
		[JsonIgnore]
		public List<Part> morphParts
		{
			get
			{
				if (this._morphedParts != null)
				{
					return this._morphedParts;
				}
				if (string.IsNullOrEmpty(this.genesMetamorph))
				{
					return null;
				}
				List<Part> item = BaseAxieData.ParseGenes(this.axieType, this.genesMetamorph).Item2;
				if (this._morphedParts == null)
				{
					this._morphedParts = item;
				}
				for (int i = 0; i < this.parts.Count; i++)
				{
					this._morphedParts[i].isMorphed = (this._morphedParts[i] != this._parts[i]);
				}
				return this._morphedParts;
			}
		}

		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06007B9A RID: 31642 RVA: 0x001140F4 File Offset: 0x001122F4
		[JsonIgnore]
		public AxieClass originClass
		{
			get
			{
				return (AxieClass)MixerCache.GetBodyStructure(this.genes).@class;
			}
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x06007B9B RID: 31643 RVA: 0x00114106 File Offset: 0x00112306
		[JsonIgnore]
		public AxieClass morphOrOriginClass
		{
			get
			{
				if (string.IsNullOrEmpty(this.genesMetamorph))
				{
					return this.@class;
				}
				return (AxieClass)MixerCache.GetBodyStructure(this.genesMetamorph).@class;
			}
		}

		// Token: 0x06007B9C RID: 31644 RVA: 0x0011412C File Offset: 0x0011232C
		public List<Part> GetParts()
		{
			return this.morphParts ?? this.parts;
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x06007B9D RID: 31645 RVA: 0x00114140 File Offset: 0x00112340
		[JsonIgnore]
		public int pureness
		{
			get
			{
				return (from x in this.parts
				group x by x.@class into x
				select x.Count<Part>()).Max();
			}
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x06007B9E RID: 31646 RVA: 0x001141A0 File Offset: 0x001123A0
		[JsonIgnore]
		public BigInteger genesBigInt
		{
			get
			{
				return MixerCache.GetGenesBigInt(this.genes);
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x06007B9F RID: 31647 RVA: 0x001141B0 File Offset: 0x001123B0
		[JsonIgnore]
		public int BodyStage
		{
			get
			{
				if (!AxieTypeUtils.IsStarter(this.axieType))
				{
					return this.stage;
				}
				return StarterStageParser.Parse(this.genesBigInt.ToString("X")).bodyStage;
			}
		}

		// Token: 0x06007BA0 RID: 31648 RVA: 0x001141F0 File Offset: 0x001123F0
		public string Name()
		{
			if (!AxieTypeUtils.IsRonin(this.axieType))
			{
				StarterAxieInfos starterAxieInfos = Locator<DataSystem>.Instance.Get<StarterAxieInfos>(null);
				string text;
				if (starterAxieInfos == null)
				{
					text = null;
				}
				else
				{
					StarterAxieInfo starterAxieInfo = starterAxieInfos.Get((int)this.id);
					text = ((starterAxieInfo != null) ? starterAxieInfo.itemId : null);
				}
				string str = text ?? string.Empty;
				string text2 = I2L.SafeGet("Item/item.name." + str, null, null);
				if (text2.IsOk())
				{
					return text2;
				}
			}
			if (!this.name.IsOk())
			{
				return string.Format("Axie #{0}", this.id);
			}
			return this.name;
		}

		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x06007BA1 RID: 31649 RVA: 0x00114284 File Offset: 0x00112484
		[JsonIgnore]
		public string BodyShape
		{
			get
			{
				AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(this.genes);
				return HttpConstants.Current.axieGeneMap.GetBodyShape(bodyStructure.body[0]);
			}
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x06007BA2 RID: 31650 RVA: 0x001142B8 File Offset: 0x001124B8
		[JsonIgnore]
		public string BodySkin
		{
			get
			{
				AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(this.genes);
				return HttpConstants.Current.axieGeneMap.GetBodySkin(bodyStructure.bodySkin);
			}
		}

		// Token: 0x06007BA3 RID: 31651 RVA: 0x001142E6 File Offset: 0x001124E6
		public bool IsCollectible()
		{
			return this.Collection.IsOk();
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x06007BA4 RID: 31652 RVA: 0x001142F4 File Offset: 0x001124F4
		[JsonIgnore]
		public string BodyContribution
		{
			get
			{
				AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(this.genes);
				return HttpConstants.Current.axieGeneMap.GetBodyContribution(bodyStructure.contribution);
			}
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x06007BA5 RID: 31653 RVA: 0x00114324 File Offset: 0x00112524
		[JsonIgnore]
		public string Collection
		{
			get
			{
				string bodyContribution = this.BodyContribution;
				if (!string.IsNullOrEmpty(bodyContribution))
				{
					return bodyContribution;
				}
				Part part = this.parts.FirstOrDefault((Part x) => !string.IsNullOrEmpty(x.SkinName));
				if (part != null)
				{
					return part.SkinName;
				}
				if (!string.IsNullOrEmpty(this.BodySkin))
				{
					return this.BodySkin;
				}
				return string.Empty;
			}
		}

		// Token: 0x06007BA6 RID: 31654 RVA: 0x00114398 File Offset: 0x00112598
		public static ValueTuple<AxieBodyStructure, List<Part>> ParseGenes(object axieType, string genesString)
		{
			List<Part> list = new List<Part>();
			AxieBodyStructure bodyStructure = MixerCache.GetBodyStructure(genesString);
			foreach (KeyValuePair<AxiePartType, AxiePartStructure> keyValuePair in bodyStructure.parts)
			{
				AxiePartGroupStructure axiePartGroupStructure = keyValuePair.Value.groups[0];
				list.Add(new Part
				{
					@class = (AxieClass)axiePartGroupStructure.@class,
					index = axiePartGroupStructure.value,
					value = axiePartGroupStructure.value,
					type = (PartType)keyValuePair.Key,
					skin = keyValuePair.Value.skin,
					stage = (AxieTypeUtils.IsStarter(axieType) ? keyValuePair.Value.stage : (keyValuePair.Value.stage + 1))
				});
			}
			return new ValueTuple<AxieBodyStructure, List<Part>>(bodyStructure, list);
		}

		// Token: 0x06007BA7 RID: 31655 RVA: 0x00114490 File Offset: 0x00112690
		public override string ToString()
		{
			return string.Format("[id={0}, class={1}, level={2}, hp={3}]", new object[]
			{
				this.PackedId,
				this.@class,
				this.xp.currentLevel,
				this.stats.hp
			});
		}

		// Token: 0x06007BA8 RID: 31656 RVA: 0x001144EA File Offset: 0x001126EA
		public void UpdateData(BaseAxieData otherData)
		{
			this.genes = otherData.genes;
			this.genesMetamorph = otherData.genesMetamorph;
			this._parts = null;
			this._morphedParts = null;
			this.name = otherData.name;
		}

		// Token: 0x06007BA9 RID: 31657 RVA: 0x00114520 File Offset: 0x00112720
		private static Func<AxieData, AxieData, int> GetSortFunction(AxieSortMode sortMode)
		{
			Func<AxieData, AxieData, int> result;
			switch (sortMode)
			{
			case AxieSortMode.Level:
				result = BaseAxieData.compareLevel;
				break;
			case AxieSortMode.ID:
				result = BaseAxieData.compareId;
				break;
			case AxieSortMode.HP:
				result = BaseAxieData.compareHp;
				break;
			default:
				result = BaseAxieData.compareId;
				break;
			}
			return result;
		}

		// Token: 0x06007BAA RID: 31658 RVA: 0x00114560 File Offset: 0x00112760
		public static void SortAxieList(List<AxieData> axieDatas, AxieSortMode sortMode)
		{
			Func<AxieData, AxieData, int> function = BaseAxieData.GetSortFunction(sortMode);
			axieDatas.Sort(delegate(AxieData axie1, AxieData axie2)
			{
				int num = BaseAxieData.compareAxieType(axie1, axie2);
				if (num == 0)
				{
					num = axie2.PackedId[0].CompareTo(axie1.PackedId[0]);
				}
				if (num == 0)
				{
					num = function(axie1, axie2);
				}
				if (num == 0)
				{
					num = BaseAxieData.compareId(axie1, axie2);
				}
				bool flag = ClientData.CommonData.IsFavoriteAxie(axie1.id);
				bool flag2 = ClientData.CommonData.IsFavoriteAxie(axie2.id);
				if (flag && !flag2)
				{
					num = -1;
				}
				if (!flag && flag2)
				{
					num = 1;
				}
				return num;
			});
		}

		// Token: 0x06007BAB RID: 31659 RVA: 0x00114591 File Offset: 0x00112791
		public static string ToPackedId(object axieType, long id, string userID)
		{
			return string.Format("{0}_{1}_{2}", axieType, id, userID);
		}

		// Token: 0x06007BAC RID: 31660 RVA: 0x001145A8 File Offset: 0x001127A8
		[return: TupleElementNames(new string[]
		{
			"axieType",
			"axieId",
			"userID"
		})]
		public static ValueTuple<AxieType, long, string> UnpackId(string packedId)
		{
			string[] array = packedId.Split('_', StringSplitOptions.None);
			AxieType item;
			Enum.TryParse<AxieType>(array[0], true, out item);
			return new ValueTuple<AxieType, long, string>(item, long.Parse(array[1]), array[2]);
		}

		// Token: 0x06007BAD RID: 31661 RVA: 0x001145DC File Offset: 0x001127DC
		private DateTime TimeToUnlockAxie()
		{
			if (this.playableAt > 0L)
			{
				return this.playableAt.FromUnixTimeS();
			}
			DateTime dateTime = this.giftedAt.FromUnixTimeS().AddDays(1.0);
			return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
		}

		// Token: 0x0400367F RID: 13951
		public long id;

		// Token: 0x04003680 RID: 13952
		public AxieType axieType;

		// Token: 0x04003681 RID: 13953
		public string userID;

		// Token: 0x04003682 RID: 13954
		public AxieClass @class;

		// Token: 0x04003683 RID: 13955
		public string name;

		// Token: 0x04003684 RID: 13956
		public string genes;

		// Token: 0x04003685 RID: 13957
		public string genesMetamorph;

		// Token: 0x04003686 RID: 13958
		public Ownership ownership;

		// Token: 0x04003687 RID: 13959
		[JsonProperty]
		private int stage;

		// Token: 0x04003688 RID: 13960
		public Stats stats = new Stats();

		// Token: 0x04003689 RID: 13961
		public long playableAt;

		// Token: 0x0400368A RID: 13962
		public long giftedAt;

		// Token: 0x0400368B RID: 13963
		public AxieBanInfo bannedInfo = new AxieBanInfo();

		// Token: 0x0400368C RID: 13964
		private string _packedId;

		// Token: 0x0400368D RID: 13965
		private List<Part> _parts;

		// Token: 0x0400368E RID: 13966
		private List<Part> _morphedParts;

		// Token: 0x0400368F RID: 13967
		public BaseAxieData.XP xp = new BaseAxieData.XP();

		// Token: 0x04003690 RID: 13968
		private static readonly Func<AxieData, AxieData, int> compareAxieType = delegate(AxieData a, AxieData b)
		{
			if (a.axieType.ToString() == b.axieType.ToString())
			{
				return 0;
			}
			if (AxieTypeUtils.IsStarter(a.axieType))
			{
				return -1;
			}
			return 1;
		};

		// Token: 0x04003691 RID: 13969
		private static readonly Func<AxieData, AxieData, int> compareId = (AxieData a, AxieData b) => b.id.CompareTo(a.id);

		// Token: 0x04003692 RID: 13970
		private static readonly Func<AxieData, AxieData, int> compareLevel = (AxieData a, AxieData b) => b.xp.currentLevel.CompareTo(a.xp.currentLevel);

		// Token: 0x04003693 RID: 13971
		private static readonly Func<AxieData, AxieData, int> compareHp = (AxieData a, AxieData b) => b.stats.hp.CompareTo(a.stats.hp);

		// Token: 0x02000EF6 RID: 3830
		public class XP
		{
			// Token: 0x170015AB RID: 5547
			// (get) Token: 0x06007BB0 RID: 31664 RVA: 0x001146C1 File Offset: 0x001128C1
			[JsonIgnore]
			public bool LimitReached
			{
				get
				{
					return this.todayGained >= this.todayCap && this.todayCap > 0;
				}
			}

			// Token: 0x04003694 RID: 13972
			public int currentXP;

			// Token: 0x04003695 RID: 13973
			public int currentLevel;

			// Token: 0x04003696 RID: 13974
			public int todayGained;

			// Token: 0x04003697 RID: 13975
			public int todayCap;

			// Token: 0x04003698 RID: 13976
			public int totalGained;

			// Token: 0x04003699 RID: 13977
			public bool evolvable;

			// Token: 0x0400369A RID: 13978
			public bool ascendable;
		}
	}
}
