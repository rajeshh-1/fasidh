using System;
using System.Collections;
using System.Diagnostics;
using AxieCore.Singleton;
using Core;
using UIManagement;
using UnityEngine;
using UnityEngine.Events;

namespace Axie
{
	// Token: 0x02000F66 RID: 3942
	public class CheckMultipleInstancesJob : CoroutineJob
	{
		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06007DD4 RID: 32212 RVA: 0x0011901E File Offset: 0x0011721E
		public override float Weight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06007DD5 RID: 32213 RVA: 0x00119602 File Offset: 0x00117802
		protected override IEnumerator ExecuteCoroutine()
		{
			if (Application.isEditor || !HttpConstants.Current.common.checkMultipleInstances || Application.isMobilePlatform)
			{
				yield break;
			}
			string keyProcessId = HttpConstants.Current.profile + "_process_id";
			string b = Utils.MD5File(Environment.GetCommandLineArgs()[0]);
			int currentProcessId = Process.GetCurrentProcess().Id;
			int @int = PlayerPrefs.GetInt(keyProcessId, -1);
			bool flag = false;
			if (@int != -1 && currentProcessId != @int)
			{
				try
				{
					if (Utils.MD5File(Process.GetProcessById(@int).MainModule.FileName) == b)
					{
						Debug.Log("Detect multiple instances");
						UnitySingleton<UIManager>.instance.ShowMessagePopup("Error", "We detect multiple instances of the app are running!", "Exit", false, new UnityAction(Main.Quit), true);
						flag = true;
					}
				}
				catch (Exception)
				{
				}
			}
			if (flag)
			{
				yield return new Enternity();
			}
			PlayerPrefs.SetInt(keyProcessId, currentProcessId);
			PlayerPrefs.Save();
			yield break;
		}
	}
}
