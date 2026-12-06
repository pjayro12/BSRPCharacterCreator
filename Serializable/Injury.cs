using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSRPCharacterCreator
{
    public class Injury
    {
        public Limb Limb = Limb.None;
        public LimbInjuryType Type = LimbInjuryType.None;
        public string Description = "";
        public string ObtainReason = "";
        public float TimeObtained = 0f;
        public float SerializableTimeUntilHealed = 0f;
        public bool Permanent = false;
    }
}
