using System;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02001187 RID: 4487
	[UnitySingleton(UnitySingletonAttribute.Type.CreateOnNewGameObject, false, "", false, new string[]
	{
		"Splash"
	})]
	public class NetworkStatusHelper : UnitySingleton<NetworkStatusHelper>
	{
		// Token: 0x0600866C RID: 34412 RVA: 0x0013780E File Offset: 0x00135A0E
		private void Start()
		{
			this.delay = this.DELAYTIME;
		}

		// Token: 0x0600866D RID: 34413 RVA: 0x0013781C File Offset: 0x00135A1C
		private void Update()
		{
			bool flag = Application.internetReachability != NetworkReachability.NotReachable && GlobalFlags.NetworkAvailable;
			if (flag != this.rencetNetworkAvailable)
			{
				if (flag)
				{
					this.OnStatusChanged(true);
					return;
				}
				this.delay -= Time.unscaledDeltaTime;
				if (this.delay <= 0f)
				{
					this.OnStatusChanged(false);
				}
			}
		}

		// Token: 0x0600866E RID: 34414 RVA: 0x00137874 File Offset: 0x00135A74
		private void OnEnable()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
			WebSocketConnector.jsonResponseEvent.AddListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x0600866F RID: 34415 RVA: 0x001378A2 File Offset: 0x00135AA2
		private void OnDisable()
		{
			WebSocketConnector.jsonResponseEvent.RemoveListener(new UnityAction<ResponseJson>(this.OnJsonResponseEvent));
		}

		// Token: 0x06008670 RID: 34416 RVA: 0x001378BA File Offset: 0x00135ABA
		private void OnJsonResponseEvent(IResponseJson res)
		{
			if (this.tracker == null)
			{
				return;
			}
			if (res.messageType == 130)
			{
				this.tracker.DuplicateConnectionDetected();
			}
		}

		// Token: 0x06008671 RID: 34417 RVA: 0x001378E3 File Offset: 0x00135AE3
		public void RegisterNetworkTracker(NetworkStatusTracker t)
		{
			this.tracker = t;
		}

		// Token: 0x06008672 RID: 34418 RVA: 0x001378EC File Offset: 0x00135AEC
		public void DeregisterNetworkTracker(NetworkStatusTracker t)
		{
			this.tracker = null;
		}

		// Token: 0x06008673 RID: 34419 RVA: 0x001378F5 File Offset: 0x00135AF5
		private void OnStatusChanged(bool networkAvailable)
		{
			this.rencetNetworkAvailable = networkAvailable;
			this.delay = this.DELAYTIME;
			if (this.tracker == null)
			{
				return;
			}
			this.tracker.Active(!networkAvailable);
		}

		// Token: 0x04003F47 RID: 16199
		private float delay;

		// Token: 0x04003F48 RID: 16200
		private readonly float DELAYTIME = 3f;

		// Token: 0x04003F49 RID: 16201
		private bool rencetNetworkAvailable = true;

		// Token: 0x04003F4A RID: 16202
		private NetworkStatusTracker tracker;
	}
}
