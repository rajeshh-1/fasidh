using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000C28 RID: 3112
	public class TeamAvatarView : MonoBehaviour
	{
		// Token: 0x06006F24 RID: 28452 RVA: 0x000EED50 File Offset: 0x000ECF50
		public void Init(TeamData teamData = null, float axieFigureScale = 1.25f, bool isAxieFaceRight = true, bool showAxieAccessory = true)
		{
			this.isFaceRight = isAxieFaceRight;
			if (teamData == null)
			{
				teamData = GameServerAPI.TeamsState.Find(ClientData.CommonData.GetActiveTeamId());
			}
			if (teamData == null)
			{
				return;
			}
			this.teamName.SafeText(teamData.name);
			AddressBookStateCache.GetProfile(teamData.owner, delegate(IProfileData profile)
			{
				if (profile != null)
				{
					this.ownerName.SafeText(profile.name);
					this.textRank.SafeText(profile.rankTier2L());
					if (this.avatarView != null)
					{
						this.avatarView.Setup(profile);
						return;
					}
				}
				else
				{
					this.ownerName.SafeText(teamData.owner ?? "");
					this.textRank.SafeText(I2L.level_unknown);
				}
			});
			this.FillAvatarGroup(teamData);
		}

		// Token: 0x06006F25 RID: 28453 RVA: 0x000EEDE1 File Offset: 0x000ECFE1
		public void InitWithMorphVfx(TeamData teamData, bool isFaceRight, string queueMode)
		{
			this.teamName.SafeText(teamData.name);
			teamData.SortMembers();
			Runner.StartCoroutine(this.StartMorphVfx(teamData, isFaceRight, queueMode), null);
		}

		// Token: 0x06006F26 RID: 28454 RVA: 0x000EEE0A File Offset: 0x000ED00A
		private IEnumerator StartMorphVfx(TeamData teamData, bool isFaceRight, string queueMode)
		{
			bool enableMorphAura = queueMode != "haunted";
			TeamData teamData2 = JsonConvert.DeserializeObject<TeamData>(JsonConvert.SerializeObject(teamData));
			if (!enableMorphAura)
			{
				teamData2.fighters.ForEach(delegate(TeamMemberData fighter)
				{
					fighter.genesMetamorph = null;
				});
			}
			int num = 0;
			while (num < teamData2.fighters.Count && num < this.axieViews.Count)
			{
				TeamMemberData data = teamData2.fighters[num];
				AxieView axieView = this.axieViews[num];
				axieView.SpineRenderer.RenderAsync(data);
				axieView.SpineRenderer.FaceRight = isFaceRight;
				num++;
			}
			yield return new WaitForSeconds(1f);
			string morphVfx = this.GetMorphVfx(queueMode);
			int num2 = 0;
			while (num2 < teamData.fighters.Count && num2 < this.axieViews.Count)
			{
				if (teamData.fighters[num2].IsMorphed())
				{
					SpineRenderer spineRenderer = this.axieViews[num2].SpineRenderer;
					UnityEngine.Object.Instantiate<GameObject>(Locators.AssetDB.Get<GameObject>("morph-vfx/" + morphVfx), spineRenderer.AboveGraphic).SetActive(true);
				}
				num2++;
			}
			if (queueMode == "haunted")
			{
				yield return new WaitForSeconds(HttpConstants.Current.haunted.battleChangeGeneDelay);
			}
			else
			{
				yield return new WaitForSeconds(HttpConstants.Current.metamorph.battleMorphGeneDelay);
			}
			int num3 = 0;
			while (num3 < teamData.fighters.Count && num3 < this.axieViews.Count)
			{
				TeamMemberData teamMemberData = teamData.fighters[num3];
				if (teamMemberData.IsMorphed())
				{
					teamMemberData.genes = teamMemberData.genesMetamorph;
					teamMemberData.axieType = AxieType.ronin;
					teamMemberData.genesMetamorph = (enableMorphAura ? "something" : null);
					this.axieViews[num3].SpineRenderer.RenderAsync(teamMemberData);
				}
				num3++;
			}
			yield break;
		}

		// Token: 0x06006F27 RID: 28455 RVA: 0x000EEE2E File Offset: 0x000ED02E
		private string GetMorphVfx(string queueMode)
		{
			if (queueMode == "haunted")
			{
				return HttpConstants.Current.haunted.battleVFXHauntedId;
			}
			return HttpConstants.Current.metamorph.battleVFXAuraBurstId;
		}

		// Token: 0x06006F28 RID: 28456 RVA: 0x000EEE5C File Offset: 0x000ED05C
		public void InitWithMorphGene(TeamData teamData, bool isFaceRight, string queueMode)
		{
			this.teamName.SafeText(teamData.name);
			teamData.SortMembers();
			bool flag = queueMode != "haunted";
			int num = 0;
			while (num < teamData.fighters.Count && num < this.axieViews.Count)
			{
				TeamMemberData teamMemberData = teamData.fighters[num];
				SpineRenderer spineRenderer = this.axieViews[num].SpineRenderer;
				if (teamMemberData.IsMorphed())
				{
					teamMemberData.genes = teamMemberData.genesMetamorph;
					teamMemberData.axieType = AxieType.ronin;
					teamMemberData.genesMetamorph = (flag ? "something" : null);
				}
				spineRenderer.FaceRight = isFaceRight;
				spineRenderer.RenderAsync(teamMemberData);
				num++;
			}
		}

		// Token: 0x06006F29 RID: 28457 RVA: 0x000EEF08 File Offset: 0x000ED108
		private void FillAvatarGroup(TeamData teamData)
		{
			teamData.SortMembers();
			int num = 0;
			while (num < teamData.fighters.Count && num < this.axieViews.Count)
			{
				TeamMemberData axie = teamData.fighters[num];
				this.axieViews[num].Setup(axie);
				num++;
			}
			if (this.axieTeamFiguresDetail != null)
			{
				this.axieTeamFiguresDetail.Setup((from view in this.axieViews
				select view.SpineRenderer).ToList<SpineRenderer>(), teamData);
			}
		}

		// Token: 0x04002DCA RID: 11722
		public UserAvatarView avatarView;

		// Token: 0x04002DCB RID: 11723
		public TextMeshProUGUI teamName;

		// Token: 0x04002DCC RID: 11724
		public TextMeshProUGUI ownerName;

		// Token: 0x04002DCD RID: 11725
		public TextMeshProUGUI textRank;

		// Token: 0x04002DCE RID: 11726
		public List<AxieView> axieViews;

		// Token: 0x04002DCF RID: 11727
		public AxieTeamFiguresDetail axieTeamFiguresDetail;

		// Token: 0x04002DD0 RID: 11728
		private bool isFaceRight;
	}
}
