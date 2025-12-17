using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Origin.State;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000798 RID: 1944
	public class EnergyView : MonoBehaviour
	{
		// Token: 0x06005AA2 RID: 23202 RVA: 0x000A4E58 File Offset: 0x000A3058
		public void SetEnergy(int energy)
		{
			foreach (GameObject gameObject in this.normalGameObjects)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(energy <= 0);
				}
			}
			foreach (GameObject gameObject2 in this.activeGameObjects)
			{
				if (gameObject2 != null)
				{
					gameObject2.SetActive(energy > 0);
				}
			}
			if (this.grayScale != null)
			{
				this.grayScale.SetGrayscaleForce((float)((energy > 0) ? 0 : 1));
			}
			if (this.lightParent && this.lightTemplate)
			{
				float num = (1f - this.lightMinAlpha) / (float)(energy - 1);
				float num2 = UnityEngine.Random.Range(0f, 90f);
				for (int j = 0; j < energy; j++)
				{
					if (this.lights.Count <= j)
					{
						EnergyLight energyLight = UnityEngine.Object.Instantiate<EnergyLight>(this.lightTemplate, Vector3.zero, Quaternion.Euler(0f, 0f, 0f), this.lightParent);
						energyLight.gameObject.SetActive(true);
						this.lights.Add(energyLight);
					}
					this.FadeIn(this.lights[j], 1f - (float)j * num);
					EnergyLight energyLight2 = this.lights[j];
					num2 += UnityEngine.Random.Range(this.lightStepRotation - 5f, this.lightStepRotation + 5f);
					float x = UnityEngine.Random.Range(this.lightMoveDelta - 10f, this.lightMoveDelta + 10f);
					float d = (float)((UnityEngine.Random.Range(0, 2) % 2 == 0) ? 1 : -1);
					float duration = UnityEngine.Random.Range(this.lightMoveDuration - 1f, this.lightMoveDuration + 1f);
					Vector3 vector = d * this.Rotate(new Vector3(x, 0f, 0f), num2);
					energyLight2.rectTransform.anchoredPosition = vector;
					energyLight2.rectTransform.DOAnchorPos(-vector, duration, false).SetLoops(-1, LoopType.Yoyo).SetEase(this.ease);
				}
				int num3 = energy;
				while (num3 >= 0 && num3 < this.lights.Count)
				{
					this.FadeOut(this.lights[num3]);
					num3++;
				}
			}
		}

		// Token: 0x06005AA3 RID: 23203 RVA: 0x000A50B8 File Offset: 0x000A32B8
		public Vector2 Rotate(Vector2 v, float degrees)
		{
			float f = degrees * 0.017453292f;
			float num = Mathf.Sin(f);
			float num2 = Mathf.Cos(f);
			float x = v.x;
			float y = v.y;
			return new Vector2(num2 * x - num * y, num * x + num2 * y);
		}

		// Token: 0x06005AA4 RID: 23204 RVA: 0x000A50FA File Offset: 0x000A32FA
		private void FadeIn(EnergyLight light, float max)
		{
			light.broken.gameObject.SetActive(false);
			light.normal.gameObject.SetActive(true);
		}

		// Token: 0x06005AA5 RID: 23205 RVA: 0x000A511E File Offset: 0x000A331E
		private void FadeOut(EnergyLight light)
		{
			light.normal.gameObject.SetActive(false);
			light.broken.gameObject.SetActive(true);
		}

		// Token: 0x04001B38 RID: 6968
		public GameObject[] normalGameObjects;

		// Token: 0x04001B39 RID: 6969
		public GameObject[] activeGameObjects;

		// Token: 0x04001B3A RID: 6970
		public Transform lightParent;

		// Token: 0x04001B3B RID: 6971
		public EnergyLight lightTemplate;

		// Token: 0x04001B3C RID: 6972
		public UIGrayScale grayScale;

		// Token: 0x04001B3D RID: 6973
		private readonly Ease ease = Ease.InOutSine;

		// Token: 0x04001B3E RID: 6974
		private readonly float lightMinAlpha = 0.5f;

		// Token: 0x04001B3F RID: 6975
		private readonly float lightMoveDelta = 30f;

		// Token: 0x04001B40 RID: 6976
		private readonly float lightMoveDuration = 4f;

		// Token: 0x04001B41 RID: 6977
		private readonly List<EnergyLight> lights = new List<EnergyLight>();

		// Token: 0x04001B42 RID: 6978
		private readonly float lightStepRotation = 40f;

		// Token: 0x04001B43 RID: 6979
		public PlayerState playerState;
	}
}
