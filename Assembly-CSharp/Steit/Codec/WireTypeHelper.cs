using System;

namespace Steit.Codec
{
	// Token: 0x020001EF RID: 495
	public static class WireTypeHelper
	{
		// Token: 0x06000C76 RID: 3190 RVA: 0x000237E8 File Offset: 0x000219E8
		public static WireType New(uint value)
		{
			if (value == 0U || value == 2U)
			{
				return (WireType)value;
			}
			throw new ArgumentException(string.Format("Invalid wire type value: {0}", value));
		}
	}
}
