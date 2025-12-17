using System;

namespace Core
{
	// Token: 0x0200139A RID: 5018
	[AttributeUsage(AttributeTargets.Method)]
	public class CFuncAttribute : Attribute
	{
		// Token: 0x04004691 RID: 18065
		public Action test;
	}
}
