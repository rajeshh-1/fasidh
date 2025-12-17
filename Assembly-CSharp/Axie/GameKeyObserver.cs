using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x0200116B RID: 4459
	public class GameKeyObserver : MonoBehaviour
	{
		// Token: 0x06008603 RID: 34307 RVA: 0x00136360 File Offset: 0x00134560
		private void OnEnable()
		{
			GameKeyObserver.<OnEnable>d__2 <OnEnable>d__;
			<OnEnable>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<OnEnable>d__.<>4__this = this;
			<OnEnable>d__.<>1__state = -1;
			<OnEnable>d__.<>t__builder.Start<GameKeyObserver.<OnEnable>d__2>(ref <OnEnable>d__);
		}

		// Token: 0x06008604 RID: 34308 RVA: 0x00136397 File Offset: 0x00134597
		private void OnDisable()
		{
			this.DeregisterGameKey();
		}

		// Token: 0x06008605 RID: 34309 RVA: 0x0013639F File Offset: 0x0013459F
		private void OnValidate()
		{
			if (this.button == null)
			{
				this.button = base.GetComponent<Button>();
			}
		}

		// Token: 0x04003F27 RID: 16167
		public Button button;

		// Token: 0x04003F28 RID: 16168
		public GameKeyActionType type;
	}
}
