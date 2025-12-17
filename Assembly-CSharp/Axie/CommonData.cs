using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Newtonsoft.Json;

namespace Axie
{
	// Token: 0x020010D2 RID: 4306
	public class CommonData
	{
		// Token: 0x140002F2 RID: 754
		// (add) Token: 0x060083A6 RID: 33702 RVA: 0x0012FEA4 File Offset: 0x0012E0A4
		// (remove) Token: 0x060083A7 RID: 33703 RVA: 0x0012FED8 File Offset: 0x0012E0D8
		public static event Action<int> OnMainTeamChange;

		// Token: 0x170016CB RID: 5835
		// (get) Token: 0x060083A8 RID: 33704 RVA: 0x0012FF0B File Offset: 0x0012E10B
		// (set) Token: 0x060083A9 RID: 33705 RVA: 0x0012FF13 File Offset: 0x0012E113
		public int CurrentTeam
		{
			get
			{
				return this.currentTeam;
			}
			set
			{
				this.currentTeam = value;
				Action<int> onMainTeamChange = CommonData.OnMainTeamChange;
				if (onMainTeamChange == null)
				{
					return;
				}
				onMainTeamChange(this.currentTeam);
			}
		}

		// Token: 0x170016CC RID: 5836
		// (get) Token: 0x060083AA RID: 33706 RVA: 0x0012FF31 File Offset: 0x0012E131
		[JsonIgnore]
		public bool IsEsportMode
		{
			get
			{
				return HttpConstants.Current.common.showEsportMode && this.esportMode;
			}
		}

		// Token: 0x060083AB RID: 33707 RVA: 0x0012FF4C File Offset: 0x0012E14C
		public bool SetActiveTeamIfNeed()
		{
			if (this.GetActiveTeamId() <= 0 && GameServerAPI.TeamsState.count > 0)
			{
				this.CurrentTeam = GameServerAPI.TeamsState.Items.First<TeamData>().id;
				return true;
			}
			return false;
		}

		// Token: 0x060083AC RID: 33708 RVA: 0x0012FF84 File Offset: 0x0012E184
		public int GetActiveTeamId()
		{
			TeamData teamData = GameServerAPI.TeamsState.Find(this.CurrentTeam);
			if (teamData != null)
			{
				return teamData.id;
			}
			if (GameServerAPI.TeamsState.count > 0)
			{
				this.CurrentTeam = GameServerAPI.TeamsState.Items.First<TeamData>().id;
				return this.CurrentTeam;
			}
			return 0;
		}

		// Token: 0x060083AD RID: 33709 RVA: 0x0012FFDC File Offset: 0x0012E1DC
		public void DeleteMyTeam(int teamId)
		{
			if (teamId == this.CurrentTeam)
			{
				this.CurrentTeam = ((GameServerAPI.TeamsState.count > 0) ? GameServerAPI.TeamsState.Items.First<TeamData>().id : 0);
			}
			if (this.favTeams.Contains(teamId))
			{
				this.favTeams.Remove(teamId);
			}
		}

		// Token: 0x060083AE RID: 33710 RVA: 0x00130037 File Offset: 0x0012E237
		public bool IsFavoriteTeam(int teamId)
		{
			return this.favTeams.Contains(teamId);
		}

		// Token: 0x060083AF RID: 33711 RVA: 0x00130045 File Offset: 0x0012E245
		public void MarkFavoriteTeam(int teamId, bool favorite)
		{
			if (favorite)
			{
				this.favTeams.AddIfNotExist(teamId);
				return;
			}
			this.favTeams.Remove(teamId);
		}

		// Token: 0x060083B0 RID: 33712 RVA: 0x00130064 File Offset: 0x0012E264
		public bool IsFavoriteAxie(long axieId)
		{
			return this.favAxies.Contains(axieId);
		}

		// Token: 0x060083B1 RID: 33713 RVA: 0x00130072 File Offset: 0x0012E272
		public void MarkFavoriteAxie(long axieId, bool favorite)
		{
			if (favorite)
			{
				this.favAxies.AddIfNotExist(axieId);
				return;
			}
			this.favAxies.Remove(axieId);
		}

		// Token: 0x060083B2 RID: 33714 RVA: 0x00130094 File Offset: 0x0012E294
		public void RequestDelete()
		{
			this.deleting = true;
			this.deleteRequestedAt = DateTimeOffset.UtcNow.UtcDateTime.ToUnixTimeS();
		}

		// Token: 0x060083B3 RID: 33715 RVA: 0x001300C0 File Offset: 0x0012E2C0
		public void CancelDelete()
		{
			this.deleting = false;
		}

		// Token: 0x060083B4 RID: 33716 RVA: 0x001300C9 File Offset: 0x0012E2C9
		public void SetFavoriteItem(string itemId)
		{
			if (!this.favStickers.Contains(itemId))
			{
				this.favStickers.Add(itemId);
			}
		}

		// Token: 0x060083B5 RID: 33717 RVA: 0x001300E5 File Offset: 0x0012E2E5
		public void RemoveFavoriteItem(string itemId)
		{
			this.favStickers.Remove(itemId);
		}

		// Token: 0x060083B6 RID: 33718 RVA: 0x001300F4 File Offset: 0x0012E2F4
		public bool IsFavoritItem(string itemId)
		{
			return this.favStickers.Contains(itemId);
		}

		// Token: 0x04003D30 RID: 15664
		[Obsolete("Do not use it directly, use IsEsportMode instead")]
		public bool esportMode;

		// Token: 0x04003D32 RID: 15666
		[JsonProperty]
		private int currentTeam;

		// Token: 0x04003D33 RID: 15667
		public int roguelikeTeamId;

		// Token: 0x04003D34 RID: 15668
		public int roguelikeLastPlayedUniqueId;

		// Token: 0x04003D35 RID: 15669
		public List<int> favTeams = new List<int>();

		// Token: 0x04003D36 RID: 15670
		public List<long> favAxies = new List<long>();

		// Token: 0x04003D37 RID: 15671
		public List<string> favStickers = new List<string>();

		// Token: 0x04003D38 RID: 15672
		public AbilityCardFilterParams cardFilterParam = new AbilityCardFilterParams();

		// Token: 0x04003D39 RID: 15673
		public RuneFilterParams runeFilterParam = new RuneFilterParams();

		// Token: 0x04003D3A RID: 15674
		public CharmFilterParams charmFilterParam = new CharmFilterParams();

		// Token: 0x04003D3B RID: 15675
		public SortParams axieSortParam = new SortParams();

		// Token: 0x04003D3C RID: 15676
		public bool deleting;

		// Token: 0x04003D3D RID: 15677
		public long deleteRequestedAt;

		// Token: 0x04003D3E RID: 15678
		public bool hasViewedGauntletBuff;

		// Token: 0x04003D3F RID: 15679
		public bool hasViewedMorphedDetail;

		// Token: 0x04003D40 RID: 15680
		public string lastGauntletSessionId;

		// Token: 0x04003D41 RID: 15681
		public Dictionary<string, int> gauntletSessionCount = new Dictionary<string, int>();

		// Token: 0x04003D42 RID: 15682
		public HashSetList<string> hasRunUnequipAllIds = new HashSetList<string>();
	}
}
