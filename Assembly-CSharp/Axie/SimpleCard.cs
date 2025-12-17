using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x020008A2 RID: 2210
	public class SimpleCard : MonoBehaviour
	{
		// Token: 0x06005F3C RID: 24380 RVA: 0x000B70EA File Offset: 0x000B52EA
		private void Awake()
		{
			this.button = base.GetComponent<Button>();
		}

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06005F3D RID: 24381 RVA: 0x000B70F8 File Offset: 0x000B52F8
		// (set) Token: 0x06005F3E RID: 24382 RVA: 0x000B7100 File Offset: 0x000B5300
		public UnityEvent<SimpleCard> OnCardClicked { get; private set; } = new UnityEvent<SimpleCard>();

		// Token: 0x170010D9 RID: 4313
		// (get) Token: 0x06005F3F RID: 24383 RVA: 0x000B7109 File Offset: 0x000B5309
		// (set) Token: 0x06005F40 RID: 24384 RVA: 0x000B7111 File Offset: 0x000B5311
		public Part Part { get; set; }

		// Token: 0x170010DA RID: 4314
		// (get) Token: 0x06005F41 RID: 24385 RVA: 0x000B711A File Offset: 0x000B531A
		// (set) Token: 0x06005F42 RID: 24386 RVA: 0x000B7122 File Offset: 0x000B5322
		public CardInfo CardInfo
		{
			get
			{
				return this._cardInfo;
			}
			set
			{
				this._cardInfo = value;
			}
		}

		// Token: 0x170010DB RID: 4315
		// (get) Token: 0x06005F43 RID: 24387 RVA: 0x000B712B File Offset: 0x000B532B
		// (set) Token: 0x06005F44 RID: 24388 RVA: 0x000B7133 File Offset: 0x000B5333
		public bool IsUpgraded
		{
			get
			{
				return this.isUpgraded;
			}
			set
			{
				this.isUpgraded = value;
				this.upgradedView.SafeActive(this.isUpgraded);
				this.attributes.SafeActive(!this.isUpgraded);
			}
		}

		// Token: 0x170010DC RID: 4316
		// (set) Token: 0x06005F45 RID: 24389 RVA: 0x000B7161 File Offset: 0x000B5361
		public bool Upgradable
		{
			set
			{
				this.notification.SetActive(value);
			}
		}

		// Token: 0x170010DD RID: 4317
		// (set) Token: 0x06005F46 RID: 24390 RVA: 0x000B716F File Offset: 0x000B536F
		public bool Interactable
		{
			set
			{
				if (this.button != null)
				{
					this.button.interactable = value;
				}
			}
		}

		// Token: 0x06005F47 RID: 24391 RVA: 0x000B718C File Offset: 0x000B538C
		public void SetCardInfo(CardInfo info, string axieType, Part part)
		{
			this.CardInfo = info;
			this.Part = part;
			CardMode cardMode = CardMode.AbilityNormal;
			for (int i = 0; i < this.layoutLayers.Count; i++)
			{
				this.layoutLayers[i].SafeActive(i == (int)cardMode);
			}
			string titleText = "";
			CardVisualInfo visualInfo = info.GetVisualInfo(axieType, (part != null) ? part.skin : 0);
			this.layoutLayers[(int)cardMode].SetDisable(false).SetClassSprite(info.partClass).SetSprite(visualInfo.spriteName).SetTitleText(titleText).SetNameText(visualInfo.lName).SetEnergyText(info.energy).SetAttributes(info.attack, info.defense, info.healing).SetDescText(visualInfo.lDesc).SetLevelText(info.stage).SetMainAbility(info).SetPartIcon(info.partClass, info.partType, part.stage + 1).SetAvatar(null);
		}

		// Token: 0x06005F48 RID: 24392 RVA: 0x000B7285 File Offset: 0x000B5485
		public void SetSelected(bool isSelected)
		{
			this.highlight.SetActive(isSelected);
		}

		// Token: 0x06005F49 RID: 24393 RVA: 0x000B7293 File Offset: 0x000B5493
		public void OnClick()
		{
			this.OnCardClicked.Invoke(this);
		}

		// Token: 0x04002061 RID: 8289
		public List<CardLayout> layoutLayers;

		// Token: 0x04002062 RID: 8290
		[SerializeField]
		private GameObject upgradedView;

		// Token: 0x04002063 RID: 8291
		[SerializeField]
		private GameObject highlight;

		// Token: 0x04002064 RID: 8292
		[SerializeField]
		private GameObject notification;

		// Token: 0x04002065 RID: 8293
		[SerializeField]
		private GameObject attributes;

		// Token: 0x04002066 RID: 8294
		private CardInfo _cardInfo;

		// Token: 0x04002067 RID: 8295
		private bool isUpgraded;

		// Token: 0x04002068 RID: 8296
		private Button button;
	}
}
