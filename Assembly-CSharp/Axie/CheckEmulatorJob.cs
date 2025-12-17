using System;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000F5D RID: 3933
	public class CheckEmulatorJob : Job
	{
		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06007DAE RID: 32174 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06007DAF RID: 32175 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		protected override bool CompleteAfterExecution
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007DB0 RID: 32176 RVA: 0x00119025 File Offset: 0x00117225
		protected override void Execute()
		{
			if (EmulatorDetector.IsEmulator())
			{
				UnitySingleton<UIManager>.instance.ShowMessagePopup("Error", "You are in an emulator.", "Exit", false, new UnityAction(Main.Quit), true);
				return;
			}
			base.Complete();
		}

		// Token: 0x0400383D RID: 14397
		private const string sError = "Error";

		// Token: 0x0400383E RID: 14398
		private const string sEmulatorNotice = "You are in an emulator.";

		// Token: 0x0400383F RID: 14399
		private const string sExit = "Exit";
	}
}
