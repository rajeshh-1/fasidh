using System;
using UnityEngine;

namespace Axie
{
	// Token: 0x0200090A RID: 2314
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
	public class DrawIfAttribute : PropertyAttribute
	{
		// Token: 0x0600613B RID: 24891 RVA: 0x000BDA78 File Offset: 0x000BBC78
		public DrawIfAttribute(string comparedPropertyName, string requireType)
		{
			this.comparedPropertyName = comparedPropertyName;
			this.requireType = requireType;
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x0600613C RID: 24892 RVA: 0x000BDA8E File Offset: 0x000BBC8E
		public string comparedPropertyName { get; }

		// Token: 0x17001110 RID: 4368
		// (get) Token: 0x0600613D RID: 24893 RVA: 0x000BDA96 File Offset: 0x000BBC96
		public string requireType { get; }
	}
}
