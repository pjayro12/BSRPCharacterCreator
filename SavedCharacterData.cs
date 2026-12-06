using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSRPCharacterCreator
{
    public class SavedCharacterData
    {
        public int DataVersion = 1;
        public int RPIdentity = 0;
        public string Name = "";
        public uint CustomRoleID = 0;
        public sbyte RoleID = 0;

        public float ScaleX = 1;
        public float ScaleY = 1;
        public float ScaleZ = 1;

        public float PositionX = 0;
        public float PositionY = 0;
        public float PositionZ = 0;

        public byte RPKnowledge = 0;
        public int RPClearance = 0;

        public float HP = 100;
        public float MaxHP = 100;

        public float BloodAmount = 100;
        public float BleedAmount = 0;
        public float PainAmount = 0;
        public float NauseaAmount = 0;
        public float NumbnessAmount = 0;

        public float ThirstAmount = 100;
        public float HungerAmount = 100;

        public float DamageModifier = 1;
        public float HealingModifier = 1;

        public List<Injury> Injuries = new List<Injury>();
        public List<SerializableItem> Items = new List<SerializableItem>();
        public List<SerializableAmmo> Ammo = new List<SerializableAmmo>();
        public List<SerializableCustomKeycard> Keycards = new List<SerializableCustomKeycard>();
        public List<SerializableEffect> Effects = new List<SerializableEffect>();

    }
}
