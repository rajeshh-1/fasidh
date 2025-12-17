using System;
using System.Collections;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012EC RID: 4844
	public class TabTitleView : MonoBehaviour
	{
		// Token: 0x06008DB1 RID: 36273 RVA: 0x00150C44 File Offset: 0x0014EE44
		private void OnEnable()
		{
			base.StopCoroutine(this.Update5());
			base.StartCoroutine(this.Update5());
		}

		// Token: 0x06008DB2 RID: 36274 RVA: 0x00150C5F File Offset: 0x0014EE5F
		private void OnDisable()
		{
			base.StopCoroutine(this.Update5());
		}

		// Token: 0x17001837 RID: 6199
		// (get) Token: 0x06008DB3 RID: 36275 RVA: 0x00150C6D File Offset: 0x0014EE6D
		// (set) Token: 0x06008DB4 RID: 36276 RVA: 0x00150C75 File Offset: 0x0014EE75
		public UnityEvent<TabTitleView> ClickedEvent { get; private set; } = new UnityEvent<TabTitleView>();

		// Token: 0x17001838 RID: 6200
		// (get) Token: 0x06008DB5 RID: 36277 RVA: 0x00150C7E File Offset: 0x0014EE7E
		// (set) Token: 0x06008DB6 RID: 36278 RVA: 0x00150C86 File Offset: 0x0014EE86
		public string ShopId { get; set; }

		// Token: 0x17001839 RID: 6201
		// (get) Token: 0x06008DB7 RID: 36279 RVA: 0x00150C8F File Offset: 0x0014EE8F
		// (set) Token: 0x06008DB8 RID: 36280 RVA: 0x00150C97 File Offset: 0x0014EE97
		public string Id { get; set; }

		// Token: 0x1700183A RID: 6202
		// (set) Token: 0x06008DB9 RID: 36281 RVA: 0x00150CA0 File Offset: 0x0014EEA0
		public string Text
		{
			set
			{
				this._txtText.text = value;
			}
		}

		// Token: 0x06008DBA RID: 36282 RVA: 0x00150CAE File Offset: 0x0014EEAE
		public void SetSelected(bool isOn)
		{
			this._highlight.color = (isOn ? this.colorOn : this.colorOff);
			this._pattern.SafeAlpha(isOn ? 0.9f : 0.6f);
		}

		// Token: 0x06008DBB RID: 36283 RVA: 0x00150CE6 File Offset: 0x0014EEE6
		public void OnClick()
		{
			this.ClickedEvent.Invoke(this);
		}

		// Token: 0x06008DBC RID: 36284 RVA: 0x00150CF4 File Offset: 0x0014EEF4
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

		// Token: 0x06008DBD RID: 36285 RVA: 0x00150D04 File Offset: 0x0014EF04
		private void CheckNotification()
		{
			bool flag = false;
			ShopsData shopsData = UnitySingleton<ShopService>.instance.shopsData;
			if (shopsData != null)
			{
				Shop shop = shopsData.Find(this.ShopId);
				if (shop != null)
				{
					ShopTab shopTab = shop.tabs.Find((ShopTab e) => e.id == this.Id);
					flag |= ShopUtility.HasNotification(shopTab);
				}
			}
			this._imgNotification.SafeActive(flag);
		}

		// Token: 0x040043F3 RID: 17395
		[SerializeField]
		private TextMeshProUGUI _txtText;

		// Token: 0x040043F4 RID: 17396
		[SerializeField]
		private Image _imgNotification;

		// Token: 0x040043F5 RID: 17397
		[SerializeField]
		private Image _highlight;

		// Token: 0x040043F6 RID: 17398
		[SerializeField]
		private Image _pattern;

		// Token: 0x040043F7 RID: 17399
		private Color colorOn = new Color(1f, 1f, 1f, 1f);

		// Token: 0x040043F8 RID: 17400
		private Color colorOff = new Color(0.5f, 0.5f, 0.5f, 1f);
	}
}
