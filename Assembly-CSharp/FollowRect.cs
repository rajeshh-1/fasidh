using System;
using System.Collections.Generic;
using EasyButtons;
using UnityEngine;

// Token: 0x0200009F RID: 159
public class FollowRect : MonoBehaviour
{
	// Token: 0x06000305 RID: 773 RVA: 0x0000BF3C File Offset: 0x0000A13C
	[Button]
	private void OnValidate()
	{
		if (this.source == null)
		{
			return;
		}
		this.targets.ForEach(delegate(RectTransform x)
		{
			FollowRect.Copy(this.source, x);
		});
	}

	// Token: 0x06000306 RID: 774 RVA: 0x0000BF64 File Offset: 0x0000A164
	private static void Copy(RectTransform from, RectTransform to)
	{
		if (!to)
		{
			return;
		}
		to.pivot = from.pivot;
		to.anchorMin = from.anchorMin;
		to.anchorMax = from.anchorMax;
		to.sizeDelta = from.sizeDelta;
		to.anchoredPosition = from.anchoredPosition;
	}

	// Token: 0x06000307 RID: 775 RVA: 0x0000BFB6 File Offset: 0x0000A1B6
	private void Start()
	{
		this.OnValidate();
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0000BFB6 File Offset: 0x0000A1B6
	private void LateUpdate()
	{
		this.OnValidate();
	}

	// Token: 0x040001A6 RID: 422
	public RectTransform source;

	// Token: 0x040001A7 RID: 423
	public List<RectTransform> targets = new List<RectTransform>();
}
