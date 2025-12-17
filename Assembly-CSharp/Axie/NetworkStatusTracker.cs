using System;
using AxieCore.Singleton;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02001189 RID: 4489
	public class NetworkStatusTracker : MonoBehaviour
	{
		// Token: 0x06008677 RID: 34423 RVA: 0x0013796C File Offset: 0x00135B6C
		private void OnEnable()
		{
			this.RegisterNetworkTracker();
		}

		// Token: 0x06008678 RID: 34424 RVA: 0x00137974 File Offset: 0x00135B74
		private void OnDisable()
		{
			this.DeregisterNetworkTracker();
		}

		// Token: 0x06008679 RID: 34425 RVA: 0x0013797C File Offset: 0x00135B7C
		public void Active(bool active)
		{
			this.icon.gameObject.SetActive(active);
			if (this.blockObjs != null)
			{
				foreach (Transform transform in this.blockObjs)
				{
					transform.gameObject.SetActive(active);
					transform.SetAsLastSibling();
				}
			}
		}

		// Token: 0x0600867A RID: 34426 RVA: 0x001379CC File Offset: 0x00135BCC
		public void DuplicateConnectionDetected()
		{
			BattleConnector.instance.SetOfflineMode(true);
			BattleConnector.instance.Disconnect(false);
			UnityEngine.Object.Destroy(UnitySingleton<NetworkStatusHelper>.instance.gameObject);
			UnitySingleton<UIManager>.instance.ShowMessagePopup(I2L.notice, I2L.duplicate_login + "\n" + I2L.exit, false, new UnityAction(Main.Quit), true);
			Time.timeScale = 0f;
		}

		// Token: 0x04003F4B RID: 16203
		[SerializeField]
		private GameObject icon;

		// Token: 0x04003F4C RID: 16204
		private Transform[] blockObjs;
	}
}
