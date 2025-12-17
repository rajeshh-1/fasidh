using System;
using System.Collections;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02001138 RID: 4408
	public abstract class BaseBoostrapScene : MonoBehaviour
	{
		// Token: 0x06008536 RID: 34102
		protected abstract IBaseLauncher[] GetLauncherGameObjects();

		// Token: 0x06008537 RID: 34103 RVA: 0x001129A9 File Offset: 0x00110BA9
		protected virtual void Init()
		{
			UnitySingleton<Main>.TouchInstance();
		}

		// Token: 0x06008538 RID: 34104 RVA: 0x00133D47 File Offset: 0x00131F47
		protected IEnumerator LoadProcess()
		{
			yield return this.WaitForInitGameServerAPI();
			this.OnFinished();
			yield break;
		}

		// Token: 0x06008539 RID: 34105 RVA: 0x00133D56 File Offset: 0x00131F56
		protected IEnumerator WaitForInitGameServerAPI()
		{
			WaitForSeconds shortWait = new WaitForSeconds(0.1f);
			while (!UnitySingleton<GameServerAPI>.instance.isBeforeLoginLoaded)
			{
				yield return shortWait;
			}
			yield break;
		}

		// Token: 0x0600853A RID: 34106 RVA: 0x00133D60 File Offset: 0x00131F60
		protected virtual void OnFinished()
		{
			IBaseLauncher[] launcherGameObjects = this.GetLauncherGameObjects();
			if (launcherGameObjects != null)
			{
				foreach (IBaseLauncher baseLauncher in launcherGameObjects)
				{
					if (baseLauncher.enabled)
					{
						Log.Warning("[" + baseLauncher.name + "] must be deactive before boostrap", null);
					}
					else
					{
						baseLauncher.enabled = true;
					}
				}
			}
			base.enabled = false;
		}
	}
}
