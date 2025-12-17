using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x02000BA3 RID: 2979
	public class CharmFilterByPotentialPoint : DataFilterRule<CharmInfo>
	{
		// Token: 0x06006C85 RID: 27781 RVA: 0x000E4D21 File Offset: 0x000E2F21
		public void Set(AxieClass @class, int maxPP)
		{
			this._maxPPs[@class] = maxPP;
		}

		// Token: 0x06006C86 RID: 27782 RVA: 0x000E4D30 File Offset: 0x000E2F30
		public override bool IsMatch(CharmInfo info)
		{
			int num;
			return this._maxPPs.TryGetValue(info.@class, out num) && num >= info.potentialPoint;
		}

		// Token: 0x04002BB8 RID: 11192
		private Dictionary<AxieClass, int> _maxPPs = new Dictionary<AxieClass, int>();
	}
}
