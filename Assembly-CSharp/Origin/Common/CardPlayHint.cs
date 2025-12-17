using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.Common
{
	// Token: 0x0200064B RID: 1611
	public sealed class CardPlayHint : IState
	{
		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x060052DD RID: 21213 RVA: 0x00085A25 File Offset: 0x00083C25
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x060052DE RID: 21214 RVA: 0x00085A2D File Offset: 0x00083C2D
		// (set) Token: 0x060052DF RID: 21215 RVA: 0x00085A35 File Offset: 0x00083C35
		public uint CardId { get; set; }

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x060052E0 RID: 21216 RVA: 0x00085A3E File Offset: 0x00083C3E
		// (set) Token: 0x060052E1 RID: 21217 RVA: 0x00085A46 File Offset: 0x00083C46
		public bool AreTargetsPredictable { get; set; }

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x060052E2 RID: 21218 RVA: 0x00085A4F File Offset: 0x00083C4F
		// (set) Token: 0x060052E3 RID: 21219 RVA: 0x00085A57 File Offset: 0x00083C57
		public Vector<uint> TargetCandidates { get; set; }

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x060052E4 RID: 21220 RVA: 0x00085A60 File Offset: 0x00083C60
		// (set) Token: 0x060052E5 RID: 21221 RVA: 0x00085A68 File Offset: 0x00083C68
		public Option<uint> NumOptions { get; set; }

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x060052E6 RID: 21222 RVA: 0x00085A71 File Offset: 0x00083C71
		// (set) Token: 0x060052E7 RID: 21223 RVA: 0x00085A79 File Offset: 0x00083C79
		public Option<uint> NumTargets { get; set; }

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x060052E8 RID: 21224 RVA: 0x00085A82 File Offset: 0x00083C82
		// (set) Token: 0x060052E9 RID: 21225 RVA: 0x00085A8A File Offset: 0x00083C8A
		public Vector<uint> PositionCandidates { get; set; }

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x060052EA RID: 21226 RVA: 0x00085A93 File Offset: 0x00083C93
		// (set) Token: 0x060052EB RID: 21227 RVA: 0x00085A9B File Offset: 0x00083C9B
		public Option<uint> NumPositions { get; set; }

		// Token: 0x060052EC RID: 21228 RVA: 0x00085AA4 File Offset: 0x00083CA4
		public CardPlayHint(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.TargetCandidates = new Vector<uint>(this.Path.GetNested(2U), null);
			this.NumOptions = new Option<uint>(this.Path.GetNested(3U));
			this.NumTargets = new Option<uint>(this.Path.GetNested(4U));
			this.PositionCandidates = new Vector<uint>(this.Path.GetNested(8U), null);
			this.NumPositions = new Option<uint>(this.Path.GetNested(9U));
		}

		// Token: 0x140002DA RID: 730
		// (add) Token: 0x060052ED RID: 21229 RVA: 0x00085B40 File Offset: 0x00083D40
		// (remove) Token: 0x060052EE RID: 21230 RVA: 0x00085B74 File Offset: 0x00083D74
		public static event EventHandler<FieldUpdateEventArgs<uint, CardPlayHint>> OnCardIdUpdate;

		// Token: 0x140002DB RID: 731
		// (add) Token: 0x060052EF RID: 21231 RVA: 0x00085BA8 File Offset: 0x00083DA8
		// (remove) Token: 0x060052F0 RID: 21232 RVA: 0x00085BDC File Offset: 0x00083DDC
		public static event EventHandler<FieldUpdateEventArgs<bool, CardPlayHint>> OnAreTargetsPredictableUpdate;

		// Token: 0x140002DC RID: 732
		// (add) Token: 0x060052F1 RID: 21233 RVA: 0x00085C10 File Offset: 0x00083E10
		// (remove) Token: 0x060052F2 RID: 21234 RVA: 0x00085C44 File Offset: 0x00083E44
		public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, CardPlayHint>> OnTargetCandidatesUpdate;

		// Token: 0x140002DD RID: 733
		// (add) Token: 0x060052F3 RID: 21235 RVA: 0x00085C78 File Offset: 0x00083E78
		// (remove) Token: 0x060052F4 RID: 21236 RVA: 0x00085CAC File Offset: 0x00083EAC
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, CardPlayHint>> OnNumOptionsUpdate;

		// Token: 0x140002DE RID: 734
		// (add) Token: 0x060052F5 RID: 21237 RVA: 0x00085CE0 File Offset: 0x00083EE0
		// (remove) Token: 0x060052F6 RID: 21238 RVA: 0x00085D14 File Offset: 0x00083F14
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, CardPlayHint>> OnNumTargetsUpdate;

		// Token: 0x140002DF RID: 735
		// (add) Token: 0x060052F7 RID: 21239 RVA: 0x00085D48 File Offset: 0x00083F48
		// (remove) Token: 0x060052F8 RID: 21240 RVA: 0x00085D7C File Offset: 0x00083F7C
		public static event EventHandler<FieldUpdateEventArgs<Vector<uint>, CardPlayHint>> OnPositionCandidatesUpdate;

		// Token: 0x140002E0 RID: 736
		// (add) Token: 0x060052F9 RID: 21241 RVA: 0x00085DB0 File Offset: 0x00083FB0
		// (remove) Token: 0x060052FA RID: 21242 RVA: 0x00085DE4 File Offset: 0x00083FE4
		public static event EventHandler<FieldUpdateEventArgs<Option<uint>, CardPlayHint>> OnNumPositionsUpdate;

		// Token: 0x060052FB RID: 21243 RVA: 0x00085E17 File Offset: 0x00084017
		public static void ClearCardIdUpdateHandlers()
		{
			CardPlayHint.OnCardIdUpdate = null;
		}

		// Token: 0x060052FC RID: 21244 RVA: 0x00085E1F File Offset: 0x0008401F
		public static void ClearAreTargetsPredictableUpdateHandlers()
		{
			CardPlayHint.OnAreTargetsPredictableUpdate = null;
		}

		// Token: 0x060052FD RID: 21245 RVA: 0x00085E27 File Offset: 0x00084027
		public static void ClearTargetCandidatesUpdateHandlers()
		{
			CardPlayHint.OnTargetCandidatesUpdate = null;
		}

		// Token: 0x060052FE RID: 21246 RVA: 0x00085E2F File Offset: 0x0008402F
		public static void ClearNumOptionsUpdateHandlers()
		{
			CardPlayHint.OnNumOptionsUpdate = null;
		}

		// Token: 0x060052FF RID: 21247 RVA: 0x00085E37 File Offset: 0x00084037
		public static void ClearNumTargetsUpdateHandlers()
		{
			CardPlayHint.OnNumTargetsUpdate = null;
		}

		// Token: 0x06005300 RID: 21248 RVA: 0x00085E3F File Offset: 0x0008403F
		public static void ClearPositionCandidatesUpdateHandlers()
		{
			CardPlayHint.OnPositionCandidatesUpdate = null;
		}

		// Token: 0x06005301 RID: 21249 RVA: 0x00085E47 File Offset: 0x00084047
		public static void ClearNumPositionsUpdateHandlers()
		{
			CardPlayHint.OnNumPositionsUpdate = null;
		}

		// Token: 0x06005302 RID: 21250 RVA: 0x00085E4F File Offset: 0x0008404F
		public static void ClearUpdateHandlers()
		{
			CardPlayHint.OnCardIdUpdate = null;
			CardPlayHint.OnAreTargetsPredictableUpdate = null;
			CardPlayHint.OnTargetCandidatesUpdate = null;
			CardPlayHint.OnNumOptionsUpdate = null;
			CardPlayHint.OnNumTargetsUpdate = null;
			CardPlayHint.OnPositionCandidatesUpdate = null;
			CardPlayHint.OnNumPositionsUpdate = null;
		}

		// Token: 0x06005303 RID: 21251 RVA: 0x00085E7B File Offset: 0x0008407B
		public static CardPlayHint Deserialize(IReader reader, Path path = null)
		{
			CardPlayHint cardPlayHint = new CardPlayHint(path);
			cardPlayHint.Replace(reader, false);
			return cardPlayHint;
		}

		// Token: 0x06005304 RID: 21252 RVA: 0x00085E8C File Offset: 0x0008408C
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Varint);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			case 4U:
				return new WireType?(WireType.Sized);
			case 8U:
				return new WireType?(WireType.Sized);
			case 9U:
				return new WireType?(WireType.Sized);
			}
			return null;
		}

		// Token: 0x06005305 RID: 21253 RVA: 0x00085F04 File Offset: 0x00084104
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 2U:
				return this.TargetCandidates;
			case 3U:
				return this.NumOptions;
			case 4U:
				return this.NumTargets;
			case 8U:
				return this.PositionCandidates;
			case 9U:
				return this.NumPositions;
			}
			return null;
		}

		// Token: 0x06005306 RID: 21254 RVA: 0x00085F60 File Offset: 0x00084160
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.CardId = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.CardId, CardPlayHint.OnCardIdUpdate, shouldNotify);
				return;
			case 1U:
				this.AreTargetsPredictable = this.MaybeNotify<bool>(1U, reader.ReadBoolean(), this.AreTargetsPredictable, CardPlayHint.OnAreTargetsPredictableUpdate, shouldNotify);
				return;
			case 2U:
				this.TargetCandidates = this.MaybeNotify<Vector<uint>>(2U, Vector<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.TargetCandidates, CardPlayHint.OnTargetCandidatesUpdate, shouldNotify);
				return;
			case 3U:
				this.NumOptions = this.MaybeNotify<Option<uint>>(3U, Option<uint>.Deserialize(reader, this.Path.GetNested(3U)), this.NumOptions, CardPlayHint.OnNumOptionsUpdate, shouldNotify);
				return;
			case 4U:
				this.NumTargets = this.MaybeNotify<Option<uint>>(4U, Option<uint>.Deserialize(reader, this.Path.GetNested(4U)), this.NumTargets, CardPlayHint.OnNumTargetsUpdate, shouldNotify);
				return;
			case 8U:
				this.PositionCandidates = this.MaybeNotify<Vector<uint>>(8U, Vector<uint>.Deserialize(reader, this.Path.GetNested(8U)), this.PositionCandidates, CardPlayHint.OnPositionCandidatesUpdate, shouldNotify);
				return;
			case 9U:
				this.NumPositions = this.MaybeNotify<Option<uint>>(9U, Option<uint>.Deserialize(reader, this.Path.GetNested(9U)), this.NumPositions, CardPlayHint.OnNumPositionsUpdate, shouldNotify);
				return;
			}
			reader.SkipField(wireType);
		}

		// Token: 0x06005307 RID: 21255 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005308 RID: 21256 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06005309 RID: 21257 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600530A RID: 21258 RVA: 0x000860CC File Offset: 0x000842CC
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPlayHint>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, CardPlayHint> e = new FieldUpdateEventArgs<TValue, CardPlayHint>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
