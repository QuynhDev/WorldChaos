using System;

/// <summary>
/// Logic thao tác chuột kiểu Minecraft trên "chồng đang cầm ở con trỏ" (cursor stack).
/// Hoàn toàn tách khỏi UI: chỉ làm việc với <see cref="IItemContainer"/> nên test được và
/// dùng lại cho mọi loại container. UI chỉ việc gọi <see cref="LeftClick"/> / <see cref="RightClick"/>
/// và vẽ lại theo <see cref="Held"/>.
///
/// Quy tắc:
/// - Chuột trái: cầm/đặt CẢ chồng; gộp nếu cùng loại; tráo đổi nếu khác loại.
/// - Chuột phải: nếu tay trống thì nhặt NỬA chồng; nếu đang cầm thì đặt XUỐNG 1 cái.
/// </summary>
public class SlotInteraction
{
    /// <summary>Chồng vật phẩm đang "dính" ở con trỏ chuột, hoặc <c>null</c> nếu tay trống.</summary>
    public ItemStack Held { get; private set; }

    /// <summary>Bắn mỗi khi <see cref="Held"/> thay đổi để UI cập nhật hình dưới con trỏ.</summary>
    public event Action HeldChanged;

    public bool HasHeld => Held != null;

    private void SetHeld(ItemStack stack)
    {
        Held = (stack != null && stack.Count > 0) ? stack : null;
        HeldChanged?.Invoke();
    }

    /// <summary>Chuột trái vào một ô.</summary>
    public void LeftClick(IItemContainer container, int index)
    {
        if (container == null) return;
        ItemStack slot = container.GetSlot(index);

        // Tay trống: nhặt cả chồng lên.
        if (Held == null)
        {
            if (slot == null) return;
            container.SetSlot(index, null);
            SetHeld(slot);
            return;
        }

        // Đang cầm, ô trống: đặt hết xuống (nếu ô cho phép loại này).
        if (slot == null)
        {
            if (!container.CanAccept(index, Held.Item)) return;
            container.SetSlot(index, Held);
            SetHeld(null);
            return;
        }

        // Đang cầm, ô có đồ cùng loại: gộp tối đa vào ô.
        if (slot.CanStackWith(Held))
        {
            int moved = Math.Min(slot.SpaceLeft, Held.Count);
            slot.Count += moved;
            Held.Count -= moved;
            container.SetSlot(index, slot);
            SetHeld(Held.Count > 0 ? Held : null);
            return;
        }

        // Khác loại: tráo đổi (nếu ô nhận được loại đang cầm).
        if (!container.CanAccept(index, Held.Item)) return;
        ItemStack tmp = Held;
        SetHeld(slot);
        container.SetSlot(index, tmp);
    }

    /// <summary>Chuột phải vào một ô.</summary>
    public void RightClick(IItemContainer container, int index)
    {
        if (container == null) return;
        ItemStack slot = container.GetSlot(index);

        // Tay trống: nhặt nửa chồng (làm tròn lên), nửa còn lại ở nguyên ô.
        if (Held == null)
        {
            if (slot == null) return;
            int half = (slot.Count + 1) / 2;
            SetHeld(new ItemStack(slot.Item, half));
            slot.Count -= half;
            container.SetSlot(index, slot.Count > 0 ? slot : null);
            return;
        }

        // Đang cầm, ô trống: đặt xuống 1 cái.
        if (slot == null)
        {
            if (!container.CanAccept(index, Held.Item)) return;
            container.SetSlot(index, new ItemStack(Held.Item, 1));
            Held.Count -= 1;
            SetHeld(Held.Count > 0 ? Held : null);
            return;
        }

        // Đang cầm, ô cùng loại còn chỗ: nhả 1 cái.
        if (slot.CanStackWith(Held) && !slot.IsFull)
        {
            slot.Count += 1;
            Held.Count -= 1;
            container.SetSlot(index, slot);
            SetHeld(Held.Count > 0 ? Held : null);
            return;
        }

        // Khác loại: tráo đổi (giống chuột trái).
        if (!container.CanAccept(index, Held.Item)) return;
        ItemStack tmp = Held;
        SetHeld(slot);
        container.SetSlot(index, tmp);
    }

    /// <summary>
    /// Nhấp đúp chuột trái: GOM mọi chồng cùng loại với thứ đang cầm trong <paramref name="container"/>
    /// vào chồng đang cầm, cho tới khi đầy hoặc hết đồ cùng loại. Giống Minecraft:
    /// hút từ các chồng CHƯA ĐẦY trước (để không phá vỡ chồng đầy khi không cần), rồi mới tới chồng đầy.
    /// Không làm gì nếu tay trống, đồ không stack được (max = 1), hoặc chồng đã đầy.
    /// </summary>
    public void CollectMatching(IItemContainer container)
    {
        if (container == null || Held == null) return;
        if (Held.MaxStackSize <= 1 || Held.IsFull) return;

        // pass 0: chỉ hút chồng chưa đầy; pass 1: hút cả chồng đầy nếu vẫn còn thiếu.
        for (int pass = 0; pass < 2 && !Held.IsFull; pass++)
        {
            bool takeFullStacks = pass == 1;
            for (int i = 0; i < container.SlotCount && !Held.IsFull; i++)
            {
                ItemStack s = container.GetSlot(i);
                if (s == null || s.Item != Held.Item) continue;

                bool slotIsFull = s.Count >= s.MaxStackSize;
                if (takeFullStacks != slotIsFull) continue;

                int take = System.Math.Min(Held.SpaceLeft, s.Count);
                if (take <= 0) continue;

                Held.Count += take;
                s.Count -= take;
                container.SetSlot(i, s.Count > 0 ? s : null);
            }
        }

        SetHeld(Held);
    }

    /// <summary>
    /// Trả chồng đang cầm về container (khi đóng cửa sổ tồn kho để tránh mất đồ).
    /// Phần không nhét được vẫn giữ ở tay.
    /// </summary>
    public void ReturnHeldTo(ItemContainer container)
    {
        if (Held == null || container == null) return;
        int leftover = container.AddItem(Held.Item, Held.Count);
        Held.Count = leftover;
        SetHeld(Held.Count > 0 ? Held : null);
    }
}
