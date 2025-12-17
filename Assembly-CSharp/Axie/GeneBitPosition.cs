using System;
using System.Collections.Generic;

namespace Axie
{
	// Token: 0x0200097C RID: 2428
	public class GeneBitPosition
	{
		// Token: 0x04002495 RID: 9365
		public GeneBitPosition.Position bodyStage = new GeneBitPosition.Position(47, 3);

		// Token: 0x04002496 RID: 9366
		public GeneBitPosition.Position nftContribution = new GeneBitPosition.Position(87, 5);

		// Token: 0x04002497 RID: 9367
		public Dictionary<PartType, GeneBitPosition.Position> partLevels = new Dictionary<PartType, GeneBitPosition.Position>
		{
			{
				PartType.Eyes,
				new GeneBitPosition.Position(140, 3)
			},
			{
				PartType.Mouth,
				new GeneBitPosition.Position(204, 3)
			},
			{
				PartType.Ears,
				new GeneBitPosition.Position(268, 3)
			},
			{
				PartType.Horn,
				new GeneBitPosition.Position(332, 3)
			},
			{
				PartType.Back,
				new GeneBitPosition.Position(396, 3)
			},
			{
				PartType.Tail,
				new GeneBitPosition.Position(460, 3)
			}
		};

		// Token: 0x0200097D RID: 2429
		public class Position
		{
			// Token: 0x060062CB RID: 25291 RVA: 0x000C3AF6 File Offset: 0x000C1CF6
			public Position(int index, int length)
			{
				this.index = index;
				this.length = length;
			}

			// Token: 0x04002498 RID: 9368
			public int index;

			// Token: 0x04002499 RID: 9369
			public int length;
		}
	}
}
