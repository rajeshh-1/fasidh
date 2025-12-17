using System;
using Newtonsoft.Json;
using Steit.Codec;
using Steit.State;
using Steit.State.Event;

namespace Origin.State
{
	// Token: 0x02000414 RID: 1044
	public sealed class CardPile : IState
	{
		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x0005CDE9 File Offset: 0x0005AFE9
		[JsonIgnore]
		public Path Path { get; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x0005CDF1 File Offset: 0x0005AFF1
		// (set) Token: 0x060031A5 RID: 12709 RVA: 0x0005CDF9 File Offset: 0x0005AFF9
		public CardPileType PileType { get; set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x0005CE02 File Offset: 0x0005B002
		// (set) Token: 0x060031A7 RID: 12711 RVA: 0x0005CE0A File Offset: 0x0005B00A
		public uint PlayerIndex { get; set; }

		// Token: 0x060031A8 RID: 12712 RVA: 0x0005CE13 File Offset: 0x0005B013
		public CardPile(Path path = null)
		{
			this.Path = (path ?? Path.Root);
			this.PileType = new CardPileType(this.Path.GetNested(0U));
		}

		// Token: 0x14000219 RID: 537
		// (add) Token: 0x060031A9 RID: 12713 RVA: 0x0005CE44 File Offset: 0x0005B044
		// (remove) Token: 0x060031AA RID: 12714 RVA: 0x0005CE78 File Offset: 0x0005B078
		public static event EventHandler<FieldUpdateEventArgs<CardPileType, CardPile>> OnPileTypeUpdate;

		// Token: 0x1400021A RID: 538
		// (add) Token: 0x060031AB RID: 12715 RVA: 0x0005CEAC File Offset: 0x0005B0AC
		// (remove) Token: 0x060031AC RID: 12716 RVA: 0x0005CEE0 File Offset: 0x0005B0E0
		public static event EventHandler<FieldUpdateEventArgs<uint, CardPile>> OnPlayerIndexUpdate;

		// Token: 0x060031AD RID: 12717 RVA: 0x0005CF13 File Offset: 0x0005B113
		public static void ClearPileTypeUpdateHandlers()
		{
			CardPile.OnPileTypeUpdate = null;
		}

		// Token: 0x060031AE RID: 12718 RVA: 0x0005CF1B File Offset: 0x0005B11B
		public static void ClearPlayerIndexUpdateHandlers()
		{
			CardPile.OnPlayerIndexUpdate = null;
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x0005CF23 File Offset: 0x0005B123
		public static void ClearUpdateHandlers()
		{
			CardPile.OnPileTypeUpdate = null;
			CardPile.OnPlayerIndexUpdate = null;
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x0005CF31 File Offset: 0x0005B131
		public static CardPile Deserialize(IReader reader, Path path = null)
		{
			CardPile cardPile = new CardPile(path);
			cardPile.Replace(reader, false);
			return cardPile;
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x0005CF44 File Offset: 0x0005B144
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
			return new WireType?(WireType.Varint);
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x0005CF71 File Offset: 0x0005B171
		public IState GetNested(uint tag)
		{
			if (tag == 0U)
			{
				return this.PileType;
			}
			return null;
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x0005CF80 File Offset: 0x0005B180
		public void ReplaceAt(uint tag, WireType wireType, IReader reader, bool shouldNotify)
		{
			if (tag == 0U)
			{
				this.PileType = this.MaybeNotify<CardPileType>(0U, CardPileType.Deserialize(reader, this.Path.GetNested(0U)), this.PileType, CardPile.OnPileTypeUpdate, shouldNotify);
				return;
			}
			if (tag != 1U)
			{
				reader.SkipField(wireType);
				return;
			}
			this.PlayerIndex = this.MaybeNotify<uint>(1U, reader.ReadUInt32(), this.PlayerIndex, CardPile.OnPlayerIndexUpdate, shouldNotify);
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPush(IReader reader)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayListPop()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x000073D5 File Offset: 0x000055D5
		public void ReplayMapRemove(uint key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x0005CFEC File Offset: 0x0005B1EC
		private TValue MaybeNotify<TValue>(uint tag, TValue newValue, TValue oldValue, EventHandler<FieldUpdateEventArgs<TValue, CardPile>> handler, bool shouldNotify)
		{
			if (shouldNotify)
			{
				FieldUpdateEventArgs<TValue, CardPile> e = new FieldUpdateEventArgs<TValue, CardPile>(tag, newValue, oldValue, this);
				if (handler != null)
				{
					handler(this, e);
				}
			}
			return newValue;
		}
	}
}
