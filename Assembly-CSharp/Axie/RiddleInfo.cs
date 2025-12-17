using System;
using AxieCore.Singleton;
using UIManagement;

namespace Axie
{
	// Token: 0x020011F1 RID: 4593
	public class RiddleInfo : BaseUIView
	{
		// Token: 0x06008878 RID: 34936 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x06008879 RID: 34937 RVA: 0x0013D824 File Offset: 0x0013BA24
		public static void ShowPopup()
		{
			UnitySingleton<UIManager>.instance.Show("Battle/RiddleInfo", LayerType.Popup, ViewTransitionType.Active, null, null, LayerQueueType.Normal, "", 0.8f, false, null);
		}
	}
}
