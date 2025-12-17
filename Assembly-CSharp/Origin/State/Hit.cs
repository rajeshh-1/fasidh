using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000439 RID: 1081
	public sealed class Hit : IState
	{
		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x0005F4CD File Offset: 0x0005D6CD
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060033BD RID: 13245 RVA: 0x0005F4D5 File Offset: 0x0005D6D5
		// (set) Token: 0x060033BE RID: 13246 RVA: 0x0005F4DD File Offset: 0x0005D6DD
		public Vector<Action> BeforeHit { get; set; }

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060033BF RID: 13247 RVA: 0x0005F4E6 File Offset: 0x0005D6E6
		// (set) Token: 0x060033C0 RID: 13248 RVA: 0x0005F4EE File Offset: 0x0005D6EE
		public uint TargetIndex { get; set; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x0005F4F7 File Offset: 0x0005D6F7
		// (set) Token: 0x060033C2 RID: 13250 RVA: 0x0005F4FF File Offset: 0x0005D6FF
		public bool IsBlocked { get; set; }

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x0005F508 File Offset: 0x0005D708
		// (set) Token: 0x060033C4 RID: 13252 RVA: 0x0005F510 File Offset: 0x0005D710
		public bool Misses { get; set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x0005F519 File Offset: 0x0005D719
		// (set) Token: 0x060033C6 RID: 13254 RVA: 0x0005F521 File Offset: 0x0005D721
		public Vector<Action> Damage { get; set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x0005F52A File Offset: 0x0005D72A
		// (set) Token: 0x060033C8 RID: 13256 RVA: 0x0005F532 File Offset: 0x0005D732
		public Vector<Action> AfterHit { get; set; }

		// Token: 0x060033C9 RID: 13257 RVA: 0x0005F53C File Offset: 0x0005D73C
		public Hit(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.BeforeHit = new Vector<Action>(this.Path.GetNested(0U), null);
			this.Damage = new Vector<Action>(this.Path.GetNested(3U), null);
			this.AfterHit = new Vector<Action>(this.Path.GetNested(4U), null);
		}

		// Token: 0x14000225 RID: 549
		// (add) Token: 0x060033CA RID: 13258 RVA: 0x0005F5A8 File Offset: 0x0005D7A8
		// (remove) Token: 0x060033CB RID: 13259 RVA: 0x0005F5DC File Offset: 0x0005D7DC
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Hit>> OnBeforeHitUpdate;

		// Token: 0x14000226 RID: 550
		// (add) Token: 0x060033CC RID: 13260 RVA: 0x0005F610 File Offset: 0x0005D810
		// (remove) Token: 0x060033CD RID: 13261 RVA: 0x0005F644 File Offset: 0x0005D844
		public static event EventHandler<FieldUpdateEventArgs<uint, Hit>> OnTargetIndexUpdate;

		// Token: 0x14000227 RID: 551
		// (add) Token: 0x060033CE RID: 13262 RVA: 0x0005F678 File Offset: 0x0005D878
		// (remove) Token: 0x060033CF RID: 13263 RVA: 0x0005F6AC File Offset: 0x0005D8AC
		public static event EventHandler<FieldUpdateEventArgs<bool, Hit>> OnIsBlockedUpdate;

		// Token: 0x14000228 RID: 552
		// (add) Token: 0x060033D0 RID: 13264 RVA: 0x0005F6E0 File Offset: 0x0005D8E0
		// (remove) Token: 0x060033D1 RID: 13265 RVA: 0x0005F714 File Offset: 0x0005D914
		public static event EventHandler<FieldUpdateEventArgs<bool, Hit>> OnMissesUpdate;

		// Token: 0x14000229 RID: 553
		// (add) Token: 0x060033D2 RID: 13266 RVA: 0x0005F748 File Offset: 0x0005D948
		// (remove) Token: 0x060033D3 RID: 13267 RVA: 0x0005F77C File Offset: 0x0005D97C
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Hit>> OnDamageUpdate;

		// Token: 0x1400022A RID: 554
		// (add) Token: 0x060033D4 RID: 13268 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
		// (remove) Token: 0x060033D5 RID: 13269 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		public static event EventHandler<FieldUpdateEventArgs<Vector<Action>, Hit>> OnAfterHitUpdate;

		// Token: 0x060033D6 RID: 13270 RVA: 0x0005F817 File Offset: 0x0005DA17
		public static void ClearBeforeHitUpdateHandlers()
		{
			Hit.OnBeforeHitUpdate = null;
		}

		// Token: 0x060033D7 RID: 13271 RVA: 0x0005F81F File Offset: 0x0005DA1F
		public static void ClearTargetIndexUpdateHandlers()
		{
			Hit.OnTargetIndexUpdate = null;
		}

		// Token: 0x060033D8 RID: 13272 RVA: 0x0005F827 File Offset: 0x0005DA27
		public static void ClearIsBlockedUpdateHandlers()
		{
			Hit.OnIsBlockedUpdate = null;
		}

		// Token: 0x060033D9 RID: 13273 RVA: 0x0005F82F File Offset: 0x0005DA2F
		public static void ClearMissesUpdateHandlers()
		{
			Hit.OnMissesUpdate = null;
		}

		// Token: 0x060033DA RID: 13274 RVA: 0x0005F837 File Offset: 0x0005DA37
		public static void ClearDamageUpdateHandlers()
		{
			Hit.OnDamageUpdate = null;
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x0005F83F File Offset: 0x0005DA3F
		public static void ClearAfterHitUpdateHandlers()
		{
			Hit.OnAfterHitUpdate = null;
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x0005F847 File Offset: 0x0005DA47
		public static void ClearUpdateHandlers()
		{
			Hit.OnBeforeHitUpdate = null;
			Hit.OnTargetIndexUpdate = null;
			Hit.OnIsBlockedUpdate = null;
			Hit.OnMissesUpdate = null;
			Hit.OnDamageUpdate = null;
			Hit.OnAfterHitUpdate = null;
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x0005F86D File Offset: 0x0005DA6D
		public static Hit Deserialize(IReader reader, Path path = null)
		{
			Hit hit = new Hit(path);
			hit.Replace(reader, false);
			return hit;
		}

		// Token: 0x060033DE RID: 13278 RVA: 0x0005F880 File Offset: 0x0005DA80
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Sized);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Varint);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 5U:
				return new WireType?(WireType.Varint);
			default:
				return null;
			}
		}

		// Token: 0x060033DF RID: 13279 RVA: 0x0005F8E0 File Offset: 0x0005DAE0
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return this.BeforeHit;
			case 3U:
				return this.Damage;
			case 4U:
				return this.AfterHit;
			}
			return null;
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x0005F914 File Offset: 0x0005DB14
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.BeforeHit = this.MaybeNotify<Vector<Action>>(0U, Vector<Action>.Deserialize(reader, this.Path.GetNested(0U)), this.BeforeHit, Hit.OnBeforeHitUpdate, shouldNotify);
				return;
			case 1U:
				this.IsBlocked = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.IsBlocked, Hit.OnIsBlockedUpdate, shouldNotify);
				return;
			case 2U:
				this.Misses = this.MaybeNotify<bool>(2U, reader.ReadBoolean(), this.Misses, Hit.OnMissesUpdate, shouldNotify);
				return;
			case 3U:
				this.Damage = this.MaybeNotify<Vector<Action>>(3U, Vector<Action>.Deserialize(reader, this.Path.GetNested(3U)), this.Damage, Hit.OnDamageUpdate, shouldNotify);
				return;
			case 4U:
				this.AfterHit = this.MaybeNotify<Vector<Action>>(4U, Vector<Action>.Deserialize(reader, this.Path.GetNested(4U)), this.AfterHit, Hit.OnAfterHitUpdate, shouldNotify);
				return;
			case 5U:
				this.TargetIndex = this.MaybeNotify<uint>(5U, reader.ReadUInt32(), this.TargetIndex, Hit.OnTargetIndexUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x0005FA38 File Offset: 0x0005DC38
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Hit>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, Hit> e = new FieldUpdateEventArgs<TValue, Hit>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
