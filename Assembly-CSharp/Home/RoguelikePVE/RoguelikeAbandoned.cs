using System;
using AxieCore.Singleton;
using UIManagement;

namespace Home.RoguelikePVE
{
	// Token: 0x02000115 RID: 277
	public class RoguelikeAbandoned : BaseUIView
	{
		// Token: 0x060007EB RID: 2027 RVA: 0x00015E40 File Offset: 0x00014040
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Roguelike/RoguelikeAbandoned", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}
	}
}
