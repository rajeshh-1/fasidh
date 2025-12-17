using System;

namespace Axie
{
	// Token: 0x0200101D RID: 4125
	public class TheReducer<T> : BaseReducer where T : ResponseData, new()
	{
		// Token: 0x06008099 RID: 32921 RVA: 0x001244F9 File Offset: 0x001226F9
		public TheReducer() : base(TheReducer<T>.StateName, () => Activator.CreateInstance<T>())
		{
		}

		// Token: 0x0600809A RID: 32922 RVA: 0x00124525 File Offset: 0x00122725
		public sealed override ResponseData Reduce(ResponseData state, FluxAction action)
		{
			return this.Reduce(state as T, action);
		}

		// Token: 0x0600809B RID: 32923 RVA: 0x0012453E File Offset: 0x0012273E
		protected virtual T Reduce(T state, FluxAction action)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04003AC7 RID: 15047
		public static readonly string StateName = HttpConstants.Current.profile + "_" + typeof(T).Name.SnakeCase() + ".json";
	}
}
