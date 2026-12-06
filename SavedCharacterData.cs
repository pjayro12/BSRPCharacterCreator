using BSRPCharacterCreator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSRPCharacterCreator
{
    public class SavedCharacterData
    {
        public int DataVersion { get; set; } = 2;
        public int RPIdentity { get; set; } = 0;
        public string Name { get; set; } = "";
        public uint CustomRoleID { get; set; } = 0;
        public sbyte RoleID { get; set; } = 0;
        public float ScaleX { get; set; } = 1;
        public float ScaleY { get; set; } = 1;
        public float ScaleZ { get; set; } = 1;
        public float PositionX { get; set; } = 0;
        public float PositionY { get; set; } = 0;
        public float PositionZ { get; set; } = 0;
        public byte RPKnowledge { get; set; } = 0;
        public int RPClearance { get; set; } = 0;
        public float HP { get; set; } = 100;
        public float MaxHP { get; set; } = 100;
        public float  BloodAmount { get; set; } = 100;
        public float BleedAmount { get; set; } = 0;
        public float PainAmount { get; set; } = 0;
        public float NauseaAmount { get; set; } = 0;
        public float NumbnessAmount { get; set; } = 0;
        public float ThirstAmount { get; set; } = 100;
        public float HungerAmount { get; set; } = 100;
        public float DamageModifier { get; set; } = 1;
        public float HealingModifier { get; set; } = 1;
        public List<Injury> Injuries { get; set; } = new List<Injury>();
        public List<SerializableItem> Items { get; set; } = new List<SerializableItem>();
        public List<SerializableAmmo> Ammo { get; set; } = new List<SerializableAmmo>();
        public List<SerializableCustomKeycard> Keycards { get; set; } = new List<SerializableCustomKeycard>();
        public List<SerializableEffect > Effects { get; set; } = new List<SerializableEffect>();
    }
}