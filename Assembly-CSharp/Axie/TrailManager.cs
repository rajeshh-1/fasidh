using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using DG.Tweening;
using UnityEngine;

namespace Axie
{
	// Token: 0x020007B0 RID: 1968
	[UnitySingleton(UnitySingletonAttribute.Type.ExistsInScene, true, "", false, new string[]
	{

	})]
	public class TrailManager : UnitySingleton<TrailManager>
	{
		// Token: 0x06005B15 RID: 23317 RVA: 0x000A6D7A File Offset: 0x000A4F7A
		public void ShowTrail(Transform from, Transform to, int numberOfTrail, Action onComplete = null)
		{
			this.ShowTrail(from.position, to.position, numberOfTrail, onComplete);
		}

		// Token: 0x06005B16 RID: 23318 RVA: 0x000A6D91 File Offset: 0x000A4F91
		public void ShowTrail(Vector3 from, Vector3 to, int numberOfTrail, Action onComplete = null)
		{
			base.StartCoroutine(this.ShowTrailWait(from, to, numberOfTrail, onComplete));
		}

		// Token: 0x06005B17 RID: 23319 RVA: 0x000A6DA5 File Offset: 0x000A4FA5
		public IEnumerator ShowTrailWait(Vector3 from, Vector3 to, int numberOfTrail, Action onComplete = null)
		{
			for (int j = this.trails.Count((GameObject x) => !x.activeSelf); j < numberOfTrail; j++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.template, Vector3.zero, Quaternion.identity, this.template.transform.parent);
				gameObject.transform.localScale = Vector3.one;
				gameObject.SetActive(false);
				this.trails.Add(gameObject);
			}
			int counter = 0;
			int num2;
			for (int i = 0; i < this.trails.Count; i = num2 + 1)
			{
				GameObject go = this.trails[i];
				if (!go.activeSelf)
				{
					go.SetActive(true);
					go.transform.position = from;
					Sequence sequence = DOTween.Sequence();
					sequence.Append(go.transform.DOBlendableMoveBy(to - from, 0.5f, false).SetEase(Ease.InCubic));
					sequence.AppendInterval(0.5f);
					sequence.OnComplete(delegate
					{
						go.SetActive(false);
					});
					float num = 0.25f;
					float duration2 = 0.5f - num;
					float dyy = 2f + UnityEngine.Random.Range(-1.5f, 1.5f);
					go.transform.DOBlendableMoveBy(new Vector3(0f, dyy, 0f), num, false).OnComplete(delegate
					{
						go.transform.DOBlendableMoveBy(new Vector3(0f, -dyy, 0f), duration2, false).SetEase(Ease.InQuad);
					}).SetEase(Ease.InOutQuad);
					num2 = counter;
					counter = num2 + 1;
					if (counter >= numberOfTrail)
					{
						break;
					}
					yield return new WaitForSeconds(UnityEngine.Random.Range(0.01f, 0.04f));
				}
				num2 = i;
			}
			this.RunAfterSeconds(0.5f * (float)numberOfTrail, onComplete);
			yield break;
		}

		// Token: 0x04001B91 RID: 7057
		public GameObject template;

		// Token: 0x04001B92 RID: 7058
		private readonly List<GameObject> trails = new List<GameObject>();

		// Token: 0x04001B93 RID: 7059
		private const float intervalFrom = 0.01f;

		// Token: 0x04001B94 RID: 7060
		private const float intervalTo = 0.04f;

		// Token: 0x04001B95 RID: 7061
		private const float mainDuration = 0.5f;

		// Token: 0x04001B96 RID: 7062
		private const Ease mainEase = Ease.InCubic;

		// Token: 0x04001B97 RID: 7063
		private const float moveUp = 2f;

		// Token: 0x04001B98 RID: 7064
		private const float moveUpDelta = 1.5f;

		// Token: 0x04001B99 RID: 7065
		private const float subDuration1 = 0.5f;

		// Token: 0x04001B9A RID: 7066
		private const Ease subEase1 = Ease.InOutQuad;

		// Token: 0x04001B9B RID: 7067
		private const Ease subEase2 = Ease.InQuad;

		// Token: 0x04001B9C RID: 7068
		private const float waitTrailFinish = 0.5f;
	}
}
