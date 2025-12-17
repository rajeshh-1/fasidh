using System;
using System.Collections;
using TMPro;
using UIManagement;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class WaitForReadyView : BaseUIView
{
	// Token: 0x060001B4 RID: 436 RVA: 0x0000725B File Offset: 0x0000545B
	protected override void OnBeforeShow(object initData)
	{
		this.viewData = (WaitForReadyView.ViewData)initData;
		this.tmpTitle.SafeText(I2L.wait_for_ready_title);
		this.tmpDescription.SafeText(I2L.wait_for_ready_message);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00007289 File Offset: 0x00005489
	protected override void OnShown()
	{
		base.StartCoroutine(this.AsyncCount());
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00007298 File Offset: 0x00005498
	private IEnumerator AsyncCount()
	{
		int remain = this.viewData.timeout;
		WaitForSecondsRealtime wait = new WaitForSecondsRealtime(1f);
		while (remain > 0)
		{
			this.tmpTimer.SafeText(WaitForReadyView.FormatTime(remain));
			yield return wait;
			int num = remain;
			remain = num - 1;
		}
		yield return wait;
		WaitForReadyView.ViewData viewData = this.viewData;
		if (viewData != null)
		{
			Action onTimeout = viewData.onTimeout;
			if (onTimeout != null)
			{
				onTimeout();
			}
		}
		yield break;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x000072A8 File Offset: 0x000054A8
	private static string FormatTime(int seconds)
	{
		int num = seconds / 60;
		int num2 = seconds - num * 60;
		return string.Format("{0:D2}:{1:D2}", num, num2);
	}

	// Token: 0x0400009A RID: 154
	public TextMeshProUGUI tmpTitle;

	// Token: 0x0400009B RID: 155
	public TextMeshProUGUI tmpDescription;

	// Token: 0x0400009C RID: 156
	public TextMeshProUGUI tmpTimer;

	// Token: 0x0400009D RID: 157
	private WaitForReadyView.ViewData viewData;

	// Token: 0x0200004D RID: 77
	public class ViewData
	{
		// Token: 0x0400009E RID: 158
		public int timeout;

		// Token: 0x0400009F RID: 159
		public Action onTimeout;
	}
}
