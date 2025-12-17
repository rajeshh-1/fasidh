using System;
using AxieCore.Singleton;
using Core;
using Newtonsoft.Json;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000F8A RID: 3978
	[Serializable]
	public class InitBaseSystemsJob : Job
	{
		// Token: 0x06007E4F RID: 32335 RVA: 0x0011B490 File Offset: 0x00119690
		protected override void Execute()
		{
			UnitySingleton<GameServerAPI>.TouchInstance();
			UnitySingleton<GameServerAPI>.instance.RestoreBeforeLoginStates();
			if (InitBaseSystemsJob.isInitialized)
			{
				return;
			}
			InitBaseSystemsJob.isInitialized = true;
			JsonConvert.DefaultSettings = (() => GameDefines.serializerSettings);
			UnitySingleton<ResolutionManager>.instance.UpdateAppResolution();
			foreach (GameObject gameObject in this.monoSystems)
			{
				if (gameObject != null)
				{
					UnityEngine.Object.Instantiate<GameObject>(gameObject);
				}
				else
				{
					Log.Error("Original object is null", this);
				}
			}
			if (!Application.isMobilePlatform)
			{
				foreach (GameObject gameObject2 in this.standaloneMonoSystems)
				{
					if (gameObject2 != null)
					{
						UnityEngine.Object.Instantiate<GameObject>(gameObject2);
					}
					else
					{
						Log.Error("Original object is null", this);
					}
				}
			}
		}

		// Token: 0x040038B8 RID: 14520
		[SerializeField]
		private GameObject[] monoSystems;

		// Token: 0x040038B9 RID: 14521
		[SerializeField]
		private GameObject[] standaloneMonoSystems;

		// Token: 0x040038BA RID: 14522
		private static bool isInitialized;
	}
}
