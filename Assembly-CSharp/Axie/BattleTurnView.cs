using System;
using System.Collections;
using TMPro;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200078B RID: 1931
	public class BattleTurnView : BaseUIView
	{
		// Token: 0x06005A66 RID: 23142 RVA: 0x000A40FB File Offset: 0x000A22FB
		protected override void OnBeforeShow(object initData)
		{
			this.viewData = (BattleTurnView.ViewData)initData;
		}

		// Token: 0x06005A67 RID: 23143 RVA: 0x000A410C File Offset: 0x000A230C
		protected override void OnShown()
		{
			AddressBookStateCache.GetProfile(this.viewData.userID, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = this.viewData.userID,
						name = this.viewData.userID
					};
				}
				this.avatarView.Setup(profile);
			});
			this.tmpMessage.SafeText(this.viewData.yourTurn ? I2L.you_go_first : I2L.you_go_second);
			base.StartCoroutine(this.WaitToHide());
		}

		// Token: 0x06005A68 RID: 23144 RVA: 0x000A4166 File Offset: 0x000A2366
		private IEnumerator WaitToHide()
		{
			yield return new WaitForSeconds(1f);
			this.Hide();
			yield break;
		}

		// Token: 0x06005A69 RID: 23145 RVA: 0x000A4175 File Offset: 0x000A2375
		protected override void OnHided()
		{
			base.OnHided();
			Action onHidden = this.viewData.onHidden;
			if (onHidden == null)
			{
				return;
			}
			onHidden();
		}

		// Token: 0x04001AFC RID: 6908
		[SerializeField]
		private TextMeshProUGUI tmpMessage;

		// Token: 0x04001AFD RID: 6909
		[SerializeField]
		private UserAvatarView avatarView;

		// Token: 0x04001AFE RID: 6910
		private BattleTurnView.ViewData viewData;

		// Token: 0x0200078C RID: 1932
		public class ViewData
		{
			// Token: 0x04001AFF RID: 6911
			public bool yourTurn;

			// Token: 0x04001B00 RID: 6912
			public string userID;

			// Token: 0x04001B01 RID: 6913
			public Action onHidden;
		}
	}
}
