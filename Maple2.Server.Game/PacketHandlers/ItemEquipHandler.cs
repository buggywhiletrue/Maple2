using Maple2.Model.Enum;
using Maple2.PacketLib.Tools;
using Maple2.Server.Core.Constants;
using Maple2.Server.Game.PacketHandlers.Field;
using Maple2.Server.Game.Session;

namespace Maple2.Server.Game.PacketHandlers;

public class ItemEquipHandler : FieldPacketHandler {
    public override RecvOp OpCode => RecvOp.ItemEquip;

    private enum Command : byte {
        Equip = 0,
        Unequip = 1,
        Equip2 = 2,
    }

    private enum EquipLayer : byte {
        Gear = 0,
        Outfit = 1,
        Codi = 2,
    }

    public override void Handle(GameSession session, IByteReader packet) {
        var command = packet.Read<Command>();
        switch (command) {
            case Command.Equip:
                HandleEquip(session, packet);
                return;
            case Command.Unequip:
                HandleUnequip(session, packet);
                return;
            case Command.Equip2:
                HandleEquip2(session, packet);
                return;
        }
    }

    private void HandleEquip(GameSession session, IByteReader packet) {
        long itemUid = packet.ReadLong();
        string equipSlotStr = packet.ReadUnicodeString();
        var layer = packet.Read<EquipLayer>();

        if (!Enum.TryParse(equipSlotStr, out EquipSlot equipSlot)) {
            return;
        }

        if (layer == EquipLayer.Codi) {
            session.Item.Equips.EquipCodi(itemUid, equipSlot);
            return;
        }

        if ((layer is EquipLayer.Gear or EquipLayer.Outfit) &&
            session.Item.Equips.Equip(itemUid, equipSlot, layer == EquipLayer.Outfit)) {
            session.Stats.Refresh();
        }
    }

    private void HandleUnequip(GameSession session, IByteReader packet) {
        long itemUid = packet.ReadLong();

        // Disconnect if this fails to avoid bad state.
        if (!session.Item.Equips.Unequip(itemUid)) {
            Logger.Fatal("Failed to unequip item: {Uid}", itemUid);
            session.Disconnect();
        }
    }

    private void HandleEquip2(GameSession session, IByteReader packet) {
        long itemUid = packet.ReadLong();
        string equipSlotStr = packet.ReadUnicodeString();
        if (Enum.TryParse(equipSlotStr, out EquipSlot slot)) {
            session.Item.Equips.EquipCodi(itemUid, slot);
        }
    }
}
