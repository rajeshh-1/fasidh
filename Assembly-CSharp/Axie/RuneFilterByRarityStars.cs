using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000C59 RID: 3161
	public class RuneFilterByRarityStars : DataFilterRule<RuneInfo>, IRuneFilterToggle
	{
		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06007026 RID: 28710 RVA: 0x000AE491 File Offset: 0x000AC691
		public override int Priority
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06007027 RID: 28711 RVA: 0x000F22CC File Offset: 0x000F04CC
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

		// Token: 0x06007028 RID: 28712 RVA: 0x000F236C File Offset: 0x000F056C
		public RuneFilterByRarityStars()
		{
			this.Reset();
		}

		// Token: 0x06007029 RID: 28713 RVA: 0x000F2385 File Offset: 0x000F0585
		public bool IsEnable(Rarity rarity, int star)
		{
			return this._rarityStars[rarity][star];
		}

		// Token: 0x0600702A RID: 28714 RVA: 0x000F239C File Offset: 0x000F059C
		public bool SetEnable(Rarity rarity, int star, bool enable)
		{
			this._rarityStars[rarity][star] = enable;
			return enable;
		}

		// Token: 0x0600702B RID: 28715 RVA: 0x000F23C0 File Offset: 0x000F05C0
		public override bool IsMatch(RuneInfo info)
		{
			Rarity rarity = info.Item().rarity;
			int star = info.GetStar();
			return this.IsEnable(rarity, star);
		}

		// Token: 0x0600702C RID: 28716 RVA: 0x000F23E8 File Offset: 0x000F05E8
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

		// Token: 0x04002E5A RID: 11866
		private Dictionary<Rarity, Dictionary<int, bool>> _rarityStars = new Dictionary<Rarity, Dictionary<int, bool>>();
	}
}
