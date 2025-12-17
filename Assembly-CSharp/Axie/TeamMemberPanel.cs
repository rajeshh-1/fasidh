using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000C98 RID: 3224
	public class TeamMemberPanel : MonoBehaviour
	{
		// Token: 0x06007184 RID: 29060 RVA: 0x000F7754 File Offset: 0x000F5954
		public void SetInfo(TeamMemberData axie)
		{
			this.data = axie;
			this.tmpName.SafeActive(this.data.IsValid);
			this.avatar.SafeActive(this.data.IsValid);
			this.classView.SafeActive(this.data.IsValid);
			this.buttonEdit.SafeActive(this.data.IsValid);
			this.buttonAdd.SafeActive(!this.data.IsValid);
			this.blockchainIconView.SafeActive(this.data.IsValid);
			this.banAxieView.SafeActive(this.data.IsValid);
			this.petalView.SafeActive(this.data.IsValid);
			if (this.data.IsValid)
			{
				this.blockchainIconView.AxieData = this.data;
				this.banAxieView.BanInfo = this.data.bannedInfo;
				this.petalView.SetupIfWarning(this.data, true);
				this.tmpName.SafeText(this.data.Name());
				this.classView.SetClass(this.data.morphOrOriginClass).ShowFrameMorph(this.data.IsClassMorphed());
				this.avatar.RenderAsync(this.data);
				bool active = false;
				bool flag = false;
				this.data.ownership = DelegationUtils.GetMyAxieOwnership(this.data.Id);
				if (this.data.ownership != null)
				{
					active = this.data.IsDelegating();
					flag = this.data.IsDelegated();
					if (flag)
					{
						double hour = TimestampUtils.Offset_Hours(TimestampUtils.FromSeconds(axie.ownership.ExpiredTime), DateTime.UtcNow);
						this.delegatedIcon.SetHour(hour);
					}
				}
				this.delegating.SafeActive(active);
				this.delegatedIcon.SafeActive(flag);
				TooltipAxieView tooltipAxieView;
				if (this.delegating.GetComponent(out tooltipAxieView))
				{
					tooltipAxieView.AxieId = this.data.Id;
				}
				if (this.delegatedIcon.GetComponent(out tooltipAxieView))
				{
					tooltipAxieView.AxieId = this.data.Id;
					return;
				}
			}
			else
			{
				this.delegating.SafeActive(false);
				this.delegatedIcon.SafeActive(false);
			}
		}

		// Token: 0x06007185 RID: 29061 RVA: 0x000F7991 File Offset: 0x000F5B91
		public void OnClickView()
		{
			if (this.data.IsValid)
			{
				Action<TeamMemberPanel> onClickToView = this.OnClickToView;
				if (onClickToView == null)
				{
					return;
				}
				onClickToView(this);
			}
		}

		// Token: 0x06007186 RID: 29062 RVA: 0x000F79B1 File Offset: 0x000F5BB1
		public void OnClickButtonAddOrChange()
		{
			Action<TeamMemberPanel> onClickToChange = this.OnClickToChange;
			if (onClickToChange == null)
			{
				return;
			}
			onClickToChange(this);
		}

		// Token: 0x04002F23 RID: 12067
		public TextMeshProUGUI tmpName;

		// Token: 0x04002F24 RID: 12068
		public MorphClassView classView;

		// Token: 0x04002F25 RID: 12069
		public SpineRenderer avatar;

		// Token: 0x04002F26 RID: 12070
		public TeamMemberData data;

		// Token: 0x04002F27 RID: 12071
		public Action<TeamMemberPanel> OnClickToChange;

		// Token: 0x04002F28 RID: 12072
		public Action<TeamMemberPanel> OnClickToView;

		// Token: 0x04002F29 RID: 12073
		[SerializeField]
		private Button buttonEdit;

		// Token: 0x04002F2A RID: 12074
		[SerializeField]
		private Button buttonAdd;

		// Token: 0x04002F2B RID: 12075
		[SerializeField]
		private BlockchainIconView blockchainIconView;

		// Token: 0x04002F2C RID: 12076
		[SerializeField]
		private BanAxieView banAxieView;

		// Token: 0x04002F2D RID: 12077
		[SerializeField]
		private MetamorphPetalView petalView;

		// Token: 0x04002F2E RID: 12078
		[SerializeField]
		private Transform delegating;

		// Token: 0x04002F2F RID: 12079
		[SerializeField]
		private TimeIcon delegatedIcon;
	}
}
