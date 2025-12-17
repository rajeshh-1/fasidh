using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Axie.Shopping
{
	// Token: 0x020012DA RID: 4826
	public class ShopDetail_ContentComplex : ShopDetail_Content
	{
		// Token: 0x06008D3C RID: 36156 RVA: 0x0014EADB File Offset: 0x0014CCDB
		protected override void Awake()
		{
			base.Awake();
			this._refItemView.SafeActive(false);
			this._refAxieViewComplex.SafeActive(false);
			this._refAxieViewOnly.SafeActive(false);
			this._refPotentialPoint.SafeActive(false);
		}

		// Token: 0x06008D3D RID: 36157 RVA: 0x0014EB13 File Offset: 0x0014CD13
		protected override void Start()
		{
			base.Start();
		}

		// Token: 0x06008D3E RID: 36158 RVA: 0x0014EB1C File Offset: 0x0014CD1C
		public override void SetItems(List<Tuple<UserItem, ItemInfo>> listItems, List<Tuple<UserItem, ItemInfo>> listAxies)
		{
			if (listItems.HasAnyElement<Tuple<UserItem, ItemInfo>>() && listAxies.HasAnyElement<Tuple<UserItem, ItemInfo>>())
			{
				this._complexContent.SafeActive(true);
				this._onlyAxieContent.SafeActive(false);
				this.SetItems(listItems);
				this.SetAxies(listAxies, this._refAxieViewComplex);
				return;
			}
			if (listAxies.Count > 0)
			{
				this._complexContent.SafeActive(false);
				this._onlyAxieContent.SafeActive(true);
				this.SetAxies(listAxies, this._refAxieViewOnly);
			}
		}

		// Token: 0x06008D3F RID: 36159 RVA: 0x0014EB94 File Offset: 0x0014CD94
		private void SetItems(List<Tuple<UserItem, ItemInfo>> listItems)
		{
			this._itemViews.DestroyChildren<MonoBehaviour>();
			foreach (Tuple<UserItem, ItemInfo> tuple in listItems)
			{
				ItemView itemView = this._refItemView.CreateInstance(this._refItemView.transform.parent, false, true);
				itemView.name = this._refItemView.name + "-" + tuple.Item1.itemID;
				itemView.SafeActive(true);
				this._itemViews.Add(itemView);
				itemView.Setup(tuple.Item2, tuple.Item1);
			}
		}

		// Token: 0x06008D40 RID: 36160 RVA: 0x0014EC50 File Offset: 0x0014CE50
		private void SetAxies(List<Tuple<UserItem, ItemInfo>> listAxies, GameObject refAxieView)
		{
			this._axieViews.DestroyChildren<AxieItemView>();
			foreach (Tuple<UserItem, ItemInfo> tuple in listAxies)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(refAxieView, refAxieView.transform.parent, false);
				AxieItemView component = gameObject.GetComponent<AxieItemView>();
				gameObject.SetActive(true);
				this._axieViews.Add(component);
				component.Setup(tuple.Item2);
				component.OnSelected.AddListener(new UnityAction<AxieItemView>(this.OnAxie_Selected));
			}
			this.OnAxie_Selected(this._axieViews[0]);
		}

		// Token: 0x06008D41 RID: 36161 RVA: 0x0014ED04 File Offset: 0x0014CF04
		private void OnAxie_Selected(AxieItemView axieView)
		{
			if (this._selectedAxie != axieView)
			{
				this._selectedAxie = axieView;
				foreach (AxieItemView axieItemView in this._axieViews)
				{
					axieItemView.Selected = (axieItemView == this._selectedAxie);
				}
				StarterAxieInfo axieInfo = this._selectedAxie.AxieInfo;
				if (axieInfo != null)
				{
					List<string> abilityIds = new List<string>
					{
						axieInfo.backId,
						axieInfo.earsId,
						axieInfo.eyesId,
						axieInfo.hornId,
						axieInfo.mouthId,
						axieInfo.tailId
					};
					List<AxieClass> partClasses = new List<AxieClass>();
					this.SetCards(abilityIds, ref partClasses);
					Dictionary<AxieClass, int> potentialPoint = Utils.GetPotentialPoint(axieInfo.@class, partClasses);
					this.SetPotentialPoint(potentialPoint);
				}
			}
		}

		// Token: 0x06008D42 RID: 36162 RVA: 0x0014EDFC File Offset: 0x0014CFFC
		private void SetCards(List<string> abilityIds, ref List<AxieClass> axieClasses)
		{
			string @string = AxieTypeUtils.GetString(0);
			for (int i = 0; i < this._cards.Count; i++)
			{
				CommonCard commonCard = this._cards[i];
				CardInfo cardInfo = CardInfoDictionary.Find(abilityIds[i], 1);
				commonCard.ShowAvatar(false).ShowPart(true);
				commonCard.SetCardInfo(cardInfo, @string, 0);
				commonCard.ShowCharmInfo(false);
				axieClasses.Add(cardInfo.partClass);
			}
		}

		// Token: 0x06008D43 RID: 36163 RVA: 0x0014EE70 File Offset: 0x0014D070
		private void SetPotentialPoint(Dictionary<AxieClass, int> pointByClass)
		{
			this._potentialPoints.DestroyChildren<ClassPotentialPoint>();
			Transform parent = this._refPotentialPoint.transform.parent;
			foreach (KeyValuePair<AxieClass, int> keyValuePair in pointByClass)
			{
				ClassPotentialPoint classPotentialPoint = this._refPotentialPoint.CreateInstance(parent, false, true);
				classPotentialPoint.SafeActive(true);
				classPotentialPoint.Setup(keyValuePair.Key, keyValuePair.Value);
				this._potentialPoints.Add(classPotentialPoint);
			}
		}

		// Token: 0x0400439C RID: 17308
		[SerializeField]
		private ItemView _refItemView;

		// Token: 0x0400439D RID: 17309
		[SerializeField]
		private GameObject _refAxieViewComplex;

		// Token: 0x0400439E RID: 17310
		[SerializeField]
		private GameObject _refAxieViewOnly;

		// Token: 0x0400439F RID: 17311
		[SerializeField]
		private GameObject _refPotentialPoint;

		// Token: 0x040043A0 RID: 17312
		[SerializeField]
		private Transform _complexContent;

		// Token: 0x040043A1 RID: 17313
		[SerializeField]
		private Transform _onlyAxieContent;

		// Token: 0x040043A2 RID: 17314
		[SerializeField]
		private List<CommonCard> _cards = new List<CommonCard>();

		// Token: 0x040043A3 RID: 17315
		private List<MonoBehaviour> _itemViews = new List<MonoBehaviour>();

		// Token: 0x040043A4 RID: 17316
		private List<AxieItemView> _axieViews = new List<AxieItemView>();

		// Token: 0x040043A5 RID: 17317
		private List<ClassPotentialPoint> _potentialPoints = new List<ClassPotentialPoint>();

		// Token: 0x040043A6 RID: 17318
		private AxieItemView _selectedAxie;
	}
}
