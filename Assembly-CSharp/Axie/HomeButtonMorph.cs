using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000BF8 RID: 3064
	public class HomeButtonMorph : MonoBehaviour
	{
		// Token: 0x06006E0E RID: 28174 RVA: 0x000E9FD7 File Offset: 0x000E81D7
		private void Awake()
		{
			this._btn.AddClickListener(new UnityAction(this.OnClicked));
			base.gameObject.SetActive(HttpConstants.Current.metamorph.enableHomeButton);
		}

		// Token: 0x06006E0F RID: 28175 RVA: 0x000EA00A File Offset: 0x000E820A
		private void OnEnable()
		{
			this._imgNoti.gameObject.SetActive(GameServerAPI.AxiesData.ShouldShowRedDot());
		}

		// Token: 0x06006E10 RID: 28176 RVA: 0x000EA028 File Offset: 0x000E8228
		private void OnClicked()
		{
			UnitySingleton<UIManager>.instance.Show("Metamorph/MetamorphIntro", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}

		// Token: 0x04002CE7 RID: 11495
		[SerializeField]
		private Button _btn;

		// Token: 0x04002CE8 RID: 11496
		[SerializeField]
		private Image _imgNoti;
	}
}
