using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace BSRPCharacterCreator
{
    public partial class BSRPCharacterCreator : Form
    {
        public static float maximumReccommendedScale = 1.4f;
        public static int maximumInjuries = 15;

        public static object[] allRoleTypes = new object[] {
            "ClassD",
            "Scientist",
            "FacilityGuard",
            "NtfSpecialist",
            "NtfPrivate",
            "NtfSergeant",
            "NtfCaptain",
            "ChaosConscript",
            "ChaosRifleman",
            "ChaosMarauder",
            "ChaosRepressor",
            "Scp173",
            "Scp106",
            "Scp049",
            "Scp079",
            "Scp096",
            "Scp0492",
            "Scp939",
            "Scp3114",
            "Tutorial",
            "Flamingo",
            "AlphaFlamingo",
            "ZombieFlamingo",
            "NtfFlamingo",
            "ChaosFlamingo"
        };

        public static object[] allEffects = new object[] {
            "Scp207",
            "AntiScp207",
            "Scp1853",
            "Scp1344",
        };

        public static object[] allCustomKeycardRoles = new object[] {
            "None",
            "Janitor",
            "SeniorJanitor",
            "ContainmentCleaner",
            "HazmatCleaner",
            "ElectricalEngineer",
            "DoorTechnician",
            "ElevatorEngineer",
            "ContainmentEngineer",
            "FacilityEngineer",
            "JuniorResearcher",
            "ScienceResearcher",
            "SeniorResearcher",
            "ResearchSupervisor",
            "ResearchManager",
            "ResearchOverseer",
            "SecurityTrainee",
            "SecurityAgent",
            "SecurityCadet",
            "SecurityLieutenant",
            "SecurityChief",
            "SecurityCommander",
            "MedicalIntern",
            "MedicalNurse",
            "MedicalDoctor",
            "MedicalSurgeon",
            "MedicalDirector",
            "CombatMedic",
            "ZoneManager",
            "SystemsManager",
            "FacilityManager",
            "Role05CouncilMember",
            "MTFEnsign",
            "MTFPrivate",
            "MTFSergeant",
            "MTFCaptain",
            "MTFGeneral",
            "MTFMedic",
        };

        public static object[] allCustomNonKeycardRoles = new object[] {
            "CIAlpha",
            "CIBeta",
            "CIConscript",
            "CIDelta",
            "CIMedic",
            "SerpentsHandLow",
            "SerpentsHandMedium",
            "SerpentsHandHigh",
            "SerpentsHandMedic",
            "SCP073",
            "SCP0762",
            "SCP966",
        };

        public static object[] allCustomRoles;

        public static object[] allItemTypes = new object[] {
            "None",
            "GunCOM15",
            "GunE11SR",
            "GunCrossvec",
            "GunFSP9",
            "GunLogicer",
            "GunCOM18",
            "GunCom45",
            "GunFRMG0",
            "GunA7",
            "GunRevolver",
            "GunAK",
            "GunShotgun",
            "MicroHID",
            "ParticleDisruptor",
            "Jailbird",
            "GrenadeHE",
            "GrenadeFlash",
            "SurfaceAccessPass",
            "KeycardChaosInsurgency",
            "Lantern",
            "Flashlight",
            "Radio",
            "Medkit",
            "Adrenaline",
            "Painkillers",
            "Coin",
            "ArmorLight",
            "ArmorCombat",
            "ArmorHeavy",
            "SCP2176",
            "SCP244a",
            "SCP244b",
            "SCP1853",
            "SCP500",
            "SCP207",
            "SCP018",
            "SCP268",
            "SCP1576",
            "SCP1344",
            "AntiSCP207",
            "SCP1509",
            "GunSCP127",
            "Snowball",
            "Coal",
            "SpecialCoal",
            "SCP1507Tape",
            "MarshmallowItem",
            "Scp021J"
        };

        public static object[] allCustomItems = new object[] {
            "None",
            "AdrenalineShot",
            "AmnesticPills",
            "Anesthesia",
            "AnticoagulationSyringe",
            "BandagePack",
            "BBGun",
            "Beverage",
            "BloodBag",
            "CoagulationSyringe",
            "CombatBandagePack",
            "Defibrillator",
            "FiveSeven",
            "Food",
            "GameDevice",
            "Goremakyr",
            "HeavyPainkillers",
            "MetalComponents",
            "MobilitySuit",
            "MorphineInjection",
            "MuscleStimulant",
            "Naloxone",
            "NVGs",
            "Painkillers",
            "RawNutrients",
            "SCP005",
            "SCP106Key",
            "SCP109",
            "SCP420J",
            "SCP458",
            "SCP714",
            "Screwdriver",
            "Snack",
            "SnubnoseRevolver",
            "Splint",
            "SurgeryKit",
            "TEC9",
            "Vitamins",
            "Wrench"
        };

        public static object[] allLimbs = new object[] {
            "None",
            "LeftFoot",
            "RightFoot",
            "LeftThigh",
            "LeftLeg",
            "RightThigh",
            "RightLeg",
            "Waist",
            "Spine",
            "Chest",
            "Head",
            "LeftForearm",
            "LeftArm",
            "RightForearm",
            "RightArm",
            "Hands",
            "RHand",
            "LHand",
            "Nose",
            "Tongue",
            "LEye",
            "REye",
            "Eyes",
            "Neck"
        };

        public static object[] allInjuryTypes = new object[] {
            "None",
            "Fractured",
            "Broken",
            "Shattered",
            "Destroyed",
            "Shot",
            "ShotButMultiple",
            "Scratch",
            "Cut",
            "Lacerated",
            "Bruised",
            "Missing",
            "Custom"
        };

        public static Dictionary<string, uint> customItemToID = new Dictionary<string, uint>()
        {
            { "None", 0 },
            { "AdrenalineShot", 1007 },
            { "AmnesticPills", 1023 },
            { "Anesthesia", 1025 },
            { "AnticoagulationSyringe", 1047 },
            { "BandagePack", 1003 },
            { "BBGun", 1042 },
            { "Beverage", 1002 },
            { "BloodBag", 1006 },
            { "CoagulationSyringe", 1046 },
            { "CombatBandagePack", 1033 },
            { "Defibrillator", 1004 },
            { "FiveSeven", 1038 },
            { "Food", 1000 },
            { "GameDevice", 1035 },
            { "Goremakyr", 1012 },
            { "HeavyPainkillers", 1028 },
            { "MetalComponents", 1050 },
            { "MobilitySuit", 1013 },
            { "MorphineInjection", 1008 },
            { "MuscleStimulant", 1048 },
            { "Naloxone", 1040 },
            { "NVGs", 1016 },
            { "Painkillers", 1005 },
            { "RawNutrients", 1034 },
            { "SCP005", 1026 },
            { "SCP106Key", 1021 },
            { "SCP109", 1024 },
            { "SCP420J", 1029 },
            { "SCP458", 1027 },
            { "SCP714", 1015 },
            { "Screwdriver", 1049 },
            { "Snack", 1001 },
            { "SnubnoseRevolver", 1037 },
            { "Splint", 1010 },
            { "SurgeryKit", 1022 },
            { "TEC9", 1039 },
            { "Vitamins", 1041 },
            { "Wrench", 1018 }
        };

        public static Dictionary<string, int> itemTypeToID = new Dictionary<string, int>()
        {
            { "", -1 },
            { "None", -1 },
            { "GunCOM15", 13 },
            { "GunE11SR", 20 },
            { "GunCrossvec", 21 },
            { "GunFSP9", 23 },
            { "GunLogicer", 24 },
            { "GunCOM18", 30 },
            { "GunCom45", 48 },
            { "GunFRMG0", 52 },
            { "GunA7", 53 },
            { "GunRevolver", 39 },
            { "GunAK", 40 },
            { "GunShotgun", 41 },
            { "MicroHID", 16 },
            { "ParticleDisruptor", 47 },
            { "Jailbird", 50 },
            { "GrenadeHE", 25 },
            { "GrenadeFlash", 26 },
            { "SurfaceAccessPass", 61 },
            { "KeycardChaosInsurgency", 30 },
            { "Lantern", 54 },
            { "Flashlight", 15 },
            { "Radio", 12 },
            { "Medkit", 14 },
            { "Adrenaline", 33 },
            { "Painkillers", 34 },
            { "Coin", 35 },
            { "ArmorLight", 36 },
            { "ArmorCombat", 37 },
            { "ArmorHeavy", 38 },
            { "SCP2176", 43 },
            { "SCP244a", 44 },
            { "SCP244b", 45 },
            { "SCP1853", 46 },
            { "SCP500", 17 },
            { "SCP207", 18 },
            { "SCP018", 31 },
            { "SCP268", 32 },
            { "SCP1576", 49 },
            { "SCP1344", 55 },
            { "AntiSCP207", 51 },
            { "SCP1509", 0 },
            { "GunSCP127", 62 },
            { "Snowball", 56 },
            { "Coal", 57 },
            { "SpecialCoal", 58 },
            { "SCP1507Tape", 59 },
            { "MarshmallowItem", 67 },
            { "Scp021J", 69 }
        };

        public static Dictionary<string, uint> customRoleToID = new Dictionary<string, uint>()
        {
            { "None", 0 },
            { "Janitor", 2000 },
            { "SeniorJanitor", 2102 },
            { "ContainmentCleaner", 2100 },
            { "HazmatCleaner", 2101 },
            { "ElectricalEngineer", 2092 },
            { "DoorTechnician", 2090 },
            { "ElevatorEngineer", 2091 },
            { "ContainmentEngineer", 2093 },
            { "FacilityEngineer", 2094 },
            { "JuniorResearcher", 2001 },
            { "ScienceResearcher", 2002 },
            { "SeniorResearcher", 2003 },
            { "ResearchSupervisor", 2004 },
            { "ResearchManager", 2005 },
            { "ResearchOverseer", 2006 },
            { "SecurityTrainee", 2020 },
            { "SecurityAgent", 2021 },
            { "SecurityCadet", 2022 },
            { "SecurityLieutenant",2023 },
            { "SecurityChief", 2024 },
            { "SecurityCommander", 2025 },
            { "MedicalIntern", 2010 },
            { "MedicalNurse", 2011 },
            { "MedicalDoctor", 2012 },
            { "MedicalSurgeon", 2013 },
            { "MedicalDirector", 2014 },
            { "CombatMedic", 2015 },
            { "ZoneManager", 2030 },
            { "SystemsManager", 2031 },
            { "FacilityManager", 2032 },
            { "Role05CouncilMember", 2033 },
            { "MTFEnsign", 2040 },
            { "MTFPrivate", 2041 },
            { "MTFSergeant", 2042 },
            { "MTFCaptain", 2043 },
            { "MTFGeneral", 2044 },
            { "MTFMedic", 2045 },
            { "CIAlpha", 2053 },
            { "CIBeta", 2052 },
            { "CIConscript", 2050 },
            { "CIDelta", 2054 },
            { "CIMedic", 2055 },
            { "SerpentsHandLow", 2110 },
            { "SerpentsHandMedium", 2111 },
            { "SerpentsHandHigh", 2112 },
            { "SerpentsHandMedic", 2113 },
            { "SCP073", 2072 },
            { "SCP0762", 2071 },
            { "SCP966", 2070 }
        };

        public static Dictionary<string, sbyte> roleTypeToID = new Dictionary<string, sbyte>()
        {
            { "ClassD", 1 },
            { "Scientist", 6 },
            { "FacilityGuard", 15 },
            { "NtfSpecialist", 4 },
            { "NtfPrivate", 13 },
            { "NtfSergeant", 11 },
            { "NtfCaptain", 12 },
            { "ChaosConscript", 8 },
            { "ChaosRifleman", 18 },
            { "ChaosMarauder", 19 },
            { "ChaosRepressor", 20 },
            { "Scp173", 0 },
            { "Scp106", 3 },
            { "Scp049", 5 },
            { "Scp079", 7 },
            { "Scp096", 9 },
            { "Scp0492", 10 },
            { "Scp939", 16 },
            { "Scp3114", 23 },
            { "Tutorial", 15 },
            { "Flamingo", 25 },
            { "AlphaFlamingo", 26 },
            { "ZombieFlamingo", 27 },
            { "NtfFlamingo", 28 },
            { "ChaosFlamingo", 29 }        
        };

        public static Dictionary<string, int> effectTypeToID = new Dictionary<string, int>()
        {
            { "Scp207", 19 },
            { "AntiScp207", 35 },
            { "Scp1853", 29 },
            { "Scp1344", 44 }
        };

        public List<System.Windows.Forms.ComboBox> allItemFields = new List<System.Windows.Forms.ComboBox>();
        public List<System.Windows.Forms.ComboBox> allCustomItemFields = new List<System.Windows.Forms.ComboBox>();
        public List<System.Windows.Forms.ComboBox> allCustomKeycardFields = new List<System.Windows.Forms.ComboBox>();

        public static List<InjuryPanel> allInjuryPanels = new List<InjuryPanel>();
        public static List<EffectPanel> allEffectPanels = new List<EffectPanel>();

        public InjuryPanel CreateNewInjury()
        {
            InjuryPanel newClonableInjuryPanel = new InjuryPanel();

            injuriesPanel.Controls.Add(newClonableInjuryPanel);

            allInjuryPanels.Add(newClonableInjuryPanel);

            return newClonableInjuryPanel;
        }

        public EffectPanel CreateNewEffect()
        {
            EffectPanel newClonableEffectPanel = new EffectPanel();

            effectsPanel.Controls.Add(newClonableEffectPanel);

            allEffectPanels.Add(newClonableEffectPanel);

            return newClonableEffectPanel;
        }

        public BSRPCharacterCreator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            allCustomRoles = allCustomKeycardRoles.Concat(allCustomNonKeycardRoles).ToArray();

            roleField.Items.AddRange(allRoleTypes);

            customRoleField.Items.AddRange(allCustomRoles);

            allItemFields.Add(item1Field);
            allItemFields.Add(item2Field);
            allItemFields.Add(item3Field);
            allItemFields.Add(item4Field);
            allItemFields.Add(item5Field);
            allItemFields.Add(item6Field);
            allItemFields.Add(item7Field);
            allItemFields.Add(item8Field);

            allCustomItemFields.Add(customItem1Field);
            allCustomItemFields.Add(customItem2Field);
            allCustomItemFields.Add(customItem3Field);
            allCustomItemFields.Add(customItem4Field);
            allCustomItemFields.Add(customItem5Field);
            allCustomItemFields.Add(customItem6Field);
            allCustomItemFields.Add(customItem7Field);
            allCustomItemFields.Add(customItem8Field);

            allCustomKeycardFields.Add(customKeycard1Field);
            allCustomKeycardFields.Add(customKeycard2Field);
            allCustomKeycardFields.Add(customKeycard3Field);
            allCustomKeycardFields.Add(customKeycard4Field);
            allCustomKeycardFields.Add(customKeycard5Field);
            allCustomKeycardFields.Add(customKeycard6Field);
            allCustomKeycardFields.Add(customKeycard7Field);
            allCustomKeycardFields.Add(customKeycard8Field);

            foreach (System.Windows.Forms.ComboBox itemBox in allItemFields)
            {
                itemBox.Items.AddRange(allItemTypes);
            }

            foreach (System.Windows.Forms.ComboBox itemBox in allCustomItemFields)
            {
                itemBox.Items.AddRange(allCustomItems);
            }

            foreach (System.Windows.Forms.ComboBox keycardBox in allCustomKeycardFields)
            {
                keycardBox.Items.AddRange(allCustomKeycardRoles);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (chooseExportDirectory.ShowDialog() == DialogResult.OK)
            {

                if (nameField.Text == string.Empty)
                {
                    responseText.Text = "ERROR: Name cannot be empty.";

                    return;
                }

                SavedCharacterData CharacterData = new SavedCharacterData();

                CharacterData.Name = nameField.Text;
                CharacterData.HP = (float)hpField.Value;
                CharacterData.MaxHP = (float)maxHPField.Value;
                CharacterData.RoleID = (sbyte)roleField.SelectedIndex;

                if (roleField.SelectedIndex > -1)
                {
                    CharacterData.RoleID = roleTypeToID[(string)roleField.Items[roleField.SelectedIndex]];
                }

                if (customRoleField.SelectedIndex > -1)
                {
                    CharacterData.CustomRoleID = customRoleToID[(string)customRoleField.Items[customRoleField.SelectedIndex]];
                }

                CharacterData.RPKnowledge = (byte)rpKnowledgeField.Value;
                CharacterData.RPClearance = (int)clearanceField.Value;
                CharacterData.ScaleX = (float)scaleXField.Value;
                CharacterData.ScaleY = (float)scaleYField.Value;
                CharacterData.ScaleZ = (float)scaleZField.Value;

                CharacterData.DamageModifier = (float)damageModifierField.Value;
                CharacterData.HealingModifier = (float)healingModifierField.Value;

                byte itemCount = 0;

                foreach (System.Windows.Forms.ComboBox itemBox in allItemFields)
                {
                    if (itemBox.SelectedIndex > 0)
                    {
                        CharacterData.Items.Add(new SerializableItem()
                        {
                            ItemType = itemTypeToID[(string)itemBox.Items[itemBox.SelectedIndex]],
                            CustomItemID = 0
                        });

                        itemCount++;
                    }
                }

                foreach (System.Windows.Forms.ComboBox customItemBox in allCustomItemFields)
                {
                    if (customItemBox.SelectedIndex > 0)
                    {
                        CharacterData.Items.Add(new SerializableItem()
                        {
                            ItemType = 0,
                            CustomItemID = customItemToID[(string)customItemBox.Items[customItemBox.SelectedIndex]]
                        });

                        itemCount++;
                    }
                }

                foreach (System.Windows.Forms.ComboBox customKeycardBox in allCustomKeycardFields)
                {
                    if (customKeycardBox.SelectedIndex > 0)
                    {
                        CharacterData.Keycards.Add(new SerializableCustomKeycard()
                        {
                            KeycardRoleID = customRoleToID[(string)customKeycardBox.Items[customKeycardBox.SelectedIndex]]
                        });

                        itemCount++;
                    }
                }

                if (ammo919Field.Value > 0)
                {
                    CharacterData.Ammo.Add(new SerializableAmmo()
                    {
                        AmmoType = 29,
                        AmmoCount = (ushort)ammo919Field.Value
                    });
                }

                if (ammo556Field.Value > 0)
                {
                    CharacterData.Ammo.Add(new SerializableAmmo()
                    {
                        AmmoType = 22,
                        AmmoCount = (ushort)ammo556Field.Value
                    });
                }

                if (ammo762Field.Value > 0)
                {
                    CharacterData.Ammo.Add(new SerializableAmmo()
                    {
                        AmmoType = 28,
                        AmmoCount = (ushort)ammo762Field.Value
                    });
                }

                if (ammo44CField.Value > 0)
                {
                    CharacterData.Ammo.Add(new SerializableAmmo()
                    {
                        AmmoType = 27,
                        AmmoCount = (ushort)ammo44CField.Value
                    });
                }

                if (ammo12GField.Value > 0)
                {
                    CharacterData.Ammo.Add(new SerializableAmmo()
                    {
                        AmmoType = 19,
                        AmmoCount = (ushort)ammo12GField.Value
                    });
                }

                bool injuriesGood = true;
                string whatsWrong = "";

                foreach (InjuryPanel panel in allInjuryPanels)
                {
                    Injury injury = new Injury();

                    if (!Enum.TryParse<Limb>(panel.Controls["limbTypeField"].Text, out Limb limb))
                    {
                        whatsWrong = "ERROR: An injury does not have a valid Limb or Type.";
                        injuriesGood = false;

                        break;
                    }

                    injury.Limb = limb;

                    if (!Enum.TryParse<LimbInjuryType>(panel.Controls["injuryTypeField"].Text, out LimbInjuryType injuryType))
                    {
                        whatsWrong = "ERROR: An injury does not have a valid Limb or Type.";
                        injuriesGood = false;

                        break;
                    }


                    injury.Type = injuryType;

                    injury.Description = panel.Controls["fpPOVText"].Text;
                    injury.ObtainReason = panel.Controls["tpPOVText"].Text;

                    CheckBox checkBox = panel.Controls["checkBox1"] as CheckBox;
                    injury.Permanent = checkBox.Checked;

                    if (injury.Type == LimbInjuryType.Custom)
                    {
                        if (injury.Description == string.Empty || injury.ObtainReason == string.Empty)
                        {
                            whatsWrong = "ERROR: An injury that is Custom does not have valid POV Texts.";
                            injuriesGood = false;

                            break;
                        }
                    }
                    else
                    {
                        if (injury.Limb == Limb.None || injury.Type == LimbInjuryType.None)
                        {
                            whatsWrong = "ERROR: An injury does not have a valid Limb or Type.";
                            injuriesGood = false;

                            break;
                        }
                    }

                    CharacterData.Injuries.Add(injury);
                }

                if (!injuriesGood)
                {
                    responseText.Text = whatsWrong;

                    return;
                }

                bool effectsGood = true;

                foreach (EffectPanel panel in allEffectPanels)
                {
                    SerializableEffect effect = new SerializableEffect();

                    effect.EffectType = effectTypeToID[panel.Controls["effectTypeField"].Text];
                    effect.EffectIntensity = (byte) (panel.Controls["effectIntensityField"] as NumericUpDown).Value;

                    if (effect.EffectType == 0)
                    {
                        whatsWrong = "ERROR: An effect has invalid values.";
                        effectsGood = false;

                        break;
                    }

                    CharacterData.Effects.Add(effect);
                }

                if (!effectsGood)
                {
                    responseText.Text = whatsWrong;

                    return;
                }

                if (itemCount > 8)
                {
                    responseText.Text = "ERROR: You cannot have more than 8 items.";

                    return;
                }

                JsonSerializerOptions options = new JsonSerializerOptions()
                {
                    WriteIndented = true
                };

                string serializedData = JsonSerializer.Serialize<SavedCharacterData>(CharacterData, options);

                File.WriteAllText(chooseExportDirectory.SelectedPath + "\\" + nameField.Text.Replace(" ", "_").Replace("/", "").Replace("\\", "") + ".json", serializedData);

                responseText.Text = "Response: Export successful.";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (allInjuryPanels.Count < maximumInjuries)
            {
                CreateNewInjury();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (InjuryPanel panel in allInjuryPanels)
            {
                panel.Dispose();
            }

            allInjuryPanels.Clear();
        }

        private void importButton_Click(object sender, EventArgs e)
        {
            if (importFileDialog.ShowDialog() == DialogResult.OK)
            {
                SavedCharacterData data;

                try
                {
                    data = JsonSerializer.Deserialize<SavedCharacterData>(File.ReadAllText(importFileDialog.FileName));
                } catch (Exception ex) {
                    responseText.Text = "PROGRAM ERROR: " + ex.Message;

                    return;
                }

                responseText.Text = "Response: Imported character data successfully.";


                nameField.Text = data.Name.Replace("_", " ");

                maxHPField.Value = (decimal) data.MaxHP;
                hpField.Value = (decimal) data.HP;

                scaleXField.Value = (decimal) data.ScaleX;
                scaleYField.Value = (decimal) data.ScaleY;
                scaleZField.Value = (decimal) data.ScaleZ;

                roleField.Text = roleTypeToID.Where(x => x.Value == data.RoleID).FirstOrDefault().Key;
                customRoleField.Text = customRoleToID.Where(x => x.Value == data.CustomRoleID).FirstOrDefault().Key;

                clearanceField.Value = data.RPClearance;
                rpKnowledgeField.Value = data.RPKnowledge;

                damageModifierField.Value = (decimal) data.DamageModifier;
                healingModifierField.Value = (decimal) data.HealingModifier;

                for (int i = 0; i <= 7; i++)
                {
                    if (i < data.Items.Where(x => x.CustomItemID == 0).Count())
                    {
                        allItemFields.ElementAt(i).Text = itemTypeToID.Where(x => x.Value == data.Items[i].ItemType).FirstOrDefault().Key;

                        continue;
                    }
                    
                    allItemFields.ElementAt(i).Text = "None";
                }

                for (int i = 0; i <= 7; i++)
                {
                    IEnumerable<SerializableItem> newList = data.Items.Where(x => x.CustomItemID > 0);
                    if (i < newList.Count())
                    {
                        SerializableItem item = newList.ElementAt(i);

                        allCustomItemFields.ElementAt(i).Text = customItemToID.Where(x => x.Value == item.CustomItemID).FirstOrDefault().Key;

                        continue;
                    }

                    allCustomItemFields.ElementAt(i).Text = "None";
                }

                for (int i = 0; i <= 7; i++)
                {
                    if (i < data.Keycards.Count())
                    {
                        allCustomKeycardFields.ElementAt(i).Text = customRoleToID.Where(x => x.Value == data.Keycards[i].KeycardRoleID).FirstOrDefault().Key;

                        continue;
                    }

                    allCustomKeycardFields.ElementAt(i).Text = "None";
                }

                ammo919Field.Value = 0;
                ammo556Field.Value = 0;
                ammo762Field.Value = 0;
                ammo44CField.Value = 0;
                ammo12GField.Value = 0;

                foreach (SerializableAmmo ammo in data.Ammo) {
                    switch (ammo.AmmoType)
                    {
                        case 29:
                            ammo919Field.Value = ammo.AmmoCount;

                            break;
                        case 22:
                            ammo556Field.Value = ammo.AmmoCount;

                            break;
                        case 28:
                            ammo762Field.Value = ammo.AmmoCount;

                            break;
                        case 27:
                            ammo44CField.Value = ammo.AmmoCount;

                            break;
                        case 19:
                            ammo12GField.Value = ammo.AmmoCount;

                            break;
                    }
                }

                foreach (InjuryPanel panel in allInjuryPanels)
                {
                    panel.Dispose();
                }

                allInjuryPanels.Clear();

                foreach (Injury injury in data.Injuries) {
                    InjuryPanel panel = CreateNewInjury();

                    panel.Controls["limbTypeField"].Text = injury.Limb.ToString();
                    panel.Controls["injuryTypeField"].Text = injury.Type.ToString();
                    panel.Controls["fpPOVText"].Text = injury.Description;
                    panel.Controls["tpPOVText"].Text = injury.ObtainReason;

                    CheckBox box = panel.Controls["checkBox1"] as CheckBox;
                    box.Checked = injury.Permanent;
                }

                allEffectPanels.Clear();

                foreach (SerializableEffect effect in data.Effects) {
                    EffectPanel panel = CreateNewEffect();

                    panel.Controls["effectTypeField"].Text = effectTypeToID.Where(x => x.Value == effect.EffectType).FirstOrDefault().Key;
                    panel.Controls["effectIntensityField"].Text = effect.EffectIntensity.ToString();
                }
            }
        }

        private void addEffectButton_Click(object sender, EventArgs e)
        {
            if (allEffectPanels.Count < maximumInjuries)
            {
                CreateNewEffect();
            }
        }

        private void clearEffectsButton_Click(object sender, EventArgs e)
        {
            foreach (EffectPanel panel in allEffectPanels)
            {
                panel.Dispose();
            }

            allEffectPanels.Clear();
        }
    }
}
