using System;
using System.Collections;
using AxieCore.Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Axie.Tutorial
{
	// Token: 0x02001270 RID: 4720
	public class BattleTutorialTrigger : MonoBehaviour
	{
		// Token: 0x06008B49 RID: 35657 RVA: 0x00147AC0 File Offset: 0x00145CC0
		public static BattleTutorialTrigger ShowSkip(bool show)
		{
			BattleTutorialTrigger battleTutorialTrigger = UnityEngine.Object.FindObjectOfType<BattleTutorialTrigger>();
			if (battleTutorialTrigger)
			{
				battleTutorialTrigger.buttonSkip.SafeActive(show);
			}
			return battleTutorialTrigger;
		}

		// Token: 0x06008B4A RID: 35658 RVA: 0x00147AE8 File Offset: 0x00145CE8
		public void OnClickSkip()
		{
			BattleTutorialManager battleTutorialManager = UnityEngine.Object.FindObjectOfType<BattleTutorialManager>();
			if (battleTutorialManager)
			{
				battleTutorialManager.OnSkip();
			}
		}

		// Token: 0x06008B4B RID: 35659 RVA: 0x00147B09 File Offset: 0x00145D09
		private IEnumerator Start()
		{
			BattleStage stageAs = UnitySingleton<StageManager>.instance.GetStageAs<BattleStage>();
			if (stageAs == null)
			{
				Log.Error("Null battleStage", null);
				yield break;
			}
			if (!((BattleGameInfo)stageAs.battleInfo).battleType.Contains("tutorial"))
			{
				UnityEngine.Object.Destroy(this);
				yield break;
			}
			new GameObject("BattleTutorialManager", new Type[]
			{
				typeof(BattleTutorialManager)
			});
			yield break;
		}

		// Token: 0x0400422B RID: 16939
		public Button buttonSkip;
	}
}
