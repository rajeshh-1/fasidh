using System;
using System.Collections;
using Core;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F64 RID: 3940
	public class CheckMaintenanceJob : CoroutineJob
	{
		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06007DC9 RID: 32201 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007DCA RID: 32202 RVA: 0x00119445 File Offset: 0x00117645
		protected override IEnumerator ExecuteCoroutine()
		{
			SignalHub.BindOnce<BypassMaintenanceScreen>(delegate(BypassMaintenanceScreen _)
			{
				this.bypass = true;
				MaintenancePopup maintenancePopup2 = this.maintenancePopup;
				if (maintenancePopup2 != null)
				{
					maintenancePopup2.Hide();
				}
				base.Complete();
			});
			do
			{
				RemoteConfigData remoteConfigData = GameServerAPI.RemoteConfigData;
				if (remoteConfigData.sm == null || !remoteConfigData.sm.isInMaintenance)
				{
					goto IL_117;
				}
				DateTime from = remoteConfigData.sm.from.FromUnixTimeS();
				DateTime dateTime = remoteConfigData.sm.to.FromUnixTimeS();
				this.ShowMaintenancePopup(from, dateTime, remoteConfigData.sm.message);
				int a = (int)(dateTime - DateTime.UtcNow.ToUniversalTime()).TotalSeconds;
				int loadConfigInterval = HttpConstants.Current.common.loadConfigInterval;
				yield return new WaitForSecondsRealtime((float)Mathf.Min(a, loadConfigInterval));
				yield return new FetchRemoteConfigJob(false).StartAndWait();
			}
			while (!this.bypass);
			yield break;
			IL_117:
			MaintenancePopup maintenancePopup = this.maintenancePopup;
			if (maintenancePopup != null)
			{
				maintenancePopup.Hide();
			}
			yield break;
		}

		// Token: 0x06007DCB RID: 32203 RVA: 0x00119454 File Offset: 0x00117654
		private void ShowMaintenancePopup(DateTime from, DateTime to, string message)
		{
			if (this.maintenancePopup == null)
			{
				MaintenancePopup original = Resources.Load<MaintenancePopup>("Prefabs/MaintenancePopup");
				this.maintenancePopup = UnityEngine.Object.Instantiate<MaintenancePopup>(original);
			}
			this.maintenancePopup.Show(from, to, message, null);
		}

		// Token: 0x04003850 RID: 14416
		private bool bypass;

		// Token: 0x04003851 RID: 14417
		private MaintenancePopup maintenancePopup;
	}
}
