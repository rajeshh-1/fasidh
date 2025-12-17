using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x02000803 RID: 2051
	public class PagingAPIRequest<T>
	{
		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06005C1C RID: 23580 RVA: 0x000AC431 File Offset: 0x000AA631
		public Dictionary<int, List<T>> Results
		{
			get
			{
				return this._results;
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06005C1D RID: 23581 RVA: 0x000AC439 File Offset: 0x000AA639
		public ResponseMetadata Metadata
		{
			get
			{
				return this._metadata;
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06005C1E RID: 23582 RVA: 0x000AC441 File Offset: 0x000AA641
		// (set) Token: 0x06005C1F RID: 23583 RVA: 0x000AC449 File Offset: 0x000AA649
		public int ItemPerRequest { get; set; } = 100;

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06005C20 RID: 23584 RVA: 0x000AC452 File Offset: 0x000AA652
		// (set) Token: 0x06005C21 RID: 23585 RVA: 0x000AC45A File Offset: 0x000AA65A
		public int Batch { get; set; } = 10;

		// Token: 0x06005C22 RID: 23586 RVA: 0x000AC463 File Offset: 0x000AA663
		public PagingAPIRequest(Func<int, int, Task<PagingAPI<T>>> funcRequest)
		{
			this._funcRequest = funcRequest;
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x000AC498 File Offset: 0x000AA698
		public List<T> GetItems()
		{
			PagingAPIRequest<T>.<>c__DisplayClass17_0 CS$<>8__locals1 = new PagingAPIRequest<T>.<>c__DisplayClass17_0();
			PagingAPIRequest<T>.<>c__DisplayClass17_0 CS$<>8__locals2 = CS$<>8__locals1;
			ResponseMetadata metadata = this._metadata;
			CS$<>8__locals2.list = new List<T>((metadata != null) ? metadata.total : 0);
			this._results.Values.ForEach(delegate(List<T> items)
			{
				if (items != null)
				{
					CS$<>8__locals1.list.AddRange(items);
				}
			});
			return CS$<>8__locals1.list;
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x000AC4EC File Offset: 0x000AA6EC
		public Task SendAsync()
		{
			PagingAPIRequest<T>.<SendAsync>d__18 <SendAsync>d__;
			<SendAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<SendAsync>d__.<>4__this = this;
			<SendAsync>d__.<>1__state = -1;
			<SendAsync>d__.<>t__builder.Start<PagingAPIRequest<T>.<SendAsync>d__18>(ref <SendAsync>d__);
			return <SendAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x000AC530 File Offset: 0x000AA730
		private Task<PagingAPI<T>> Request(int offset, Action<PagingAPI<T>> onCompleted = null)
		{
			PagingAPIRequest<T>.<Request>d__19 <Request>d__;
			<Request>d__.<>t__builder = AsyncTaskMethodBuilder<PagingAPI<T>>.Create();
			<Request>d__.<>4__this = this;
			<Request>d__.offset = offset;
			<Request>d__.onCompleted = onCompleted;
			<Request>d__.<>1__state = -1;
			<Request>d__.<>t__builder.Start<PagingAPIRequest<T>.<Request>d__19>(ref <Request>d__);
			return <Request>d__.<>t__builder.Task;
		}

		// Token: 0x04001D22 RID: 7458
		public Dictionary<int, List<T>> _results = new Dictionary<int, List<T>>();

		// Token: 0x04001D23 RID: 7459
		private HashSet<int> _requestedPages = new HashSet<int>();

		// Token: 0x04001D24 RID: 7460
		private Func<int, int, Task<PagingAPI<T>>> _funcRequest;

		// Token: 0x04001D25 RID: 7461
		private ResponseMetadata _metadata;
	}
}
