using System;
using System.Linq;
using EasyButtons;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000A32 RID: 2610
	public class PlayerProfileView : MonoBehaviour
	{
		// Token: 0x06006490 RID: 25744 RVA: 0x000CA53F File Offset: 0x000C873F
		public void SetInfo(IProfileData data)
		{
			this.profile = data;
			this.Refresh();
		}

		// Token: 0x06006491 RID: 25745 RVA: 0x000CA54E File Offset: 0x000C874E
		public void SetState(RemoteStateData state)
		{
			this.stateData = state;
			TMP_Text tmp = this.stateText;
			RemoteStateData remoteStateData = this.stateData;
			tmp.SafeText((remoteStateData != null) ? remoteStateData.state.ToString().ToTitleCase().Replace("_", " ") : null);
		}

		// Token: 0x06006492 RID: 25746 RVA: 0x000CA590 File Offset: 0x000C8790
		public void Refresh()
		{
			if (this.profile == null)
			{
				return;
			}
			this.addressText.SafeText(this.profile.userID);
			this.nameText.SafeText(this.profile.name);
			this.avatarView.Setup(this.profile);
			bool flag = AdminService.GetPlayers().Any((IProfileData x) => x.userID == this.profile.userID);
			this.buttonAdd.SafeActive(!flag);
			this.buttonRemove.SafeActive(flag);
			this.buttonWatch.SafeActive(true);
		}

		// Token: 0x06006493 RID: 25747 RVA: 0x000CA621 File Offset: 0x000C8821
		[Button]
		public void AdminWatch()
		{
			UnityAction<PlayerProfileView> unityAction = this.onWatch;
			if (unityAction == null)
			{
				return;
			}
			unityAction(this);
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x000CA634 File Offset: 0x000C8834
		[Button]
		public void AdminAdd()
		{
			AdminService.AddPlayer(new IProfileData[]
			{
				this.profile
			});
			this.Refresh();
		}

		// Token: 0x06006495 RID: 25749 RVA: 0x000CA650 File Offset: 0x000C8850
		[Button]
		public void AdminRemove()
		{
			AdminService.RemovePlayer(new IProfileData[]
			{
				this.profile
			});
			this.Refresh();
			base.gameObject.SafeActive(false);
		}

		// Token: 0x04002662 RID: 9826
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002663 RID: 9827
		[SerializeField]
		private TextMeshProUGUI addressText;

		// Token: 0x04002664 RID: 9828
		[SerializeField]
		private TextMeshProUGUI stateText;

		// Token: 0x04002665 RID: 9829
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x04002666 RID: 9830
		[SerializeField]
		private Button buttonAdd;

		// Token: 0x04002667 RID: 9831
		[SerializeField]
		private Button buttonRemove;

		// Token: 0x04002668 RID: 9832
		[SerializeField]
		private Button buttonWatch;

		// Token: 0x04002669 RID: 9833
		public IProfileData profile;

		// Token: 0x0400266A RID: 9834
		public RemoteStateData stateData;

		// Token: 0x0400266B RID: 9835
		public UnityAction<PlayerProfileView> onWatch;
	}
}
