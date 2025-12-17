using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000795 RID: 1941
	public class EnergyBurstView : MonoBehaviour
	{
		// Token: 0x06005A99 RID: 23193 RVA: 0x000A4C50 File Offset: 0x000A2E50
		public void UpdateBurst(int remnant, int maxRemnant, int burst)
		{
			this.CheckAndCreateDividers(maxRemnant);
			this.textBurst.text = burst.ToString();
			this.textRemnant.text = string.Format("{0}/{1}", remnant, maxRemnant);
			float t = (float)remnant / (float)maxRemnant;
			float endValue = Mathf.Lerp(this.progressRange.from, this.progressRange.to, t);
			this.imageRemnantProgress.DOFillAmount(endValue, 0.25f);
		}

		// Token: 0x06005A9A RID: 23194 RVA: 0x000A4CCC File Offset: 0x000A2ECC
		private void CheckAndCreateDividers(int maxRemnant)
		{
			if (this.lastMaxRemnant == maxRemnant)
			{
				return;
			}
			this.lastMaxRemnant = maxRemnant;
			this.HideAllDividers();
			if (this.lastMaxRemnant <= 5)
			{
				return;
			}
			int num = this.lastMaxRemnant / 5 - 1;
			float num2 = (this.dividerAngleRange.to - this.dividerAngleRange.from) / (float)(num + 1);
			for (int i = 0; i < num; i++)
			{
				this.InitDividers().transform.rotation = Quaternion.Euler(0f, 0f, this.dividerAngleRange.from + num2 * (float)(i + 1));
			}
		}

		// Token: 0x06005A9B RID: 23195 RVA: 0x000A4D60 File Offset: 0x000A2F60
		private Transform InitDividers()
		{
			Transform transform = this.dividers.Find((Transform r) => !r.gameObject.activeSelf);
			if (transform == null)
			{
				transform = UnityEngine.Object.Instantiate<Transform>(this.prefabDivider, this.contentDividers);
				this.dividers.Add(transform);
			}
			transform.SafeActive(true);
			transform.Rotate(Vector3.zero);
			return transform;
		}

		// Token: 0x06005A9C RID: 23196 RVA: 0x000A4DD4 File Offset: 0x000A2FD4
		private void HideAllDividers()
		{
			foreach (Transform trans in this.dividers)
			{
				trans.SafeActive(false);
			}
		}

		// Token: 0x04001B2B RID: 6955
		[SerializeField]
		private Transform contentDividers;

		// Token: 0x04001B2C RID: 6956
		[SerializeField]
		private Transform prefabDivider;

		// Token: 0x04001B2D RID: 6957
		[SerializeField]
		private TMP_Text textBurst;

		// Token: 0x04001B2E RID: 6958
		[SerializeField]
		private TMP_Text textRemnant;

		// Token: 0x04001B2F RID: 6959
		[SerializeField]
		private Image imageRemnantProgress;

		// Token: 0x04001B30 RID: 6960
		[SerializeField]
		private EnergyBurstView.Range progressRange;

		// Token: 0x04001B31 RID: 6961
		[SerializeField]
		private EnergyBurstView.Range dividerAngleRange;

		// Token: 0x04001B32 RID: 6962
		private List<Transform> dividers = new List<Transform>();

		// Token: 0x04001B33 RID: 6963
		private int lastMaxRemnant;

		// Token: 0x02000796 RID: 1942
		[Serializable]
		private class Range
		{
			// Token: 0x04001B34 RID: 6964
			public float from;

			// Token: 0x04001B35 RID: 6965
			public float to;
		}
	}
}
