using System;
using System.Numerics;
using Core;
using SkyMavis.AxieMixer.Unity;
using Spine.Unity;
using UnityEngine;

namespace Axie
{
	// Token: 0x02000A45 RID: 2629
	public class AxieFigure : MonoBehaviour
	{
		// Token: 0x0600650E RID: 25870 RVA: 0x000CBABD File Offset: 0x000C9CBD
		public static AxieFigure.Builder CreateBuilder(string packedId, BigInteger genes)
		{
			return new AxieFigure.Builder(packedId, genes);
		}

		// Token: 0x0600650F RID: 25871 RVA: 0x000CBAC6 File Offset: 0x000C9CC6
		public static AxieFigure.Builder CreateBuilder(string packedId)
		{
			return new AxieFigure.Builder(packedId);
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06006510 RID: 25872 RVA: 0x000CBACE File Offset: 0x000C9CCE
		// (set) Token: 0x06006511 RID: 25873 RVA: 0x000CBAD6 File Offset: 0x000C9CD6
		public SkeletonGraphic Graphic { get; private set; }

		// Token: 0x06006512 RID: 25874 RVA: 0x000072EE File Offset: 0x000054EE
		private void Start()
		{
		}

		// Token: 0x02000A46 RID: 2630
		public enum Side
		{
			// Token: 0x04002696 RID: 9878
			Left,
			// Token: 0x04002697 RID: 9879
			Right
		}

		// Token: 0x02000A47 RID: 2631
		public class Builder
		{
			// Token: 0x1700117C RID: 4476
			// (get) Token: 0x06006514 RID: 25876 RVA: 0x000CBADF File Offset: 0x000C9CDF
			// (set) Token: 0x06006515 RID: 25877 RVA: 0x000CBAE7 File Offset: 0x000C9CE7
			public string PackedId { get; private set; }

			// Token: 0x1700117D RID: 4477
			// (get) Token: 0x06006516 RID: 25878 RVA: 0x000CBAF0 File Offset: 0x000C9CF0
			// (set) Token: 0x06006517 RID: 25879 RVA: 0x000CBAF8 File Offset: 0x000C9CF8
			public BigInteger Genes { get; private set; } = BigInteger.Zero;

			// Token: 0x1700117E RID: 4478
			// (get) Token: 0x06006518 RID: 25880 RVA: 0x000CBB01 File Offset: 0x000C9D01
			// (set) Token: 0x06006519 RID: 25881 RVA: 0x000CBB09 File Offset: 0x000C9D09
			public float Scale { get; private set; } = 64f;

			// Token: 0x1700117F RID: 4479
			// (get) Token: 0x0600651A RID: 25882 RVA: 0x000CBB12 File Offset: 0x000C9D12
			// (set) Token: 0x0600651B RID: 25883 RVA: 0x000CBB1A File Offset: 0x000C9D1A
			public AxieAccessory AccessoryConfig { get; private set; }

			// Token: 0x17001180 RID: 4480
			// (get) Token: 0x0600651C RID: 25884 RVA: 0x000CBB23 File Offset: 0x000C9D23
			// (set) Token: 0x0600651D RID: 25885 RVA: 0x000CBB2B File Offset: 0x000C9D2B
			public Action CompletedCallback { get; private set; }

			// Token: 0x17001181 RID: 4481
			// (get) Token: 0x0600651E RID: 25886 RVA: 0x000CBB34 File Offset: 0x000C9D34
			// (set) Token: 0x0600651F RID: 25887 RVA: 0x000CBB3C File Offset: 0x000C9D3C
			public AxieFigure.Side Side { get; private set; } = AxieFigure.Side.Right;

			// Token: 0x06006520 RID: 25888 RVA: 0x000CBB45 File Offset: 0x000C9D45
			public Builder(string packedId, BigInteger genes)
			{
				this.PackedId = packedId;
				this.Genes = genes;
			}

			// Token: 0x06006521 RID: 25889 RVA: 0x000CBB78 File Offset: 0x000C9D78
			public Builder(string packedId)
			{
				this.PackedId = packedId;
			}

			// Token: 0x06006522 RID: 25890 RVA: 0x000CBBA4 File Offset: 0x000C9DA4
			public AxieFigure.Builder SetScale(float scale)
			{
				this.Scale = scale;
				return this;
			}

			// Token: 0x06006523 RID: 25891 RVA: 0x000CBBAE File Offset: 0x000C9DAE
			public AxieFigure.Builder SetAccessory(AxieAccessory accessoryConfig)
			{
				this.AccessoryConfig = accessoryConfig;
				return this;
			}

			// Token: 0x06006524 RID: 25892 RVA: 0x000CBBB8 File Offset: 0x000C9DB8
			public AxieFigure.Builder SetCompletedCallback(Action callback)
			{
				this.CompletedCallback = callback;
				return this;
			}

			// Token: 0x06006525 RID: 25893 RVA: 0x000CBBC2 File Offset: 0x000C9DC2
			public AxieFigure.Builder LookTo(AxieFigure.Side side)
			{
				this.Side = side;
				return this;
			}

			// Token: 0x06006526 RID: 25894 RVA: 0x000CBBCC File Offset: 0x000C9DCC
			public void Build(AxieFigure figure)
			{
				GameObject gameObject = figure.gameObject;
				float scale = Mathf.Abs(this.Scale);
				SkeletonGraphic spine = gameObject.GetComponentInChildren<SkeletonGraphic>();
				if (spine == null)
				{
					spine = gameObject.AddComponent<SkeletonGraphic>();
				}
				figure.Graphic = spine;
				if (this.Genes != BigInteger.Zero)
				{
					Axie2dSpineGenerator instance = Locator<Axie2dSpineGenerator>.Instance;
					SkeletonGraphic spine2 = spine;
					string packedId = this.PackedId;
					BigInteger genes = this.Genes;
					AxieAccessory accessoryConfig = this.AccessoryConfig;
					instance.RenderAxieAsync(spine2, packedId, genes, (accessoryConfig != null) ? accessoryConfig.Meta : null, delegate(string id, Axie2dBuilderResult result)
					{
						base.<Build>g__onRendered|3(id);
					}, false, "", false);
					return;
				}
				if (this.IsChimera(this.PackedId))
				{
					Chimera2dSpineFetcher.RenderAsync(spine, this.PackedId, delegate(string id, SkeletonAsset asset)
					{
						base.<Build>g__onRendered|3(id);
					});
					return;
				}
				Summoner2dFetcher.RenderAsync(spine, this.PackedId, delegate(string id, SkeletonAsset asset)
				{
					base.<Build>g__onRendered|3(id);
				}, false);
			}

			// Token: 0x06006527 RID: 25895 RVA: 0x000CBCCE File Offset: 0x000C9ECE
			private bool IsChimera(string packedId)
			{
				return Locators.DataSystem.Get<ChimeraInfos>(null).Has(packedId);
			}
		}
	}
}
