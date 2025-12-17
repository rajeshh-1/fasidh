using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000432 RID: 1074
	public sealed class DispelPriority : IEnumState, IState
	{
		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x0005ECF5 File Offset: 0x0005CEF5
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06003353 RID: 13139 RVA: 0x0005ECFD File Offset: 0x0005CEFD
		// (set) Token: 0x06003354 RID: 13140 RVA: 0x0005ED05 File Offset: 0x0005CF05
		public uint Tag { get; set; }

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06003355 RID: 13141 RVA: 0x0005ED0E File Offset: 0x0005CF0E
		// (set) Token: 0x06003356 RID: 13142 RVA: 0x0005ED16 File Offset: 0x0005CF16
		public IState Variant { get; set; }

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06003357 RID: 13143 RVA: 0x0005ED1F File Offset: 0x0005CF1F
		[JsonIgnore]
		public DispelPriority.Stack StackVariant
		{
			get
			{
				return this.Variant as DispelPriority.Stack;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x0005ED2C File Offset: 0x0005CF2C
		[JsonIgnore]
		public DispelPriority.Turn TurnVariant
		{
			get
			{
				return this.Variant as DispelPriority.Turn;
			}
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x0005ED39 File Offset: 0x0005CF39
		public DispelPriority(Path path = null) : this(path, 0U)
		{
		}

		// Token: 0x0600335A RID: 13146 RVA: 0x0005ED44 File Offset: 0x0005CF44
		public DispelPriority(Path path, uint tag)
		{
			this.Path = (path ?? Path.Root);
			this.Tag = tag;
			if (tag == 0U)
			{
				this.Variant = new DispelPriority.Stack(this.Path.GetNested(0U));
				return;
			}
			if (tag != 1U)
			{
				this.Variant = new DispelPriority.Stack(this.Path.GetNested(0U));
				return;
			}
			this.Variant = new DispelPriority.Turn(this.Path.GetNested(1U));
		}

		// Token: 0x0600335B RID: 13147 RVA: 0x0005EDBE File Offset: 0x0005CFBE
		public static DispelPriority NewStack(Path path = null)
		{
			return new DispelPriority(path, 0U);
		}

		// Token: 0x0600335C RID: 13148 RVA: 0x0005EDC7 File Offset: 0x0005CFC7
		public static DispelPriority NewTurn(Path path = null)
		{
			return new DispelPriority(path, 1U);
		}

		// Token: 0x14000222 RID: 546
		// (add) Token: 0x0600335D RID: 13149 RVA: 0x0005EDD0 File Offset: 0x0005CFD0
		// (remove) Token: 0x0600335E RID: 13150 RVA: 0x0005EE04 File Offset: 0x0005D004
		public static event EventHandler<VariantUpdateEventArgs<DispelPriority>> OnUpdate;

		// Token: 0x0600335F RID: 13151 RVA: 0x0005EE37 File Offset: 0x0005D037
		public static void ClearUpdateHandlers()
		{
			DispelPriority.OnUpdate = null;
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x0005EE3F File Offset: 0x0005D03F
		public static DispelPriority Deserialize(IReader reader, Path path = null)
		{
			DispelPriority dispelPriority = new DispelPriority(path);
			dispelPriority.Replace(reader, false);
			return dispelPriority;
		}

		// Token: 0x06003361 RID: 13153 RVA: 0x0005EE50 File Offset: 0x0005D050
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

		// Token: 0x06003362 RID: 13154 RVA: 0x0005EE7D File Offset: 0x0005D07D
		public IState GetNested(uint tag)
		{
			if (tag != this.Tag)
			{
				return null;
			}
			return this.Variant;
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x0005EE90 File Offset: 0x0005D090
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.UpdateAndNotify(0U, DispelPriority.Stack.Deserialize(reader, this.Path.GetNested(0U)), shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipToEnd();
				return;
			}
			this.UpdateAndNotify(1U, DispelPriority.Turn.Deserialize(reader, this.Path.GetNested(1U)), shouldNotify);
		}

		// Token: 0x06003364 RID: 13156 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003365 RID: 13157 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003366 RID: 13158 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003367 RID: 13159 RVA: 0x0005EEE4 File Offset: 0x0005D0E4
		private void UpdateAndNotify(uint newTag, IState newVariant, bool shouldNotify)
		{
			if (shouldNotify)
			{
				VariantUpdateEventArgs<DispelPriority> e = new VariantUpdateEventArgs<DispelPriority>(newTag, newVariant, this.Tag, this.Variant, this);
				EventHandler<VariantUpdateEventArgs<DispelPriority>> onUpdate = DispelPriority.OnUpdate;
				if (onUpdate != null)
				{
					onUpdate(this, e);
				}
			}
			this.Tag = newTag;
			this.Variant = newVariant;
		}

		// Token: 0x04001146 RID: 4422
		public const uint StackTag = 0U;

		// Token: 0x04001147 RID: 4423
		public const uint TurnTag = 1U;

		// Token: 0x02000433 RID: 1075
		public sealed class Stack : IState
		{
			// Token: 0x17000AE9 RID: 2793
			// (get) Token: 0x06003368 RID: 13160 RVA: 0x0005EF29 File Offset: 0x0005D129
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003369 RID: 13161 RVA: 0x0005EF31 File Offset: 0x0005D131
			internal Stack(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x0600336A RID: 13162 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x0600336B RID: 13163 RVA: 0x0005EF49 File Offset: 0x0005D149
			internal static DispelPriority.Stack Deserialize(IReader reader, Path path = null)
			{
				DispelPriority.Stack stack = new DispelPriority.Stack(path);
				stack.Replace(reader, false);
				return stack;
			}

			// Token: 0x0600336C RID: 13164 RVA: 0x0005EF5C File Offset: 0x0005D15C
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x0600336D RID: 13165 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x0600336E RID: 13166 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600336F RID: 13167 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003370 RID: 13168 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003371 RID: 13169 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06003372 RID: 13170 RVA: 0x0005EF74 File Offset: 0x0005D174
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, DispelPriority.Stack>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, DispelPriority.Stack> e = new FieldUpdateEventArgs<TValue, DispelPriority.Stack>(tag, newValue, oldValue, this);
					if (handler != null)
					{
						handler(this, e);
					}
				}
				return newValue;
			}
		}

		// Token: 0x02000434 RID: 1076
		public sealed class Turn : IState
		{
			// Token: 0x17000AEA RID: 2794
			// (get) Token: 0x06003373 RID: 13171 RVA: 0x0005EF9D File Offset: 0x0005D19D
			[JsonIgnore]
			public Path Path { get; }

			// Token: 0x06003374 RID: 13172 RVA: 0x0005EFA5 File Offset: 0x0005D1A5
			internal Turn(Path path = null)
			{
				this.Path = (path ?? Path.Root);
			}

			// Token: 0x06003375 RID: 13173 RVA: 0x000072EE File Offset: 0x000054EE
			public static void ClearUpdateHandlers()
			{
			}

			// Token: 0x06003376 RID: 13174 RVA: 0x0005EFBD File Offset: 0x0005D1BD
			internal static DispelPriority.Turn Deserialize(IReader reader, Path path = null)
			{
				DispelPriority.Turn turn = new DispelPriority.Turn(path);
				turn.Replace(reader, false);
				return turn;
			}

			// Token: 0x06003377 RID: 13175 RVA: 0x0005EFD0 File Offset: 0x0005D1D0
			public WireType? GetWireType(uint tag)
			{
				return null;
			}

			// Token: 0x06003378 RID: 13176 RVA: 0x0001F930 File Offset: 0x0001DB30
			public IState GetNested(uint tag)
			{
				return null;
			}

			// Token: 0x06003379 RID: 13177 RVA: 0x00023C76 File Offset: 0x00021E76
			public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
			{
				reader.SkipField(wireType);
			}

			// Token: 0x0600337A RID: 13178 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPush(IReader reader)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600337B RID: 13179 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayListPop()
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600337C RID: 13180 RVA: 0x000073D5 File Offset: 0x000055D5
			public void ReplayMapRemove(uint key)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600337D RID: 13181 RVA: 0x0005EFE8 File Offset: 0x0005D1E8
			private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, DispelPriority.Turn>> handler, bool shouldNotify)
			{
				if (shouldNotify)
				{
					FieldUpdateEventArgs<TValue, DispelPriority.Turn> e = new FieldUpdateEventArgs<TValue, DispelPriority.Turn>(tag, newValue, oldValue, this);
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
