using System;
using AxieCore.Singleton;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie.Shopping
{
	// Token: 0x020012BF RID: 4799
	public class AxieItemView : MonoBehaviour, IItemView
	{
		// Token: 0x06008CB2 RID: 36018 RVA: 0x0014CDA4 File Offset: 0x0014AFA4
		private void Awake()
		{
			Button component = base.GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(new UnityAction(this.OnClick));
			}
		}

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06008CB3 RID: 36019 RVA: 0x0014CDD8 File Offset: 0x0014AFD8
		// (set) Token: 0x06008CB4 RID: 36020 RVA: 0x0014CDE0 File Offset: 0x0014AFE0
		public ItemInfo Item { get; private set; }

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06008CB5 RID: 36021 RVA: 0x0014CDE9 File Offset: 0x0014AFE9
		// (set) Token: 0x06008CB6 RID: 36022 RVA: 0x0014CDF1 File Offset: 0x0014AFF1
		public StarterAxieInfo AxieInfo { get; private set; }

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06008CB7 RID: 36023 RVA: 0x0014CDFA File Offset: 0x0014AFFA
		public UnityEvent<AxieItemView> OnSelected { get; } = new UnityEvent<AxieItemView>();

		// Token: 0x06008CB8 RID: 36024 RVA: 0x0014CE04 File Offset: 0x0014B004
		public void Setup(ItemInfo item)
		{
			this.Item = item;
			DataSystem instance = Locator<DataSystem>.Instance;
			this.AxieInfo = instance.Get<StarterAxieInfos>(null).GetByItemId(item.id);
			if (this.AxieInfo != null)
			{
				AxieClass @class = this.AxieInfo.@class;
				this._imgClassIcon.sprite = UnitySingleton<MasterAssetDB>.instance.GetSprite(string.Format("class/{0}.png", @class));
			}
			if (this.Item != null)
			{
				this._txtName.text = item.LName();
			}
			if (this.Item != null)
			{
				UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(this.Item.image, delegate(string s, Sprite sprite)
				{
					this._imgIcon.sprite = sprite;
				}, null);
			}
		}

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06008CB9 RID: 36025 RVA: 0x0014CEB2 File Offset: 0x0014B0B2
		// (set) Token: 0x06008CBA RID: 36026 RVA: 0x0014CEBA File Offset: 0x0014B0BA
		public bool Selected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				this._isSelected = value;
				this._selected.SafeActive(this._isSelected);
			}
		}

		// Token: 0x06008CBB RID: 36027 RVA: 0x0014CED4 File Offset: 0x0014B0D4
		public void OnClick()
		{
			this.OnSelected.Invoke(this);
		}

		// Token: 0x0400432D RID: 17197
		[SerializeField]
		private Image _imgIcon;

		// Token: 0x0400432E RID: 17198
		[SerializeField]
		private Image _imgClassIcon;

		// Token: 0x0400432F RID: 17199
		[SerializeField]
		private TextMeshProUGUI _txtName;

		// Token: 0x04004330 RID: 17200
		[SerializeField]
		private Transform _selected;

		// Token: 0x04004331 RID: 17201
		private bool _isSelected;
	}
}
