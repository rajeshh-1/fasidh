using System;
using System.Collections;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AB6 RID: 2742
	public sealed class MaterialView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x06006795 RID: 26517 RVA: 0x000D4F2F File Offset: 0x000D312F
		public void OnPointerClick(PointerEventData eventData)
		{
			UnityEvent<MaterialView> onClicked = this.OnClicked;
			if (onClicked == null)
			{
				return;
			}
			onClicked.Invoke(this);
		}

		// Token: 0x06006796 RID: 26518 RVA: 0x000D4F44 File Offset: 0x000D3144
		public void Setup(MaterialView.MaterialItem mItem)
		{
			this.material = mItem;
			this.item = Locator<DataSystem>.Instance.Get<ItemInfos>(null).Get(this.material.itemID);
			this.itemBG.SafeActive(true);
			this.SetEmpty(this.item == null && !this.material.levelLocked);
			MasterAssetDB instance = UnitySingleton<MasterAssetDB>.instance;
			ItemInfo itemInfo = this.item;
			instance.LoadSpriteAsync((itemInfo != null) ? itemInfo.image : null, delegate(string s, Sprite sprite)
			{
				this.rawImage.SafeSprite(sprite);
			}, null);
			this.rawImage.SafeActive(this.rawImage.sprite != null);
			this.tmpUnlock.SafeText(this.material.unlock);
			this.SetQuantity(this.material.quantity);
			this.levelLocker.SafeActive(this.material.levelLocked);
			this.timeLocked = (DateTime.Compare(this.material.unlockTime, DateTime.UtcNow) > 0);
			this.timeLocker.SafeActive(this.timeLocked);
			this.StopCoroutine();
			if (this.timeLocked && base.gameObject.activeInHierarchy)
			{
				this.coroutineCountDown = base.StartCoroutine(this.StartCountdown());
			}
		}

		// Token: 0x06006797 RID: 26519 RVA: 0x000D5082 File Offset: 0x000D3282
		private void OnDestroy()
		{
			this.StopCoroutine();
		}

		// Token: 0x06006798 RID: 26520 RVA: 0x000D508A File Offset: 0x000D328A
		private void StopCoroutine()
		{
			if (this.coroutineCountDown != null)
			{
				base.StopCoroutine(this.coroutineCountDown);
			}
		}

		// Token: 0x06006799 RID: 26521 RVA: 0x000D50A0 File Offset: 0x000D32A0
		private void SetQuantity(int quantity)
		{
			this.tmpQuantity.SafeText(quantity);
			this.tmpQuantity.SafeActive(quantity >= 0);
		}

		// Token: 0x0600679A RID: 26522 RVA: 0x000D50C5 File Offset: 0x000D32C5
		public void SetQuantityColor(Color color)
		{
			this.tmpQuantity.SafeColor(color);
		}

		// Token: 0x0600679B RID: 26523 RVA: 0x000D50D3 File Offset: 0x000D32D3
		private void SetEmpty(bool isEmpty)
		{
			this.empty.SafeActive(isEmpty);
			if (isEmpty)
			{
				this.itemBG.SafeActive(false);
			}
		}

		// Token: 0x0600679C RID: 26524 RVA: 0x000D50F0 File Offset: 0x000D32F0
		private IEnumerator StartCountdown()
		{
			while (this.timeLocked)
			{
				long remainUnlockTime = (long)(this.material.unlockTime - DateTime.UtcNow).TotalSeconds;
				if (remainUnlockTime <= 0L)
				{
					this.material.levelLocked = false;
					this.Setup(this.material);
					yield return null;
				}
				this.tmpUnlockByTime.SafeText(I2L.utility_slot_unlocks_in.Replace("{span}", remainUnlockTime.GetDayHourFormat(false)));
				yield return new WaitForSecondsRealtime(1f);
			}
			yield break;
		}

		// Token: 0x040028B7 RID: 10423
		public GameObject timeLocker;

		// Token: 0x040028B8 RID: 10424
		public GameObject levelLocker;

		// Token: 0x040028B9 RID: 10425
		public GameObject empty;

		// Token: 0x040028BA RID: 10426
		public Image rawImage;

		// Token: 0x040028BB RID: 10427
		public GameObject itemBG;

		// Token: 0x040028BC RID: 10428
		public TextMeshProUGUI tmpQuantity;

		// Token: 0x040028BD RID: 10429
		public TextMeshProUGUI tmpUnlock;

		// Token: 0x040028BE RID: 10430
		public TextMeshProUGUI tmpUnlockByTime;

		// Token: 0x040028BF RID: 10431
		public UnityEvent<MaterialView> OnClicked;

		// Token: 0x040028C0 RID: 10432
		public ItemInfo item;

		// Token: 0x040028C1 RID: 10433
		public MaterialView.MaterialItem material;

		// Token: 0x040028C2 RID: 10434
		private bool timeLocked;

		// Token: 0x040028C3 RID: 10435
		private Coroutine coroutineCountDown;

		// Token: 0x02000AB7 RID: 2743
		public class MaterialItem
		{
			// Token: 0x040028C4 RID: 10436
			public string itemID;

			// Token: 0x040028C5 RID: 10437
			public int quantity;

			// Token: 0x040028C6 RID: 10438
			public bool levelLocked;

			// Token: 0x040028C7 RID: 10439
			public string unlock;

			// Token: 0x040028C8 RID: 10440
			public DateTime unlockTime;
		}
	}
}
