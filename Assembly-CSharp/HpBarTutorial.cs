using System;
using System.Collections;
using Axie;
using Core;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class HpBarTutorial : MonoBehaviour
{
	// Token: 0x060001DB RID: 475 RVA: 0x00008028 File Offset: 0x00006228
	private IEnumerator Start()
	{
		FighterHpBar.onShowPercent += this.FighterHpBarOnShowPercent;
		CanvasGroup canvasGroup = this.GetOrAddComponent<CanvasGroup>();
		canvasGroup.alpha = 0f;
		if (!HpBarTutorial.hasShownTutorial)
		{
			base.gameObject.SetActive(false);
			yield break;
		}
		yield return new WaitForSeconds(2f);
		if (!base.isActiveAndEnabled)
		{
			yield break;
		}
		canvasGroup.alpha = 1f;
		HpBarTutorial.hasShownTutorial = true;
		base.StopCoroutine("WaitToHide");
		base.StartCoroutine("WaitToHide");
		yield break;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x00008037 File Offset: 0x00006237
	private void OnDestroy()
	{
		FighterHpBar.onShowPercent -= this.FighterHpBarOnShowPercent;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000804A File Offset: 0x0000624A
	private void FighterHpBarOnShowPercent(string _, bool __)
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00008058 File Offset: 0x00006258
	private IEnumerator WaitToHide()
	{
		yield return new WaitForSeconds(9f);
		base.gameObject.SetActive(false);
		yield break;
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x060001DF RID: 479 RVA: 0x00008067 File Offset: 0x00006267
	// (set) Token: 0x060001E0 RID: 480 RVA: 0x00008083 File Offset: 0x00006283
	private static bool hasShownTutorial
	{
		get
		{
			return Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null).viewedFeatureIds.Contains("hp_bar_tutorial");
		}
		set
		{
			UserFeatureMarkerData userFeatureMarkerData = Locator<DataSystem>.Instance.Get<UserFeatureMarkerData>(null);
			userFeatureMarkerData.viewedFeatureIds.Add("hp_bar_tutorial");
			userFeatureMarkerData.MarkDirty();
		}
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x000080A8 File Offset: 0x000062A8
	private void Update()
	{
		float num = Time.realtimeSinceStartup % this.interval;
		num /= this.interval;
		num = num * 2f * 3.1415927f;
		num = Mathf.Sin(num);
		num += 1f;
		this.pointer.localRotation = Quaternion.Euler(0f, 0f, this.minRotate + (this.maxRorate - this.minRotate) * num);
		int num2 = (int)(num * (float)(this.graphics.Length - 1));
		for (int i = 0; i < this.graphics.Length; i++)
		{
			this.graphics[i].SafeActive(i == num2);
		}
	}

	// Token: 0x040000D6 RID: 214
	private const string kFeatureId = "hp_bar_tutorial";

	// Token: 0x040000D7 RID: 215
	[Header("Pointer")]
	public Transform pointer;

	// Token: 0x040000D8 RID: 216
	public float minRotate;

	// Token: 0x040000D9 RID: 217
	public float maxRorate;

	// Token: 0x040000DA RID: 218
	public float interval = 1f;

	// Token: 0x040000DB RID: 219
	public RectTransform[] graphics;
}
