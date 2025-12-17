using System;
using AxieCore.Singleton;
using UIManagement;

namespace Home.RoguelikePVE
{
	// Token: 0x020000EF RID: 239
	public class RoguelikeInfo : BaseUIView
	{
		// Token: 0x06000708 RID: 1800 RVA: 0x00013538 File Offset: 0x00011738
		public static void Show()
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeInfo", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}
	}
}
