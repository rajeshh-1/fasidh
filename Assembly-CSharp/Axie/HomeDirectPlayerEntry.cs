using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WT.DynamicScroller;

namespace Axie
{
	// Token: 0x02000BDD RID: 3037
	public class HomeDirectPlayerEntry : ScrollerCellView
	{
		// Token: 0x06006D7D RID: 28029 RVA: 0x000E80F0 File Offset: 0x000E62F0
		public void SetInfo(int index, DirectPlayerData playerData)
		{
			this.address = playerData.address;
			this.isListening = false;
			if (playerData.isBattling)
			{
				this.watchButtonText.text = I2L.battling;
			}
			else
			{
				this.watchButtonText.text = I2L.idle;
			}
			this.addressText.text = this.address;
			AddressBookStateCache.GetProfile(this.address, delegate(IProfileData profile)
			{
				if (profile == null)
				{
					profile = new ProfileData
					{
						userID = this.address,
						name = this.address
					};
				}
				this.nameText.SafeText((profile != null) ? profile.name : null);
			});
			this.addedGO.SetActive(playerData.wasAdded);
			this.noneGO.SetActive(!playerData.wasAdded);
		}

		// Token: 0x06006D7E RID: 28030 RVA: 0x000E8187 File Offset: 0x000E6387
		public void OnWatchButtonClicked()
		{
			this.PostHomeEvent(HomeEventID.OnStartListenAddress, this.address);
		}

		// Token: 0x06006D7F RID: 28031 RVA: 0x000072EE File Offset: 0x000054EE
		private void OnStartListenAddressEvent(string param)
		{
		}

		// Token: 0x06006D80 RID: 28032 RVA: 0x000E8196 File Offset: 0x000E6396
		public void OnDeleteButtonClicked()
		{
			this.PostHomeEvent(HomeEventID.OnRemoveDirectAddress, this.address);
		}

		// Token: 0x06006D81 RID: 28033 RVA: 0x000E81A5 File Offset: 0x000E63A5
		public void OnAddButtonClicked()
		{
			this.PostHomeEvent(HomeEventID.OnAddDirectAddress, this.address);
		}

		// Token: 0x04002C8A RID: 11402
		[SerializeField]
		private Button tapZone;

		// Token: 0x04002C8B RID: 11403
		[SerializeField]
		private Image dimLayer;

		// Token: 0x04002C8C RID: 11404
		[SerializeField]
		private GameObject noneGO;

		// Token: 0x04002C8D RID: 11405
		[SerializeField]
		private GameObject addedGO;

		// Token: 0x04002C8E RID: 11406
		[SerializeField]
		private TextMeshProUGUI watchButtonText;

		// Token: 0x04002C8F RID: 11407
		[SerializeField]
		private TextMeshProUGUI nameText;

		// Token: 0x04002C90 RID: 11408
		[SerializeField]
		private TextMeshProUGUI addressText;

		// Token: 0x04002C91 RID: 11409
		private string address;

		// Token: 0x04002C92 RID: 11410
		private bool isListening;
	}
}
