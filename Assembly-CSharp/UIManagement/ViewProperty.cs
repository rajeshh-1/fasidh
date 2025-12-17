using System;

namespace UIManagement
{
	// Token: 0x020001A8 RID: 424
	public class ViewProperty
	{
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0001F89F File Offset: 0x0001DA9F
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x0001F8A7 File Offset: 0x0001DAA7
		public object Data { get; protected set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x0001F8B0 File Offset: 0x0001DAB0
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x0001F8B8 File Offset: 0x0001DAB8
		public string Name { get; protected set; }

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0001F8C1 File Offset: 0x0001DAC1
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x0001F8C9 File Offset: 0x0001DAC9
		public ITransitionData TransitionData { get; set; }

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0001F8D2 File Offset: 0x0001DAD2
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x0001F8DA File Offset: 0x0001DADA
		public float FaderAlpha { get; protected set; }

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0001F8E3 File Offset: 0x0001DAE3
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x0001F8EB File Offset: 0x0001DAEB
		public LayerType Layer { get; protected set; }

		// Token: 0x06000AEA RID: 2794 RVA: 0x00006F54 File Offset: 0x00005154
		public ViewProperty()
		{
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0001F8F4 File Offset: 0x0001DAF4
		public ViewProperty(string viewName, LayerType layerType, object initData, float faderAlpha, ITransitionData transitionData = null)
		{
			this.Init(viewName, layerType, initData, faderAlpha, transitionData);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0001F909 File Offset: 0x0001DB09
		public void Init(string viewName, LayerType layerType, object initData, float faderAlpha, ITransitionData transitionData = null)
		{
			this.Name = viewName;
			this.Data = initData;
			this.FaderAlpha = faderAlpha;
			this.TransitionData = transitionData;
			this.Layer = layerType;
		}
	}
}
