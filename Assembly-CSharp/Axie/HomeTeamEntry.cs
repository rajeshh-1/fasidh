using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C87 RID: 3207
	public class HomeTeamEntry : MonoBehaviour
	{
		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x06007120 RID: 28960 RVA: 0x000F58C4 File Offset: 0x000F3AC4
		// (set) Token: 0x06007121 RID: 28961 RVA: 0x000F58CC File Offset: 0x000F3ACC
		public TeamData teamData { get; private set; }

		// Token: 0x06007122 RID: 28962 RVA: 0x000F58D8 File Offset: 0x000F3AD8
		public void SetInfo(TeamData data)
		{
			this.teamData = data;
			this.selectedTag.SetActive(this.teamData.id == ClientData.CommonData.CurrentTeam);
			this.nameText.text = this.teamData.name;
			this.teamData.SortMembers();
			int num = 0;
			while (num < this.teamData.fighters.Count && num < this.members.Count)
			{
				TeamMemberData teamMemberData = this.teamData.fighters[num];
				this.members[num].RenderAsync(teamMemberData);
				if (this.banAxieViews != null && num < this.banAxieViews.Count)
				{
					this.banAxieViews[num].BanInfo = teamMemberData.bannedInfo;
				}
				teamMemberData.ownership = DelegationUtils.GetMyAxieOwnership(teamMemberData.Id);
				if (this.delegatings != null && num < this.delegatings.Count)
				{
					this.delegatings[num].SafeActive(teamMemberData.IsDelegating());
				}
				if (this.delegateds != null && num < this.delegateds.Count)
				{
					this.delegateds[num].SafeActive(teamMemberData.IsDelegated());
					TooltipAxieView tooltipAxieView;
					if (this.delegateds[num].GetComponent(out tooltipAxieView))
					{
						tooltipAxieView.AxieId = teamMemberData.PackedId;
					}
					double hour = TimestampUtils.Offset_Hours(TimestampUtils.FromSeconds(teamMemberData.GetDelegationExpiredTime()), DateTime.UtcNow);
					this.delegateds[num].SetHour(hour);
				}
				if (this.petalViews != null && num < this.petalViews.Count)
				{
					this.petalViews[num].SetupIfWarning(teamMemberData, true);
				}
				if (this.imgWarningRCs != null && num < this.imgWarningRCs.Count)
				{
					this.imgWarningRCs[num].gameObject.SetActive(teamMemberData.ShouldShowRCWarning());
				}
				num++;
			}
			bool active = ClientData.CommonData.IsFavoriteTeam(data.id);
			this.favoriteImg.SafeActive(active);
			this.roninSpiritView.SetData(data.roninSpirit, data.haveAxieLocked);
			this.UpdateIsCurrentTeam();
		}

		// Token: 0x06007123 RID: 28963 RVA: 0x000F5AFC File Offset: 0x000F3CFC
		public void UpdateIsCurrentTeam()
		{
			if (this.teamData != null)
			{
				bool active = ClientData.CommonData.CurrentTeam == this.teamData.id;
				this.currentTeamTag.SafeActive(active);
			}
		}

		// Token: 0x06007124 RID: 28964 RVA: 0x000F5B35 File Offset: 0x000F3D35
		public void SetSelected(bool selected)
		{
			this.selectedTag.SafeActive(selected);
		}

		// Token: 0x06007125 RID: 28965 RVA: 0x000F5B43 File Offset: 0x000F3D43
		public void OnClick()
		{
			TeamEntryEvent onClickTeam = this.OnClickTeam;
			if (onClickTeam == null)
			{
				return;
			}
			onClickTeam.Invoke(this);
		}

		// Token: 0x04002ED3 RID: 11987
		public TeamEntryEvent OnClickTeam;

		// Token: 0x04002ED4 RID: 11988
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002ED5 RID: 11989
		[SerializeField]
		private List<SpineRenderer> members;

		// Token: 0x04002ED6 RID: 11990
		[SerializeField]
		private List<BanAxieView> banAxieViews;

		// Token: 0x04002ED7 RID: 11991
		[SerializeField]
		private List<Transform> delegatings;

		// Token: 0x04002ED8 RID: 11992
		[SerializeField]
		private List<TimeIcon> delegateds;

		// Token: 0x04002ED9 RID: 11993
		[SerializeField]
		private List<MetamorphPetalView> petalViews;

		// Token: 0x04002EDA RID: 11994
		[SerializeField]
		private List<Image> imgWarningRCs;

		// Token: 0x04002EDB RID: 11995
		[SerializeField]
		private GameObject selectedTag;

		// Token: 0x04002EDD RID: 11997
		[SerializeField]
		private GameObject favoriteImg;

		// Token: 0x04002EDE RID: 11998
		[SerializeField]
		private GameObject currentTeamTag;

		// Token: 0x04002EDF RID: 11999
		[SerializeField]
		private RoninSpiritView roninSpiritView;
	}
}
