using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000B95 RID: 2965
	public class CharmFilterByRarityStars : DataFilterRule<CharmInfo>, ICharmFilterToggle
	{
		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06006C64 RID: 27748 RVA: 0x000AE491 File Offset: 0x000AC691
		public override int Priority
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06006C65 RID: 27749 RVA: 0x000E4A90 File Offset: 0x000E2C90
		public bool IsDirty
		{
			get
			{
				foreach (Dictionary<int, bool> dictionary in this._rarityStars.Values)
				{
					foreach (KeyValuePair<int, bool> keyValuePair in dictionary)
					{
						int num;
						bool flag;
						keyValuePair.Deconstruct(out num, out flag);
						if (!flag)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06006C66 RID: 27750 RVA: 0x000E4B30 File Offset: 0x000E2D30
		public CharmFilterByRarityStars()
		{
			this.Reset();
		}

		// Token: 0x06006C67 RID: 27751 RVA: 0x000E4B49 File Offset: 0x000E2D49
		public bool IsEnable(Rarity rarity, int star)
		{
			return this._rarityStars[rarity][star];
		}

		// Token: 0x06006C68 RID: 27752 RVA: 0x000E4B60 File Offset: 0x000E2D60
		public bool SetEnable(Rarity rarity, int star, bool enable)
		{
			this._rarityStars[rarity][star] = enable;
			return enable;
		}

		// Token: 0x06006C69 RID: 27753 RVA: 0x000E4B84 File Offset: 0x000E2D84
		public override bool IsMatch(CharmInfo info)
		{
			Rarity rarity = info.Item().rarity;
			int star = info.GetStar();
			return this.IsEnable(rarity, star);
		}

		// Token: 0x06006C6A RID: 27754 RVA: 0x000E4BAC File Offset: 0x000E2DAC
		public void Reset()
		{
			foreach (object obj in Enum.GetValues(typeof(Rarity)))
			{
				Rarity key = (Rarity)obj;
				Dictionary<int, bool> dictionary = this._rarityStars[key] = new Dictionary<int, bool>();
				for (int i = 1; i <= 3; i++)
				{
					dictionary[i] = true;
				}
			}
		}

		// Token: 0x04002BB4 RID: 11188
		private Dictionary<Rarity, Dictionary<int, bool>> _rarityStars = new Dictionary<Rarity, Dictionary<int, bool>>();
	}
}
