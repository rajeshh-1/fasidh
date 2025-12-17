using System;
using System.Collections;
using System.Collections.Generic;
using Axie.Shopping;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000DB2 RID: 3506
	public class ShopBannerCellView : HomeBannerCellView
	{
		// Token: 0x060077E9 RID: 30697 RVA: 0x0010BC80 File Offset: 0x00109E80
		private void OnEnable()
		{
			base.StopCoroutine(this.Update5());
			base.StartCoroutine(this.Update5());
		}

		// Token: 0x060077EA RID: 30698 RVA: 0x0010BC9B File Offset: 0x00109E9B
		private void OnDisable()
		{
			base.StopCoroutine(this.Update5());
		}

		// Token: 0x060077EB RID: 30699 RVA: 0x0010BCA9 File Offset: 0x00109EA9
		protected override void SetupMainTexts(LocalizationUpdateSignal _ = null)
		{
			base.SetupMainTexts(null);
			this.textEffects.ForEach(delegate(TMP_Text text)
			{
				text.text = this.textTitle1.text;
			});
		}

		// Token: 0x060077EC RID: 30700 RVA: 0x0010BCC9 File Offset: 0x00109EC9
		private IEnumerator Update5()
		{
			WaitForSeconds wait = new WaitForSeconds(0.2f);
			while (base.gameObject.activeInHierarchy)
			{
				this.CheckNotification();
				yield return wait;
			}
			yield break;
		}

		// Token: 0x060077ED RID: 30701 RVA: 0x0010BCD8 File Offset: 0x00109ED8
		private void CheckNotification()
		{
			bool flag = false;
			if (base.banner != null)
			{
				ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
				string id = base.banner.id;
				if (shopsData != null)
				{
					Shop shop = shopsData.Find(id);
					if (shop != null)
					{
						flag |= ShopUtility.HasNotification(shop);
					}
				}
			}
			this.imgNotification.SafeActive(flag);
		}

		// Token: 0x040032C0 RID: 12992
		[SerializeField]
		private Image imgNotification;

		// Token: 0x040032C1 RID: 12993
		[SerializeField]
		private List<TMP_Text> textEffects;
	}
}
