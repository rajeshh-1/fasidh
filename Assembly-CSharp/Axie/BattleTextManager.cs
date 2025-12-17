using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000876 RID: 2166
	[UnitySingleton(UnitySingletonAttribute.Type.ExistsInScene, true, "", false, new string[]
	{

	})]
	public class BattleTextManager : UnitySingleton<BattleTextManager>
	{
		// Token: 0x06005E3A RID: 24122 RVA: 0x000B34E1 File Offset: 0x000B16E1
		protected override void Awake()
		{
			base.Awake();
			base.StartCoroutine(this.CleanUpStackInfo());
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x000B34F8 File Offset: 0x000B16F8
		public void SpawnText(string msg, Color color, Vector3 worldPos, BattleText.Template template = BattleText.Template.None, int mode = 0, float delay = 0f, bool stack = false)
		{
			Vector3 vector = base.GetComponent<RectTransform>().InverseTransformPoint(worldPos);
			BattleText textWhiteStrokeFromPool = this.GetTextWhiteStrokeFromPool();
			textWhiteStrokeFromPool.transform.localPosition = vector;
			textWhiteStrokeFromPool.SetContent(msg, template);
			textWhiteStrokeFromPool.color = color;
			if (stack)
			{
				float textStackDelay = this.GetTextStackDelay(vector, delay);
				textWhiteStrokeFromPool.SetTransitionMode(mode, textStackDelay);
				return;
			}
			textWhiteStrokeFromPool.SetTransitionMode(mode, delay);
		}

		// Token: 0x06005E3C RID: 24124 RVA: 0x000B3558 File Offset: 0x000B1758
		private float GetTextStackDelay(Vector3 localPos, float delay = 0f)
		{
			BattleTextManager.TextStackInfo textStackInfo = this.textStackInfos.Find((BattleTextManager.TextStackInfo info) => Vector3.Distance(info.position, localPos) <= 0.01f);
			if (textStackInfo == null)
			{
				textStackInfo = new BattleTextManager.TextStackInfo
				{
					position = localPos
				};
				this.textStackInfos.Add(textStackInfo);
			}
			float num = Time.realtimeSinceStartup + delay;
			if (textStackInfo.spawnTimes.Count == 0)
			{
				textStackInfo.spawnTimes.Add(num);
				return delay;
			}
			float num2 = Mathf.Max(textStackInfo.spawnTimes.Last<float>() + 0.35f, num);
			textStackInfo.spawnTimes.Add(num2);
			return num2 - Time.realtimeSinceStartup;
		}

		// Token: 0x06005E3D RID: 24125 RVA: 0x000B35F9 File Offset: 0x000B17F9
		private IEnumerator CleanUpStackInfo()
		{
			WaitForSeconds waitTime = new WaitForSeconds(0.35f);
			for (;;)
			{
				BattleTextManager.<>c__DisplayClass7_0 CS$<>8__locals1 = new BattleTextManager.<>c__DisplayClass7_0();
				yield return waitTime;
				CS$<>8__locals1.currentTime = Time.realtimeSinceStartup;
				foreach (BattleTextManager.TextStackInfo textStackInfo in this.textStackInfos)
				{
					List<float> spawnTimes = textStackInfo.spawnTimes;
					Predicate<float> match;
					if ((match = CS$<>8__locals1.<>9__1) == null)
					{
						match = (CS$<>8__locals1.<>9__1 = ((float time) => CS$<>8__locals1.currentTime >= time + 0.35f));
					}
					spawnTimes.RemoveAll(match);
				}
				if (this.textStackInfos.Count > 0)
				{
					this.textStackInfos.RemoveAll((BattleTextManager.TextStackInfo info) => info.spawnTimes.Count == 0);
				}
				CS$<>8__locals1 = null;
			}
			yield break;
		}

		// Token: 0x06005E3E RID: 24126 RVA: 0x000B3608 File Offset: 0x000B1808
		private BattleText GetTextWhiteStrokeFromPool()
		{
			BattleText battleText = this.pool.FirstOrDefault((BattleText x) => !x.gameObject.activeSelf);
			if (battleText == null)
			{
				battleText = UIHelper.New<BattleText>("Battle/BattleText", base.transform);
				battleText.name = string.Format("Battle_WText_{0}", this.pool.Count);
				battleText.transform.SetParent(base.transform);
				this.pool.Add(battleText);
			}
			battleText.gameObject.SetActive(true);
			return battleText;
		}

		// Token: 0x04001F8C RID: 8076
		private const float kTextStackRadius = 0.01f;

		// Token: 0x04001F8D RID: 8077
		private const float kDelayPerStack = 0.35f;

		// Token: 0x04001F8E RID: 8078
		private readonly List<BattleText> pool = new List<BattleText>();

		// Token: 0x04001F8F RID: 8079
		private readonly List<BattleTextManager.TextStackInfo> textStackInfos = new List<BattleTextManager.TextStackInfo>();

		// Token: 0x02000877 RID: 2167
		private class TextStackInfo
		{
			// Token: 0x04001F90 RID: 8080
			public Vector3 position;

			// Token: 0x04001F91 RID: 8081
			public readonly List<float> spawnTimes = new List<float>();
		}
	}
}
