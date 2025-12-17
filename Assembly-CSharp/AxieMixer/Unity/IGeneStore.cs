using System;
using System.Numerics;
using UnityEngine.Events;

namespace AxieMixer.Unity
{
	// Token: 0x02000672 RID: 1650
	public interface IGeneStore
	{
		// Token: 0x06005442 RID: 21570
		void GetGenesAsync(string packedId, UnityAction<BigInteger> onCompleted);

		// Token: 0x06005443 RID: 21571
		void Cache(string packedId, BigInteger genes);
	}
}
