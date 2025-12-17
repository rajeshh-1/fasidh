using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D55 RID: 3413
	public class ButtonGameModeBlitz : BaseGameModeButton
	{
		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x060075F8 RID: 30200 RVA: 0x00105EB9 File Offset: 0x001040B9
		public StatusView prefabStatus
		{
			get
			{
				return base.Get<StatusView>("prefabStatus");
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x060075F9 RID: 30201 RVA: 0x00105EC6 File Offset: 0x001040C6
		public RectTransform tfStatuses
		{
			get
			{
				return base.Get<RectTransform>("tfStatuses");
			}
		}

		// Token: 0x060075FA RID: 30202 RVA: 0x00105ED3 File Offset: 0x001040D3
		protected override void Setup()
		{
			this.CheckAndShowStatuses();
		}

		// Token: 0x060075FB RID: 30203 RVA: 0x00105EDC File Offset: 0x001040DC
		private void CheckAndShowStatuses()
		{
			this.prefabStatus.gameObject.SetActive(false);
			if (this._poolView == null)
			{
				this._poolView = new MonoPool<StatusView>(() => UnityEngine.Object.Instantiate<StatusView>(this.prefabStatus, this.tfStatuses));
			}
			this._poolView.ReleaseActiveItems();
			List<string> blitzStatuses = HttpConstants.Current.battle.blitzStatuses;
			if (blitzStatuses == null || blitzStatuses.Count == 0)
			{
				this.tfStatuses.gameObject.SetActive(false);
				return;
			}
			this.tfStatuses.gameObject.SetActive(true);
			foreach (string type in blitzStatuses)
			{
				StatusView statusView = this._poolView.Get();
				statusView.gameObject.SetActive(true);
				statusView.type = type;
				statusView.ShowOnStart();
			}
		}

		// Token: 0x040031A2 RID: 12706
		private MonoPool<StatusView> _poolView;
	}
}
