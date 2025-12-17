using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012CB RID: 4811
	public class ProductItem : MonoBehaviour
	{
		// Token: 0x06008CF7 RID: 36087 RVA: 0x0014D90C File Offset: 0x0014BB0C
		protected virtual void Awake()
		{
			Button component = base.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x06008CF8 RID: 36088 RVA: 0x0014D940 File Offset: 0x0014BB40
		protected virtual void Start()
		{
			this._expireTimer.ExpiredEvent.AddListener(delegate
			{
				this.ExpiredEvent.Invoke(this);
			});
		}

		// Token: 0x06008CF9 RID: 36089 RVA: 0x0014D95E File Offset: 0x0014BB5E
		private void OnEnable()
		{
			this.RebuildLayout_ForChildren(this._prices, null);
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06008CFA RID: 36090 RVA: 0x0014D96D File Offset: 0x0014BB6D
		public UnityEvent<ProductItem> ClickedEvent { get; } = new UnityEvent<ProductItem>();

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x06008CFB RID: 36091 RVA: 0x0014D975 File Offset: 0x0014BB75
		public UnityEvent<ProductItem> ExpiredEvent { get; } = new UnityEvent<ProductItem>();

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x06008CFC RID: 36092 RVA: 0x0014D97D File Offset: 0x0014BB7D
		public Product Product
		{
			get
			{
				return this._product;
			}
		}

		// Token: 0x06008CFD RID: 36093 RVA: 0x0014D985 File Offset: 0x0014BB85
		public void SetProduct(Product product)
		{
			this._product = product;
			this.OnSetProduct();
			this.RefreshUI();
		}

		// Token: 0x06008CFE RID: 36094 RVA: 0x0014D99C File Offset: 0x0014BB9C
		public virtual void RefreshUI()
		{
			int remaining = this._product.remaining;
			string buyLimitType = this._product.buyLimitType;
			int buyLimit = this._product.buyLimit;
			DateTime resetTime = this._product.resetTime;
			DateTime endTime = this._product.endTime;
			List<string> tags = this._product.tags;
			bool flag = this._product.IsLimited();
			bool flag2 = this._product.IsRemaining();
			if (this._product.IsFree())
			{
				this._priceItem.SafeActive(true);
				string textOnly = I2L.SafeGet("free", "free", null);
				this._priceItem.SetTextOnly(textOnly);
				this._priceItemViews.ForEach(delegate(PriceItemView e)
				{
					e.SafeActive(false);
				});
			}
			else
			{
				this._priceItem.SafeActive(false);
				Utils.ShowCachedViews<UserItem, PriceItemView>(this._priceItem, this._product.prices, this._priceItemViews, delegate(PriceItemView view, UserItem item)
				{
					view.SetUserItem(item.itemID, item.quantity, false);
				});
			}
			this.RebuildLayout_ForChildren(this._prices, null);
			if (tags.Count > 0)
			{
				ProductItem.Tags tags2 = this._tags.Find((ProductItem.Tags x) => x.tag == tags[0]);
				if (tags2 != null)
				{
					this._imgTag.SafeActive(true);
					this._hasTag = true;
					TMP_Text componentInChildren = this._imgTag.GetComponentInChildren<TextMeshProUGUI>();
					this._imgTag.sprite = tags2.sprite;
					componentInChildren.text = I2L.SafeGet(tags2.text, tags2.text, null);
				}
				else
				{
					this._hasTag = false;
				}
			}
			this._shouldShowExpireTime = (this._product.endTime.Year > 2020 && !this._product.IsNeverExpired());
			this._shouldShowResetTime = (this._product.resetTime.Year > 2020);
			this._shouldShowLimited = (buyLimitType == Product.LIMIT_TYPE__ACCOUNT);
			this._expireTimer.SafeActive(!this._tabShowExpireTime && this._shouldShowExpireTime);
			this._resetTimer.SafeActive(!this._tabShowResetTime && this._shouldShowResetTime);
			this._expireTimer.DateTime = endTime;
			this._resetTimer.DateTime = resetTime;
			this._limited.SafeActive(!this._tabShowLimited && this._shouldShowLimited);
			this._txtBuyLimit.text = remaining.Format() + "/" + buyLimit.Format();
			bool limitReached = flag && !flag2;
			bool active = ShopUtility.HasNotification(this._product);
			this._imgTag.SafeActive(!limitReached && this._hasTag);
			this._prices.SafeActive(!limitReached);
			this._limitReached.SafeActive(limitReached);
			this._imgNotification.SafeActive(active);
			this._hideWhenSoldOutGOs.ForEach(delegate(GameObject go)
			{
				go.SafeActive(!limitReached);
			});
			this._buyLimit.SafeActive(buyLimit > 0);
			if (this._grayscale != null)
			{
				this._grayscale.SetGrayscaleForce((float)(limitReached ? 1 : 0));
			}
		}

		// Token: 0x06008CFF RID: 36095 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void OnSetProduct()
		{
		}

		// Token: 0x06008D00 RID: 36096 RVA: 0x0014DCF1 File Offset: 0x0014BEF1
		public void SetTabShowExpireTime(bool isShow)
		{
			this._tabShowExpireTime = isShow;
			this._expireTimer.SafeActive(!this._tabShowExpireTime && this._shouldShowExpireTime);
		}

		// Token: 0x06008D01 RID: 36097 RVA: 0x0014DD16 File Offset: 0x0014BF16
		public void SetTabShowResetTime(bool isShow)
		{
			this._tabShowResetTime = isShow;
			this._resetTimer.SafeActive(!this._tabShowResetTime && this._shouldShowResetTime);
		}

		// Token: 0x06008D02 RID: 36098 RVA: 0x0014DD3B File Offset: 0x0014BF3B
		public void SetTabShowLimted(bool isShow)
		{
			this._tabShowLimited = isShow;
			this._limited.SafeActive(!this._tabShowLimited && this._shouldShowLimited);
		}

		// Token: 0x06008D03 RID: 36099 RVA: 0x0014DD60 File Offset: 0x0014BF60
		private void OnClick()
		{
			this.ClickedEvent.Invoke(this);
		}

		// Token: 0x0400435A RID: 17242
		[SerializeField]
		private RectTransform _prices;

		// Token: 0x0400435B RID: 17243
		[SerializeField]
		private RectTransform _limitReached;

		// Token: 0x0400435C RID: 17244
		[SerializeField]
		private TextMeshProUGUI _txtBuyLimit;

		// Token: 0x0400435D RID: 17245
		[SerializeField]
		private Transform _buyLimit;

		// Token: 0x0400435E RID: 17246
		[SerializeField]
		protected CountdownTimer_Text _expireTimer;

		// Token: 0x0400435F RID: 17247
		[SerializeField]
		protected CountdownTimer_Text _resetTimer;

		// Token: 0x04004360 RID: 17248
		[SerializeField]
		protected Transform _limited;

		// Token: 0x04004361 RID: 17249
		[SerializeField]
		private Image _imgTag;

		// Token: 0x04004362 RID: 17250
		[SerializeField]
		private UIGrayScale _grayscale;

		// Token: 0x04004363 RID: 17251
		[SerializeField]
		private TextMeshProUGUI _txtLimitReached;

		// Token: 0x04004364 RID: 17252
		[SerializeField]
		private Image _imgNotification;

		// Token: 0x04004365 RID: 17253
		[SerializeField]
		private PriceItemView _priceItem;

		// Token: 0x04004366 RID: 17254
		[SerializeField]
		private List<ProductItem.Tags> _tags = new List<ProductItem.Tags>();

		// Token: 0x04004367 RID: 17255
		[SerializeField]
		private List<GameObject> _hideWhenSoldOutGOs;

		// Token: 0x04004368 RID: 17256
		protected Product _product;

		// Token: 0x04004369 RID: 17257
		protected bool _shouldShowExpireTime = true;

		// Token: 0x0400436A RID: 17258
		protected bool _shouldShowResetTime = true;

		// Token: 0x0400436B RID: 17259
		protected bool _shouldShowLimited = true;

		// Token: 0x0400436C RID: 17260
		protected bool _tabShowExpireTime;

		// Token: 0x0400436D RID: 17261
		protected bool _tabShowResetTime;

		// Token: 0x0400436E RID: 17262
		protected bool _tabShowLimited;

		// Token: 0x0400436F RID: 17263
		protected bool _hasTag;

		// Token: 0x04004370 RID: 17264
		private List<PriceItemView> _priceItemViews = new List<PriceItemView>();

		// Token: 0x020012CC RID: 4812
		[Serializable]
		public class Tags
		{
			// Token: 0x04004373 RID: 17267
			public string tag;

			// Token: 0x04004374 RID: 17268
			public Sprite sprite;

			// Token: 0x04004375 RID: 17269
			public string text;
		}
	}
}
