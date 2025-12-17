using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x0200043A RID: 1082
	public sealed class Playability : IEnumState, IState
	{
		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060033E5 RID: 13285 RVA: 0x0005FA61 File Offset: 0x0005DC61
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060033E6 RID: 13286 RVA: 0x0005FA69 File Offset: 0x0005DC69
		// (set) Token: 0x060033E7 RID: 13287 RVA: 0x0005FA71 File Offset: 0x0005DC71
		public uint Tag { get; set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060033E8 RID: 13288 RVA: 0x0005FA7A File Offset: 0x0005DC7A
		// (set) Token: 0x060033E9 RID: 13289 RVA: 0x0005FA82 File Offset: 0x0005DC82
		public IState Variant { get; set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060033EA RID: 13290 RVA: 0x0005FA8B File Offset: 0x0005DC8B
		[JsonIgnore]
		public Playability.Playable PlayableVariant
		{
			get
			{
				return this.Variant as Playability.Playable;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060033EB RID: 13291 RVA: 0x0005FA98 File Offset: 0x0005DC98
		[JsonIgnore]
		public Playability.Unplayable UnplayableVariant
		{
			get
			{
				return this.Variant as Playability.Unplayable;
			}
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x0005FAA5 File Offset: 0x0005DCA5
		public Playability(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x0005FAB0 File Offset: 0x0005DCB0
		public Playability(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new Playability.Playable(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new Playability.Playable(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new Playability.Unplayable(this.Path.GetNested(1U));
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x0005FB2A File Offset: 0x0005DD2A
		public static Playability NewPlayable(Path path = null)
		{
			return new Playability(path, 0U);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0005FB33 File Offset: 0x0005DD33
		public static Playability NewUnplayable(Path path = null)
		{
			return new Playability(path, 1U);
		}

		// Token: 0x1400022B RID: 555
		// (add) Token: 0x060033F0 RID: 13296 RVA: 0x0005FB3C File Offset: 0x0005DD3C
		// (remove) Token: 0x060033F1 RID: 13297 RVA: 0x0005FB70 File Offset: 0x0005DD70
		public static event EventHandler<VariantUpdateEventArgs<Playability>> OnUpdate;

		// Token: 0x060033F2 RID: 13298 RVA: 0x0005FBA3 File Offset: 0x0005DDA3
		public static void ClearUpdateHandlers()
		{
			Playability.OnUpdate = null;
		}

		// Token: 0x060033F3 RID: 13299 RVA: 0x0005FBAB File Offset: 0x0005DDAB
		public static Playability Deserialize(IReader reader, Path path = null)
		{
			Playability playability = new Playability(path);
			playability.Replace(reader, false);
			return playability;
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x0005FBBC File Offset: 0x0005DDBC
		public WireType? GetWireType(uint tag)
		{
			if (tag == 0U)
			{
				return new WireType?(WireType.Sized);
			}
			if (tag != 1U)
			{
				return null;
			}
			return new WireType?(WireType.Sized);
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x0005FBE9 File Offset: 0x0005DDE9
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x0005FBFC File Offset: 0x0005DDFC
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, Playability.Playable.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, Playability.Unplayable.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033F9 RID: 13305 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060033FA RID: 13306 RVA: 0x0005FC50 File Offset: 0x0005DE50
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<Playability> e = new VariantUpdateEventArgs<Playability>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<Playability>> onUpdate = Playability.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001167 RID: 4455
		public const uint PlayableTag = 0U;

		// Token: 0x04001168 RID: 4456
		public const uint UnplayableTag = 1U;

		// Token: 0x0200043B RID: 1083
		public sealed class Playable : IState
		{
			// Token: 0x17000B01 RID: 2817
			// (get) Token: 0x060033FB RID: 13307 RVA: 0x0005FC95 File Offset: 0x0005DE95
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x060033FC RID: 13308 RVA: 0x0005FC9D File Offset: 0x0005DE9D
			internal Playable(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x060033FD RID: 13309 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x060033FE RID: 13310 RVA: 0x0005FCB5 File Offset: 0x0005DEB5
			internal static Playability.Playable Deserialize(IReader reader, Path path = null)
			{
				Playability.Playable playable = new Playability.Playable(path);
				playable.Replace(reader, false);
				return playable;
			}

			// Token: 0x060033FF RID: 13311 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003400 RID: 13312 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003401 RID: 13313 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x06003402 RID: 13314 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003403 RID: 13315 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003404 RID: 13316 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003405 RID: 13317 RVA: 0x0005FCE0 File Offset: 0x0005DEE0
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Playability.Playable>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Playability.Playable> e = new FieldUpdateEventArgs<TValue, Playability.Playable>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x0200043C RID: 1084
		public sealed class Unplayable : IState
		{
			// Token: 0x17000B02 RID: 2818
			// (get) Token: 0x06003406 RID: 13318 RVA: 0x0005FD09 File Offset: 0x0005DF09
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003407 RID: 13319 RVA: 0x0005FD11 File Offset: 0x0005DF11
			internal Unplayable(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003408 RID: 13320 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003409 RID: 13321 RVA: 0x0005FD29 File Offset: 0x0005DF29
			internal static Playability.Unplayable Deserialize(IReader reader, Path path = null)
			{
				Playability.Unplayable unplayable = new Playability.Unplayable(path);
				unplayable.Replace(reader, false);
				return unplayable;
			}

			// Token: 0x0600340A RID: 13322 RVA: 0x0005FD3C File Offset: 0x0005DF3C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600340B RID: 13323 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600340C RID: 13324 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600340D RID: 13325 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600340E RID: 13326 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600340F RID: 13327 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003410 RID: 13328 RVA: 0x0005FD54 File Offset: 0x0005DF54
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, Playability.Unplayable>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, Playability.Unplayable> e = new FieldUpdateEventArgs<TValue, Playability.Unplayable>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}
	}
}
