using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200081D RID: 2077
	public class HandCardGroup : MonoBehaviour
	{
		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06005C85 RID: 23685 RVA: 0x000ADFF2 File Offset: 0x000AC1F2
		public RectTransform rectTransform
		{
			get
			{
				return this._rectTransform;
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06005C86 RID: 23686 RVA: 0x000ADFFA File Offset: 0x000AC1FA
		public Transform itemHolder
		{
			get
			{
				return this._itemHolder;
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06005C87 RID: 23687 RVA: 0x000AE002 File Offset: 0x000AC202
		// (set) Token: 0x06005C88 RID: 23688 RVA: 0x000AE00A File Offset: 0x000AC20A
		public string groupId { get; private set; }

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06005C89 RID: 23689 RVA: 0x000AE013 File Offset: 0x000AC213
		public int CardCount
		{
			get
			{
				return this.itemHolder.childCount;
			}
		}

		// Token: 0x06005C8A RID: 23690 RVA: 0x000AE020 File Offset: 0x000AC220
		private void Update()
		{
			if (this.steerGroupTime <= 0f)
			{
				return;
			}
			this.steerGroupTime -= Time.deltaTime;
			float num = this.steerGroupTime;
			if (this.steerGroupTime <= 0f)
			{
				this.steerGroupTime = -1f;
				num = 0f;
			}
			this.currentAnchorX = this.targetAnchorX + num * (this.lastAnchorX - this.targetAnchorX);
			this.currentSizeX = this.targetSizeX + num * (this.lastSizeX - this.targetSizeX);
			this._rectTransform.anchorMin = new Vector2(this.currentAnchorX, 1f);
			this._rectTransform.anchorMax = new Vector2(this.currentAnchorX, 1f);
			this._rectTransform.offsetMin = Vector2.zero;
			this._rectTransform.offsetMax = Vector2.zero;
			this._rectTransform.sizeDelta = new Vector2(this.currentSizeX, 140f);
			float num2 = 0f;
			this.rectChildren.Clear();
			foreach (object obj in this.itemHolder)
			{
				Transform transform = (Transform)obj;
				this.rectChildren.Add(transform as RectTransform);
			}
			int count = this.rectChildren.Count;
			float num3;
			if (count != 0)
			{
				if (count != 1)
				{
					num3 = -(this.currentSizeX - 90f) / 2f;
					num2 = (this.currentSizeX - 90f) / (float)(this.rectChildren.Count - 1);
					if (num2 > 90f)
					{
						num2 = 90f;
						num3 = -(90f * (float)(this.rectChildren.Count - 1)) / 2f;
					}
				}
				else
				{
					num3 = 0f;
				}
			}
			else
			{
				num3 = 0f;
			}
			for (int i = 0; i < this.rectChildren.Count; i++)
			{
				RectTransform rectTransform = this.rectChildren[i];
				Vector2 b = new Vector2(num3 + (float)i * num2, 0f);
				rectTransform.anchoredPosition = Vector2.Lerp(rectTransform.anchoredPosition, b, 1f - num);
			}
		}

		// Token: 0x06005C8B RID: 23691 RVA: 0x000AE264 File Offset: 0x000AC464
		public void Setup(string groupId, int fighterPosition, bool isAlly)
		{
			this.groupId = groupId;
			this.fighterPosition = fighterPosition;
			base.name = "HandGroup " + groupId;
		}

		// Token: 0x06005C8C RID: 23692 RVA: 0x000AE285 File Offset: 0x000AC485
		public void AlignTo(float anchorX, float sizeX)
		{
			this.lastAnchorX = this.currentAnchorX;
			this.lastSizeX = this.currentSizeX;
			this.targetAnchorX = anchorX;
			this.targetSizeX = sizeX;
			this.steerGroupTime = 0.5f;
		}

		// Token: 0x06005C8D RID: 23693 RVA: 0x000072EE File Offset: 0x000054EE
		public void ShowHide(bool show, bool animation = true)
		{
		}

		// Token: 0x04001D84 RID: 7556
		private const float cardWidth = 90f;

		// Token: 0x04001D85 RID: 7557
		[SerializeField]
		private RectTransform _rectTransform;

		// Token: 0x04001D86 RID: 7558
		[SerializeField]
		private Transform _itemHolder;

		// Token: 0x04001D87 RID: 7559
		public int fighterPosition;

		// Token: 0x04001D88 RID: 7560
		private float currentAnchorX;

		// Token: 0x04001D89 RID: 7561
		private float currentSizeX;

		// Token: 0x04001D8A RID: 7562
		private float lastAnchorX;

		// Token: 0x04001D8B RID: 7563
		private float lastSizeX;

		// Token: 0x04001D8C RID: 7564
		private readonly List<RectTransform> rectChildren = new List<RectTransform>();

		// Token: 0x04001D8D RID: 7565
		private float steerGroupTime;

		// Token: 0x04001D8E RID: 7566
		private float targetAnchorX;

		// Token: 0x04001D8F RID: 7567
		private float targetSizeX;
	}
}
