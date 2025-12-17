using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AE0 RID: 2784
	public class DelegationText : MonoBehaviour
	{
		// Token: 0x0600684E RID: 26702 RVA: 0x000D7578 File Offset: 0x000D5778
		public void SetModeDelegated()
		{
			this._imgBackground.SafeSprite(this._sprDelegated);
			this._exclamation.SafeActive(true);
			this._txtMessage.color = this._colorDelegated;
			SeasonInfo currentSeason = UnitySingleton<SeasonService>.instance.GetCurrentSeason();
			this._exclamation.SafeActive(currentSeason != null);
		}

		// Token: 0x0600684F RID: 26703 RVA: 0x000D75CD File Offset: 0x000D57CD
		public void SetModeDelegating()
		{
			this._imgBackground.SafeSprite(this._sprDelegating);
			this._exclamation.SafeActive(false);
			this._txtMessage.color = this._colorDelegating;
		}

		// Token: 0x04002959 RID: 10585
		[SerializeField]
		private TMP_Text _txtMessage;

		// Token: 0x0400295A RID: 10586
		[SerializeField]
		private Transform _exclamation;

		// Token: 0x0400295B RID: 10587
		[SerializeField]
		private Image _imgBackground;

		// Token: 0x0400295C RID: 10588
		[SerializeField]
		private Sprite _sprDelegating;

		// Token: 0x0400295D RID: 10589
		[SerializeField]
		private Sprite _sprDelegated;

		// Token: 0x0400295E RID: 10590
		[SerializeField]
		private Color _colorDelegating;

		// Token: 0x0400295F RID: 10591
		[SerializeField]
		private Color _colorDelegated;
	}
}
