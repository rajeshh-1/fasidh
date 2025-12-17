using System;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x02001099 RID: 4249
	public interface ISpineRenderHandler
	{
		// Token: 0x060082A5 RID: 33445
		bool CanHandle(SpineRenderer renderer);

		// Token: 0x060082A6 RID: 33446
		Task Prepare(SpineRenderer renderer);

		// Token: 0x060082A7 RID: 33447
		void Render(SpineRenderer renderer);

		// Token: 0x060082A8 RID: 33448
		void Cleanup(SpineRenderer renderer);
	}
}
