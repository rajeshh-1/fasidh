using System;
using System.Collections.Generic;
using System.Linq;
using AxieCore.Singleton;
using Home.HomePvE;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000AE5 RID: 2789
	public class CharmSlot : MonoBehaviour
	{
		// Token: 0x06006861 RID: 26721 RVA: 0x000D79EC File Offset: 0x000D5BEC
		public void Setup(CardInfo card, string axieType, CharmInfo charm, CharmPoint theCharmPointData, Part part)
		{
			IEnumerable<KeyValuePair<AxieClass, int>> source = (theCharmPointData != null) ? theCharmPointData.points : new Dictionary<AxieClass, int>();
			this.cardInfo = card;
			this.axieType = axieType;
			this.charmInfo = charm;
			this.partInfo = part;
			this.partType = this.partInfo.type;
			this.partIcon.SafeSprite(UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", this.cardInfo.partClass)));
			this.charmPointData = theCharmPointData;
			this.SetupItem(charm, theCharmPointData);
			List<KeyValuePair<AxieClass, int>> datas = (from p in source
			orderby Array.IndexOf<AxieClass>(HttpConstants.Current.home.classesByOrder, p.Key)
			select p).ToList<KeyValuePair<AxieClass, int>>();
			Utils.ShowCachedViews<KeyValuePair<AxieClass, int>, ClassPotentialPoint>(this.potentialPointPrefab, datas, this.potentialPoints, delegate(ClassPotentialPoint view, KeyValuePair<AxieClass, int> kvp)
			{
				view.Setup(kvp.Key, kvp.Value);
			});
		}

		// Token: 0x06006862 RID: 26722 RVA: 0x000D7AD4 File Offset: 0x000D5CD4
		public void SetupItem(CharmInfo charm, CharmPoint theCharmPointData)
		{
			IEnumerable<KeyValuePair<AxieClass, int>> source = (theCharmPointData != null) ? theCharmPointData.points : new Dictionary<AxieClass, int>();
			this.charmInfo = charm;
			this.charmPointData = theCharmPointData;
			ItemInfo itemInfo = (charm != null) ? charm.Item() : null;
			this.charmView.Setup(itemInfo);
			this.charmView.SafeActive(itemInfo != null);
			this.buttonAdd.SafeActive(itemInfo == null);
			this.buttonRemove.SafeActive(itemInfo != null);
			bool active = charm != null && UnitySingleton<UserItemService>.instance.IsItemExpired((itemInfo != null) ? itemInfo.id : null);
			this.expiredCharmBanner.SafeActive(active);
			this.FillCard();
			List<KeyValuePair<AxieClass, int>> datas = (from p in source
			orderby Array.IndexOf<AxieClass>(HttpConstants.Current.home.classesByOrder, p.Key)
			select p).ToList<KeyValuePair<AxieClass, int>>();
			Utils.ShowCachedViews<KeyValuePair<AxieClass, int>, ClassPotentialPoint>(this.potentialPointPrefab, datas, this.potentialPoints, delegate(ClassPotentialPoint view, KeyValuePair<AxieClass, int> kvp)
			{
				view.Setup(kvp.Key, kvp.Value);
			});
		}

		// Token: 0x06006863 RID: 26723 RVA: 0x000D7BCF File Offset: 0x000D5DCF
		private void Awake()
		{
			this.charmView.OnClicked.RemoveListener(new UnityAction<ItemView>(this.CallClickRemove));
			this.charmView.OnClicked.AddListener(new UnityAction<ItemView>(this.CallClickRemove));
		}

		// Token: 0x06006864 RID: 26724 RVA: 0x000D7C0C File Offset: 0x000D5E0C
		private void FillCard()
		{
			this.cardView.SetCardInfo(this.cardInfo, new CardViewOptions
			{
				charmInfo = this.charmInfo,
				axieType = this.axieType,
				skin = this.partInfo.skin,
				isMorphed = this.partInfo.isMorphed
			});
		}

		// Token: 0x06006865 RID: 26725 RVA: 0x000D7C69 File Offset: 0x000D5E69
		public void OnClickAdd()
		{
			Action<CharmSlot> onSelectCharm = this.OnSelectCharm;
			if (onSelectCharm == null)
			{
				return;
			}
			onSelectCharm(this);
		}

		// Token: 0x06006866 RID: 26726 RVA: 0x000D7C7C File Offset: 0x000D5E7C
		private void CallClickRemove(ItemView i)
		{
			Action<CharmSlot> onRemoved = this.OnRemoved;
			if (onRemoved == null)
			{
				return;
			}
			onRemoved(this);
		}

		// Token: 0x06006867 RID: 26727 RVA: 0x000D7C7C File Offset: 0x000D5E7C
		public void OnClickRemove()
		{
			Action<CharmSlot> onRemoved = this.OnRemoved;
			if (onRemoved == null)
			{
				return;
			}
			onRemoved(this);
		}

		// Token: 0x04002970 RID: 10608
		[SerializeField]
		private ClassPotentialPoint potentialPointPrefab;

		// Token: 0x04002971 RID: 10609
		private List<ClassPotentialPoint> potentialPoints = new List<ClassPotentialPoint>();

		// Token: 0x04002972 RID: 10610
		public CharmPoint charmPointData = new CharmPoint();

		// Token: 0x04002973 RID: 10611
		public Image partIcon;

		// Token: 0x04002974 RID: 10612
		public CardView cardView;

		// Token: 0x04002975 RID: 10613
		public CharmView charmView;

		// Token: 0x04002976 RID: 10614
		public Button buttonAdd;

		// Token: 0x04002977 RID: 10615
		public Button buttonRemove;

		// Token: 0x04002978 RID: 10616
		public CardInfo cardInfo;

		// Token: 0x04002979 RID: 10617
		public CharmInfo charmInfo;

		// Token: 0x0400297A RID: 10618
		public Part partInfo;

		// Token: 0x0400297B RID: 10619
		public Action<CharmSlot> OnRemoved;

		// Token: 0x0400297C RID: 10620
		public Action<CharmSlot> OnSelectCharm;

		// Token: 0x0400297D RID: 10621
		public CanvasGroup slotCanvasGroup;

		// Token: 0x0400297E RID: 10622
		[NonSerialized]
		public string axieType;

		// Token: 0x0400297F RID: 10623
		[NonSerialized]
		public PartType partType;

		// Token: 0x04002980 RID: 10624
		[SerializeField]
		private GameObject expiredCharmBanner;
	}
}
