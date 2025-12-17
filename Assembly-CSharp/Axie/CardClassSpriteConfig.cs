using System;
using System.Collections.Generic;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200088B RID: 2187
	[CreateAssetMenu(menuName = "Axie/CardClassSprite", fileName = "CardClassSprite")]
	public class CardClassSpriteConfig : ScriptableObject
	{
		// Token: 0x06005E90 RID: 24208 RVA: 0x000B4AD4 File Offset: 0x000B2CD4
		public CardClassSpriteConfig.SpriteInfo Get(AxieClass axieClass)
		{
			return this._spriteInfos.Find((CardClassSpriteConfig.SpriteInfo info) => info.axieClass == axieClass);
		}

		// Token: 0x04001FE0 RID: 8160
		[SerializeField]
		private List<CardClassSpriteConfig.SpriteInfo> _spriteInfos;

		// Token: 0x0200088C RID: 2188
		[Serializable]
		public class SpriteInfo
		{
			// Token: 0x04001FE1 RID: 8161
			public AxieClass axieClass;

			// Token: 0x04001FE2 RID: 8162
			public Sprite sprIcon;

			// Token: 0x04001FE3 RID: 8163
			public Sprite sprBG;
		}
	}
}
