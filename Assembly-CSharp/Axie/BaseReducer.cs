using System;

namespace Axie
{
	// Token: 0x0200101C RID: 4124
	public abstract class BaseReducer
	{
		// Token: 0x06008095 RID: 32917 RVA: 0x001244CE File Offset: 0x001226CE
		public BaseReducer(string name, Func<ResponseData> defaultValues)
		{
			this.name = name;
			this.defaultValues = defaultValues;
		}

		// Token: 0x06008096 RID: 32918 RVA: 0x001244E4 File Offset: 0x001226E4
		public string GetName()
		{
			return this.name;
		}

		// Token: 0x06008097 RID: 32919 RVA: 0x001244EC File Offset: 0x001226EC
		public ResponseData GetDefault()
		{
			return this.defaultValues();
		}

		// Token: 0x06008098 RID: 32920
		public abstract ResponseData Reduce(ResponseData state, FluxAction action);

		// Token: 0x04003AC5 RID: 15045
		private readonly Func<ResponseData> defaultValues;

		// Token: 0x04003AC6 RID: 15046
		private readonly string name;
	}
}
