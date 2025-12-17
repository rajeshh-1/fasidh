using System;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000D59 RID: 3417
	public class ButtonTournament : MonoBehaviour
	{
		// Token: 0x0600760E RID: 30222 RVA: 0x001064E2 File Offset: 0x001046E2
		public void OnClick()
		{
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.coming_soon, true, null, true);
			SignalHub.Emit<ScreenChangeSignal>(new ScreenChangeSignal("queue_tournament", "lobby_arena"));
		}
	}
}
