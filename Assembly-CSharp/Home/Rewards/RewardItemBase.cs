using System;
using System.Collections.Generic;
using Axie;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Home.Rewards
{
	// Token: 0x02000176 RID: 374
	public class RewardItemBase : MonoBehaviour
	{
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0001B9EF File Offset: 0x00019BEF
		public UnityEvent ClaimRewardEvent { get; } = new UnityEvent();

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x0001B9F7 File Offset: 0x00019BF7
		public UnityEvent ReclaimRewardEvent { get; } = new UnityEvent();

		// Token: 0x060009AA RID: 2474 RVA: 0x000072EE File Offset: 0x000054EE
		private void Awake()
		{
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0001B9FF File Offset: 0x00019BFF
		public Image BackgroundItem
		{
			get
			{
				return this._defaultBG;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x0001BA07 File Offset: 0x00019C07
		public Image BackgroundClaimableItem
		{
			get
			{
				return this._claimableBG;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0001BA0F File Offset: 0x00019C0F
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0001BA17 File Offset: 0x00019C17
		public DailyRewardState CurrentState { get; set; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0001BA20 File Offset: 0x00019C20
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0001BA28 File Offset: 0x00019C28
		public bool Reclaimable { get; set; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0001BA31 File Offset: 0x00019C31
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0001BA39 File Offset: 0x00019C39
		public virtual string Day { get; set; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0001BA42 File Offset: 0x00019C42
		public virtual List<UserItem> Items
		{
			get
			{
				if (!this.Reclaimable)
				{
					return this.ClaimItems;
				}
				return this.ReclaimItems;
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x0001BA59 File Offset: 0x00019C59
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x0001BA61 File Offset: 0x00019C61
		public List<UserItem> ClaimItems { get; protected set; } = new List<UserItem>();

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0001BA6A File Offset: 0x00019C6A
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x0001BA72 File Offset: 0x00019C72
		public List<UserItem> ReclaimItems { get; protected set; } = new List<UserItem>();

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0001BA7B File Offset: 0x00019C7B
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x0001BA83 File Offset: 0x00019C83
		public virtual UserItem RedemptionItem { get; set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0001BA8C File Offset: 0x00019C8C
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x0001BA94 File Offset: 0x00019C94
		public virtual bool IsEmpty { get; set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0001BA9D File Offset: 0x00019C9D
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x0001BAA5 File Offset: 0x00019CA5
		public bool HasBonus { get; set; }

		// Token: 0x060009BF RID: 2495 RVA: 0x0001BAAE File Offset: 0x00019CAE
		public virtual void Refresh()
		{
			this.Reset();
			if (this.IsEmpty)
			{
				this.ShowEmpty();
				return;
			}
			this.ShowItem();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0001BACC File Offset: 0x00019CCC
		protected virtual void Reset()
		{
			this._missedBG.SafeActive(false);
			this._claimedBG.SafeActive(false);
			this._claimableBG.SafeActive(false);
			this._unclaimableBG.SafeActive(false);
			this._claimed.SafeActive(false);
			this._tapToClaim.SafeActive(false);
			this._grayscale.SetGrayscaleForce(0f);
			this._itemView.OnClicked.RemoveAllListeners();
			if (this._itemViewMultiple != null)
			{
				this._itemViewMultiple.transform.parent.SafeActive(false);
			}
			if (this._txtBonus != null)
			{
				this._txtBonus.SafeActive(false);
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0001BB80 File Offset: 0x00019D80
		protected virtual void ShowItem()
		{
			this._grayscale.SetGrayscaleForce((float)((this.CurrentState == DailyRewardState.Claimed) ? 1 : 0));
			switch (this.CurrentState)
			{
			case DailyRewardState.Claimed:
				this._claimedBG.SafeActive(true);
				this._claimed.SafeActive(true);
				break;
			case DailyRewardState.Claimable:
				this._claimableBG.SafeActive(true);
				this._tapToClaim.SafeActive(true);
				break;
			case DailyRewardState.UnClaimable:
				this._unclaimableBG.SafeActive(true);
				break;
			case DailyRewardState.Missed:
				this._missedBG.SafeActive(true);
				break;
			}
			if (this.Items.Count == 1)
			{
				this._itemView.Setup(this.Items[0]);
				this._itemView.OnClicked.RemoveAllListeners();
				this._itemView.OnClicked.AddListener(delegate(ItemView r)
				{
					this.OnClickClaim();
				});
			}
			else if (this.Items.Count > 1)
			{
				Utils.ShowCachedViews<UserItem, ItemView>(this._itemViewMultiple, this.Items, this._itemViews, delegate(ItemView view, UserItem item)
				{
					view.Setup(item);
					view.OnClicked.RemoveAllListeners();
					view.OnClicked.AddListener(delegate(ItemView r)
					{
						this.OnClickClaim();
					});
				});
			}
			this._itemView.SafeActive(this.Items.Count == 1);
			if (this._itemViewMultiple != null)
			{
				this._itemViewMultiple.transform.parent.SafeActive(this.Items.Count > 1);
			}
			if (this._txtBonus != null)
			{
				this._txtBonus.SafeActive(this.HasBonus && this.CurrentState != DailyRewardState.Missed);
			}
			this._txtDay.SafeText(this.Day);
			this._redemtionItem.transform.parent.SafeActive(this.Reclaimable);
			this._redemtionItem.Setup(this.RedemptionItem);
			this._redAlert.SafeActive(this.CurrentState == DailyRewardState.Claimable);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000072EE File Offset: 0x000054EE
		protected virtual void ShowEmpty()
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0001BD61 File Offset: 0x00019F61
		public void OnClickReclaim()
		{
			if (this.CurrentState != DailyRewardState.Missed)
			{
				return;
			}
			this.ReclaimRewardEvent.Invoke();
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0001BD78 File Offset: 0x00019F78
		public void OnClickClaim()
		{
			if (this.Reclaimable)
			{
				if (this.CurrentState != DailyRewardState.Missed)
				{
					return;
				}
				this.ReclaimRewardEvent.Invoke();
				return;
			}
			else
			{
				if (this.CurrentState != DailyRewardState.Claimable)
				{
					return;
				}
				this.ClaimRewardEvent.Invoke();
				return;
			}
		}

		// Token: 0x040005B7 RID: 1463
		[SerializeField]
		protected UIGrayScale _grayscale;

		// Token: 0x040005B8 RID: 1464
		[SerializeField]
		protected TextMeshProUGUI _txtDay;

		// Token: 0x040005B9 RID: 1465
		[SerializeField]
		protected ItemView _itemView;

		// Token: 0x040005BA RID: 1466
		[SerializeField]
		protected ItemView _itemViewMultiple;

		// Token: 0x040005BB RID: 1467
		[SerializeField]
		protected GameObject _tapToClaim;

		// Token: 0x040005BC RID: 1468
		[SerializeField]
		protected ItemView _redemtionItem;

		// Token: 0x040005BD RID: 1469
		[SerializeField]
		protected GameObject _claimed;

		// Token: 0x040005BE RID: 1470
		[SerializeField]
		protected GameObject _redAlert;

		// Token: 0x040005BF RID: 1471
		[SerializeField]
		protected Image _claimedBG;

		// Token: 0x040005C0 RID: 1472
		[SerializeField]
		protected TMP_Text _txtBonus;

		// Token: 0x040005C1 RID: 1473
		[SerializeField]
		protected Image _defaultBG;

		// Token: 0x040005C2 RID: 1474
		[SerializeField]
		protected Image _missedBG;

		// Token: 0x040005C3 RID: 1475
		[SerializeField]
		protected Image _claimableBG;

		// Token: 0x040005C4 RID: 1476
		[SerializeField]
		protected Image _unclaimableBG;

		// Token: 0x040005C5 RID: 1477
		private List<ItemView> _itemViews = new List<ItemView>();
	}
}
