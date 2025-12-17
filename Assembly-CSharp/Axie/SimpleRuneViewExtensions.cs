using System;

namespace Axie
{
	// Token: 0x02000CCB RID: 3275
	public static class SimpleRuneViewExtensions
	{
		// Token: 0x06007298 RID: 29336 RVA: 0x000FB87E File Offset: 0x000F9A7E
		public static SimpleRuneView ToSimpleRuneView(this ICollectionRuneView runeView)
		{
			return (SimpleRuneView)runeView;
		}
	}
}
