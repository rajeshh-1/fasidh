using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000937 RID: 2359
	public class ShieldDecorateController : MonoBehaviour
	{
		// Token: 0x0600622A RID: 25130 RVA: 0x000C0E0E File Offset: 0x000BF00E
		private void Update()
		{
			if (this.stateType != ShieldDecorateController.StateType.None && !this.anims[(int)this.stateType].isPlaying && this.stateType != ShieldDecorateController.StateType.Broken)
			{
				this.stateType = ShieldDecorateController.StateType.None;
				this.SyncLayer();
			}
		}

		// Token: 0x0600622B RID: 25131 RVA: 0x000C0E44 File Offset: 0x000BF044
		private void SyncLayer()
		{
			for (int i = 0; i < this.anims.Length; i++)
			{
				this.anims[i].gameObject.SetActive(false);
			}
			if (this.stateType == ShieldDecorateController.StateType.None)
			{
				this.normalHolder.SetActive(true);
				return;
			}
			this.normalHolder.SetActive(false);
			this.anims[(int)this.stateType].gameObject.SetActive(true);
		}

		// Token: 0x0600622C RID: 25132 RVA: 0x000C0EB4 File Offset: 0x000BF0B4
		public void NoShield()
		{
			this.stateType = ShieldDecorateController.StateType.None;
			for (int i = 0; i < this.anims.Length; i++)
			{
				this.anims[i].gameObject.SetActive(false);
			}
			this.normalHolder.SetActive(false);
		}

		// Token: 0x0600622D RID: 25133 RVA: 0x000C0EFA File Offset: 0x000BF0FA
		public void ShieldUp()
		{
			this.stateType = ShieldDecorateController.StateType.Up;
			this.SyncLayer();
			this.anims[(int)this.stateType].Play();
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x000C0F1C File Offset: 0x000BF11C
		public void ShieldDown()
		{
			this.stateType = ShieldDecorateController.StateType.Down;
			this.SyncLayer();
			this.anims[(int)this.stateType].Play();
		}

		// Token: 0x0600622F RID: 25135 RVA: 0x000C0F3E File Offset: 0x000BF13E
		public void ShieldBroken()
		{
			this.stateType = ShieldDecorateController.StateType.Broken;
			this.SyncLayer();
			this.anims[(int)this.stateType].Play();
		}

		// Token: 0x040022B7 RID: 8887
		[SerializeField]
		private GameObject normalHolder;

		// Token: 0x040022B8 RID: 8888
		[SerializeField]
		private Animation[] anims = new Animation[3];

		// Token: 0x040022B9 RID: 8889
		private ShieldDecorateController.StateType stateType = ShieldDecorateController.StateType.None;

		// Token: 0x02000938 RID: 2360
		private enum StateType
		{
			// Token: 0x040022BB RID: 8891
			None = -1,
			// Token: 0x040022BC RID: 8892
			Up,
			// Token: 0x040022BD RID: 8893
			Down,
			// Token: 0x040022BE RID: 8894
			Broken,
			// Token: 0x040022BF RID: 8895
			Count
		}
	}
}
