using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Axie
{
	// Token: 0x0200109A RID: 4250
	public class SpineRenderSystem
	{
		// Token: 0x060082A9 RID: 33449 RVA: 0x0012B35E File Offset: 0x0012955E
		public void AddHandler(ISpineRenderHandler handler)
		{
			this._handlers.Add(handler);
		}

		// Token: 0x060082AA RID: 33450 RVA: 0x0012B36C File Offset: 0x0012956C
		public T GetHandler<T>() where T : ISpineRenderHandler
		{
			Type type = typeof(T);
			return (T)((object)this._handlers.FirstOrDefault((ISpineRenderHandler handler) => handler.GetType() == type));
		}

		// Token: 0x060082AB RID: 33451 RVA: 0x0012B3AC File Offset: 0x001295AC
		public Task<bool> Prepare(SpineRenderer renderer)
		{
			SpineRenderSystem.<Prepare>d__3 <Prepare>d__;
			<Prepare>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
			<Prepare>d__.<>4__this = this;
			<Prepare>d__.renderer = renderer;
			<Prepare>d__.<>1__state = -1;
			<Prepare>d__.<>t__builder.Start<SpineRenderSystem.<Prepare>d__3>(ref <Prepare>d__);
			return <Prepare>d__.<>t__builder.Task;
		}

		// Token: 0x060082AC RID: 33452 RVA: 0x0012B3F8 File Offset: 0x001295F8
		public void Render(SpineRenderer renderer)
		{
			foreach (ISpineRenderHandler spineRenderHandler in this._handlers)
			{
				if (spineRenderHandler.CanHandle(renderer))
				{
					spineRenderHandler.Render(renderer);
				}
			}
		}

		// Token: 0x060082AD RID: 33453 RVA: 0x0012B454 File Offset: 0x00129654
		public void Cleanup(SpineRenderer renderer)
		{
			foreach (ISpineRenderHandler spineRenderHandler in this._handlers)
			{
				spineRenderHandler.Cleanup(renderer);
			}
		}

		// Token: 0x04003BFE RID: 15358
		private List<ISpineRenderHandler> _handlers = new List<ISpineRenderHandler>();
	}
}
