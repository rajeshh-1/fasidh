using System;
using Newtonsoft.Json;
using Steit.Builtins;
using Steit.Codec;
using Steit.Collections;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000459 RID: 1113
	public sealed class TargetHint : IState
	{
		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06003610 RID: 13840 RVA: 0x00062DA1 File Offset: 0x00060FA1
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x00062DA9 File Offset: 0x00060FA9
		// (set) Token: 0x06003612 RID: 13842 RVA: 0x00062DB1 File Offset: 0x00060FB1
		public uint CardId { get; set; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x00062DBA File Offset: 0x00060FBA
		// (set) Token: 0x06003614 RID: 13844 RVA: 0x00062DC2 File Offset: 0x00060FC2
		public StateList<uint> CardCandidates { get; set; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x00062DCB File Offset: 0x00060FCB
		// (set) Token: 0x06003616 RID: 13846 RVA: 0x00062DD3 File Offset: 0x00060FD3
		public Maybe<uint> NumCards { get; set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x00062DDC File Offset: 0x00060FDC
		// (set) Token: 0x06003618 RID: 13848 RVA: 0x00062DE4 File Offset: 0x00060FE4
		public Maybe<uint> MinNumCards { get; set; }

		// Token: 0x06003619 RID: 13849 RVA: 0x00062DF0 File Offset: 0x00060FF0
		public TargetHint(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.CardCandidates = new StateList<uint>(this.Path.GetNested(1U), null);
			this.NumCards = new Maybe<uint>(this.Path.GetNested(2U));
			this.MinNumCards = new Maybe<uint>(this.Path.GetNested(3U));
		}

		// Token: 0x1400024B RID: 587
		// (add) Token: 0x0600361A RID: 13850 RVA: 0x00062E5C File Offset: 0x0006105C
		// (remove) Token: 0x0600361B RID: 13851 RVA: 0x00062E90 File Offset: 0x00061090
		public static event EventHandler<FieldUpdateEventArgs<uint, TargetHint>> OnCardIdUpdate;

		// Token: 0x1400024C RID: 588
		// (add) Token: 0x0600361C RID: 13852 RVA: 0x00062EC4 File Offset: 0x000610C4
		// (remove) Token: 0x0600361D RID: 13853 RVA: 0x00062EF8 File Offset: 0x000610F8
		public static event EventHandler<FieldUpdateEventArgs<StateList<uint>, TargetHint>> OnCardCandidatesUpdate;

		// Token: 0x1400024D RID: 589
		// (add) Token: 0x0600361E RID: 13854 RVA: 0x00062F2C File Offset: 0x0006112C
		// (remove) Token: 0x0600361F RID: 13855 RVA: 0x00062F60 File Offset: 0x00061160
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, TargetHint>> OnNumCardsUpdate;

		// Token: 0x1400024E RID: 590
		// (add) Token: 0x06003620 RID: 13856 RVA: 0x00062F94 File Offset: 0x00061194
		// (remove) Token: 0x06003621 RID: 13857 RVA: 0x00062FC8 File Offset: 0x000611C8
		public static event EventHandler<FieldUpdateEventArgs<Maybe<uint>, TargetHint>> OnMinNumCardsUpdate;

		// Token: 0x06003622 RID: 13858 RVA: 0x00062FFB File Offset: 0x000611FB
		public static void ClearCardIdUpdateHandlers()
		{
			TargetHint.OnCardIdUpdate = null;
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00063003 File Offset: 0x00061203
		public static void ClearCardCandidatesUpdateHandlers()
		{
			TargetHint.OnCardCandidatesUpdate = null;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x0006300B File Offset: 0x0006120B
		public static void ClearNumCardsUpdateHandlers()
		{
			TargetHint.OnNumCardsUpdate = null;
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x00063013 File Offset: 0x00061213
		public static void ClearMinNumCardsUpdateHandlers()
		{
			TargetHint.OnMinNumCardsUpdate = null;
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x0006301B File Offset: 0x0006121B
		public static void ClearUpdateHandlers()
		{
			TargetHint.OnCardIdUpdate = null;
			TargetHint.OnCardCandidatesUpdate = null;
			TargetHint.OnNumCardsUpdate = null;
			TargetHint.OnMinNumCardsUpdate = null;
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00063035 File Offset: 0x00061235
		public static TargetHint Deserialize(IReader reader, Path path = null)
		{
			TargetHint targetHint = new TargetHint(path);
			targetHint.Replace(reader, false);
			return targetHint;
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x00063048 File Offset: 0x00061248
		public WireType? GetWireType(uint tag)
		{
			switch (tag)
			{
			case 0U:
				return new WireType?(WireType.Varint);
			case 1U:
				return new WireType?(WireType.Sized);
			case 2U:
				return new WireType?(WireType.Sized);
			case 3U:
				return new WireType?(WireType.Sized);
			default:
				return null;
			}
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x00063092 File Offset: 0x00061292
		public IState GetNested(uint tag)
		{
			switch (tag)
			{
			case 1U:
				return this.CardCandidates;
			case 2U:
				return this.NumCards;
			case 3U:
				return this.MinNumCards;
			default:
				return null;
			}
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x000630C0 File Offset: 0x000612C0
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			switch (tag)
			{
			case 0U:
				this.CardId = this.MaybeNotify<uint>(0U, reader.ReadUInt32(), this.CardId, TargetHint.OnCardIdUpdate, shouldNotify);
				return;
			case 1U:
				this.CardCandidates = this.MaybeNotify<StateList<uint>>(1U, StateList<uint>.Deserialize(reader, this.Path.GetNested(1U)), this.CardCandidates, TargetHint.OnCardCandidatesUpdate, shouldNotify);
				return;
			case 2U:
				this.NumCards = this.MaybeNotify<Maybe<uint>>(2U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(2U)), this.NumCards, TargetHint.OnNumCardsUpdate, shouldNotify);
				return;
			case 3U:
				this.MinNumCards = this.MaybeNotify<Maybe<uint>>(3U, Maybe<uint>.Deserialize(reader, this.Path.GetNested(3U)), this.MinNumCards, TargetHint.OnMinNumCardsUpdate, shouldNotify);
				return;
			default:
				reader.SkipField(wireType);
				return;
			}
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x00063198 File Offset: 0x00061398
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, TargetHint>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, TargetHint> e = new FieldUpdateEventArgs<TValue, TargetHint>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
