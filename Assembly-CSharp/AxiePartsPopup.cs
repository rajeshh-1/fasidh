using System;
using System.Collections.Generic;
using Axie;
using TMPro;
using UIManagement;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000064 RID: 100
public class AxiePartsPopup : BaseUIView
{
	// Token: 0x0600021B RID: 539 RVA: 0x00008B48 File Offset: 0x00006D48
	protected override void OnBeforeShow(object initData)
	{
		this.axieData = (AxieData)initData;
		this.Setup();
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00008B5C File Offset: 0x00006D5C
	private void Setup()
	{
		if (string.IsNullOrEmpty(this.axieData.BodySkin))
		{
			this.bodySkin.SafeActive(false);
		}
		else
		{
			this.bodySkin.SafeActive(true);
			this.bodySkin.LoadSpriteAsync("collectible-tag/" + this.axieData.BodySkin + ".png", delegate
			{
				this.bodySkin.SafeActive(this.bodySkin.sprite != null);
			});
		}
		this.bodyShape.LoadSpriteAsync("axie-body/" + this.axieData.BodyShape + ".png", null);
		this.bodyShapeName.SafeText(this.axieData.BodyShape);
		this.spineRenderer.RenderAsync(this.axieData);
		List<Part> parts = this.axieData.GetParts();
		for (int i = 0; i < parts.Count; i++)
		{
			Part part = parts[i];
			CardInfo cardInfo = CardInfoDictionary.Find(part.abilityId, part.stage);
			this.cards[i].SetCardInfo(cardInfo, new CardViewOptions
			{
				isMorphed = part.isMorphed
			});
			this.partTypes[i].Setup(this.axieData.@class, part.type);
			if (string.IsNullOrEmpty(part.SkinName))
			{
				this.skins[i].SafeActive(false);
			}
			else
			{
				this.skins[i].SafeActive(true);
				this.skins[i].LoadSpriteAsync("collectible-tag/" + part.SkinName + ".png", null);
			}
		}
	}

	// Token: 0x04000105 RID: 261
	[Header("Body")]
	public Image bodySkin;

	// Token: 0x04000106 RID: 262
	public Image bodyShape;

	// Token: 0x04000107 RID: 263
	public TextMeshProUGUI bodyShapeName;

	// Token: 0x04000108 RID: 264
	[Header("Parts")]
	public Image[] skins = new Image[0];

	// Token: 0x04000109 RID: 265
	public SpineRenderer spineRenderer;

	// Token: 0x0400010A RID: 266
	public PartTypeView[] partTypes = new PartTypeView[0];

	// Token: 0x0400010B RID: 267
	public CardView[] cards = new CardView[0];

	// Token: 0x0400010C RID: 268
	private AxieData axieData;
}
