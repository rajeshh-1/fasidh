using System;
using AxieCore.Singleton;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Axie
{
	// Token: 0x02000ABE RID: 2750
	public class RuneCharmRecipeView : MonoBehaviour
	{
		// Token: 0x060067C7 RID: 26567 RVA: 0x000D593A File Offset: 0x000D3B3A
		public void OnClick()
		{
			UnityEvent<RuneCharmRecipeView> unityEvent = this.onSelect;
			if (unityEvent == null)
			{
				return;
			}
			unityEvent.Invoke(this);
		}

		// Token: 0x060067C8 RID: 26568 RVA: 0x000D5950 File Offset: 0x000D3B50
		public void Setup(RecipeMaterialInfo info)
		{
			this.recipeInfo = info;
			this.icon.SafeAlpha(0f);
			UnitySingleton<MasterAssetDB>.instance.LoadSpriteAsync(info.image, delegate(string s, Sprite sprite)
			{
				this.icon.SafeSprite(sprite);
				this.icon.SafeAlpha(1f);
			}, null);
			this.tmpTitle.SafeText(this.recipeInfo.LName());
			int level = CraftingService.GetLevel();
			this.levelLocker.SafeActive(level < info.craftingLevel);
			this.tmpLevel.SafeText(I2L.crafting_level.Replace("{x}", info.craftingLevel.ToString()));
			this.scholarLocker.SafeActive(this.recipeInfo.IsNft() && GameServerAPI.LoginState.payload.isScholar);
			this.timeLocker.SafeActive(!this.recipeInfo.IsUnlocked());
		}

		// Token: 0x060067C9 RID: 26569 RVA: 0x000D5A29 File Offset: 0x000D3C29
		public void SetSelected(bool isTrue)
		{
			this.selected.SafeActive(isTrue);
		}

		// Token: 0x040028F3 RID: 10483
		public TextMeshProUGUI tmpTitle;

		// Token: 0x040028F4 RID: 10484
		public Image icon;

		// Token: 0x040028F5 RID: 10485
		public GameObject timeLocker;

		// Token: 0x040028F6 RID: 10486
		public GameObject levelLocker;

		// Token: 0x040028F7 RID: 10487
		public GameObject scholarLocker;

		// Token: 0x040028F8 RID: 10488
		public GameObject selected;

		// Token: 0x040028F9 RID: 10489
		public TextMeshProUGUI tmpLevel;

		// Token: 0x040028FA RID: 10490
		public RecipeMaterialInfo recipeInfo;

		// Token: 0x040028FB RID: 10491
		public UnityEvent<RuneCharmRecipeView> onSelect;
	}
}
