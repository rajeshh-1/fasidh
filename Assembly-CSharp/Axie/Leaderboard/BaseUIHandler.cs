using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Axie.Leaderboard
{
	// Token: 0x0200130D RID: 4877
	public class BaseUIHandler
	{
		// Token: 0x06008E79 RID: 36473 RVA: 0x00152E41 File Offset: 0x00151041
		public virtual void SetupUI(LeaderboardViewV2.View view)
		{
			this._view = view;
		}

		// Token: 0x06008E7A RID: 36474 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void OnShown()
		{
		}

		// Token: 0x06008E7B RID: 36475 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void OnHidden()
		{
		}

		// Token: 0x06008E7C RID: 36476 RVA: 0x000072EE File Offset: 0x000054EE
		public virtual void OnClosed()
		{
		}

		// Token: 0x06008E7D RID: 36477 RVA: 0x00152E4C File Offset: 0x0015104C
		protected void ShowLeaderboardLoading(bool value)
		{
			if (value)
			{
				this._view.imgLoading.gameObject.SetActive(true);
				this._view.imgLoading.transform.DORotate(Vector3.back * 360f, 2f, RotateMode.Fast).SetRelative(true).SetLoops(-1);
				return;
			}
			this._view.imgLoading.gameObject.SetActive(false);
			this._view.imgLoading.transform.DOKill(false);
		}

		// Token: 0x04004464 RID: 17508
		protected LeaderboardViewV2.View _view;
	}
}
