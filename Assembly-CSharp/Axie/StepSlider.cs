using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000939 RID: 2361
	[RequireComponent(typeof(Slider))]
	public class StepSlider : MonoBehaviour
	{
		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06006231 RID: 25137 RVA: 0x000C0F7B File Offset: 0x000BF17B
		public Dictionary<int, string> overrideNames { get; } = new Dictionary<int, string>();

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06006232 RID: 25138 RVA: 0x000C0F83 File Offset: 0x000BF183
		// (set) Token: 0x06006233 RID: 25139 RVA: 0x000C0F91 File Offset: 0x000BF191
		public int value
		{
			get
			{
				return (int)this.uiSlider.value;
			}
			set
			{
				this.uiSlider.value = (float)value;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06006234 RID: 25140 RVA: 0x000C0FA0 File Offset: 0x000BF1A0
		// (set) Token: 0x06006235 RID: 25141 RVA: 0x000C0FAE File Offset: 0x000BF1AE
		public int maxValue
		{
			get
			{
				return (int)this.uiSlider.maxValue;
			}
			set
			{
				this.uiSlider.maxValue = (float)value;
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06006236 RID: 25142 RVA: 0x000C0FBD File Offset: 0x000BF1BD
		// (set) Token: 0x06006237 RID: 25143 RVA: 0x000C0FCA File Offset: 0x000BF1CA
		public bool interactable
		{
			get
			{
				return this.uiSlider.interactable;
			}
			set
			{
				this.uiSlider.interactable = value;
			}
		}

		// Token: 0x06006238 RID: 25144 RVA: 0x000C0FD8 File Offset: 0x000BF1D8
		private void Awake()
		{
			this.OnValidate();
			this.points.Add(UIHelper.SafeFindComponent<TextMeshProUGUI>(base.transform, "Dim/Point"));
			this.bgHolder = UIHelper.SafeFindRectTransform(base.transform, "Background");
			this.handleHolder = UIHelper.SafeFindRectTransform(base.transform, "Handle Slide Area/Handle/Bg");
			this.bgHolder.offsetMin = new Vector2((float)(-(float)this.customLeafWidth) * 0.55f, 0f);
			this.bgHolder.offsetMax = new Vector2((float)this.customLeafWidth * 0.55f, 0f);
		}

		// Token: 0x06006239 RID: 25145 RVA: 0x000C1077 File Offset: 0x000BF277
		public void Reset()
		{
			this.lastMaxValue = -1f;
			this.lastValue = -1f;
		}

		// Token: 0x0600623A RID: 25146 RVA: 0x000C1090 File Offset: 0x000BF290
		private void Update()
		{
			if (this.points.Count > 0 && Math.Abs(this.lastMaxValue - this.uiSlider.maxValue) > 1E-45f)
			{
				this.ResizePoints();
			}
			if (Math.Abs(this.lastValue - this.uiSlider.value) > 1E-45f)
			{
				this.lastValue = this.uiSlider.value;
				int index = (int)this.lastValue;
				Vector2 sizeDelta = this.handleHolder.sizeDelta;
				sizeDelta.x = this.points[index].rectTransform.sizeDelta.x;
				this.handleHolder.sizeDelta = sizeDelta;
				this.handleHolder.position = this.points[index].rectTransform.position;
				for (int i = 0; i < this.points.Count; i++)
				{
					if (Math.Abs(this.lastValue - (float)i) < 1E-45f)
					{
						this.points[i].color = this.colorSelected;
					}
					else
					{
						this.points[i].color = this.colorNormal;
					}
				}
			}
		}

		// Token: 0x0600623B RID: 25147 RVA: 0x000C11BF File Offset: 0x000BF3BF
		private void OnValidate()
		{
			if (this.uiSlider == null)
			{
				this.uiSlider = base.gameObject.GetComponent<Slider>();
			}
		}

		// Token: 0x0600623C RID: 25148 RVA: 0x000C11E0 File Offset: 0x000BF3E0
		private void ResizePoints()
		{
			this.lastMaxValue = this.uiSlider.maxValue;
			UIHelper.ResizeListEntries<TextMeshProUGUI>(this.points, (int)this.uiSlider.maxValue + 1);
			if (this.uiSlider.maxValue == 0f)
			{
				return;
			}
			float num = 1f / this.uiSlider.maxValue;
			int num2 = 0;
			while ((float)num2 <= this.uiSlider.maxValue)
			{
				this.points[num2].rectTransform.anchorMin = new Vector2((float)num2 * num, 0.5f);
				this.points[num2].rectTransform.anchorMax = new Vector2((float)num2 * num, 0.5f);
				if (num2 == 0 || Math.Abs((float)num2 - this.uiSlider.maxValue) < 1E-45f)
				{
					this.points[num2].rectTransform.sizeDelta = new Vector2((float)this.customLeafWidth, this.points[num2].rectTransform.sizeDelta.y);
				}
				else
				{
					this.points[num2].rectTransform.sizeDelta = new Vector2((float)this.customMiddleWidth, this.points[num2].rectTransform.sizeDelta.y);
				}
				if (this.overrideNames.ContainsKey(num2))
				{
					this.points[num2].text = this.overrideNames[num2];
				}
				else
				{
					this.points[num2].text = num2.ToString();
				}
				num2++;
			}
		}

		// Token: 0x040022C0 RID: 8896
		[SerializeField]
		private Color colorNormal = Color.white;

		// Token: 0x040022C1 RID: 8897
		[SerializeField]
		private Color colorSelected = Color.white;

		// Token: 0x040022C2 RID: 8898
		[SerializeField]
		private int customLeafWidth = 100;

		// Token: 0x040022C3 RID: 8899
		[SerializeField]
		private int customMiddleWidth = 60;

		// Token: 0x040022C4 RID: 8900
		public Slider uiSlider;

		// Token: 0x040022C5 RID: 8901
		private readonly List<TextMeshProUGUI> points = new List<TextMeshProUGUI>();

		// Token: 0x040022C6 RID: 8902
		private RectTransform bgHolder;

		// Token: 0x040022C7 RID: 8903
		private RectTransform handleHolder;

		// Token: 0x040022C8 RID: 8904
		private float lastMaxValue = -1f;

		// Token: 0x040022C9 RID: 8905
		private float lastValue = -1f;
	}
}
