using System;
using System.Collections.Generic;
using GTA;
using Vector3 = GTA.Math.Vector3;
using Game = GTA.Game;
using GTA.Native;
using GTA.Math;
using System.Globalization;
using System.Xml.Linq;
using System.Linq;
using System.IO;
using System.Reflection;

namespace PoliceTeleport
{
    public class TeleportMarker : Script
    {
        private List<TeleportPoint> teleportPoints = new List<TeleportPoint>
            {
                //Vespucci
                new TeleportPoint(new Vector3(-1099.46f, -834.92f, 19.33f), new Vector3(-1061.40f, -810.20f, 11.63f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(-1036.46f, -851.80f, 5.05f), new Vector3(-1087.45f, -815.30f, 14.61f), "en cellule", TeleportColor.Red, 1),
            
                //Lamesa
                new TeleportPoint(new Vector3(834.32f, -1288.56f, 28.25f), new Vector3(844.88f, -1285.35f, 24.32f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(838.24f, -1258.76f, 26.38f), new Vector3(839.53f, -1304.00f, 24.32f), "en cellule", TeleportColor.Red, 1),
            
                //Davis
                new TeleportPoint(new Vector3(371.45f, -1586.38f, 29.43f), new Vector3(371.43f, -1597.75f, 33.30f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(379.15f, -1614.58f, 29.29f), new Vector3(365.82f, -1601.05f, 24.44f), "en cellule", TeleportColor.Red, 1),
                        
                //Vinewood
                new TeleportPoint(new Vector3(615.00f, 12.44f, 82.74f), new Vector3(597.57f, -14.66f, 82.74f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(638.90f, -27.20f, 80.54f), new Vector3(567.30f, 7.51f, 82.74f), "en cellule", TeleportColor.Red, 1),
                                    
                //Mission Row
                new TeleportPoint(new Vector3(440.37f, -982.14f, 30.69f), new Vector3(452.18f, -988.10f, 30.69f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(469.10f, -1022.95f, 28.20f), new Vector3(464.29f, -999.32f, 24.91f), "en cellule", TeleportColor.Red, 1),                                    
           
                //Sandy Shores
                new TeleportPoint(new Vector3(1828.87f, 3680.50f, 34.33f), new Vector3(1840.53f, 3679.13f, 38.93f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(1858.12f, 3684.98f, 34.33f), new Vector3(1843.75f, 3676.57f, 34.33f), "en cellule", TeleportColor.Red, 1),
                       
                //Paleto
                new TeleportPoint(new Vector3(-446.17f, 6012.67f, 32.29f), new Vector3(-440.59f, 6009.58f, 37.00f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(-457.74f, 5991.77f, 31.49f), new Vector3(-443.20f, 6009.58f, 27.60f), "en cellule", TeleportColor.Red, 1),                       
            
                //Rockford Hills
                new TeleportPoint(new Vector3(-565.54f, -128.58f, 38.44f), new Vector3(-558.49f, -115.75f, 42.25f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(-567.41f, -116.47f, 33.75f), new Vector3(-547.98f, -125.73f, 33.75f), "en cellule", TeleportColor.Red, 1),

                //Base militaire
                new TeleportPoint(new Vector3(-2344.66f, 3267.10f, 32.81f), new Vector3(-2351.58f, 3259.61f, 32.81f), "au vestiaire", TeleportColor.Blue, 3),
                new TeleportPoint(new Vector3(-2338.37f, 3246.59f, 33.06f), new Vector3(-2346.37f, 3206.71f, 29.22f), "en cellule", TeleportColor.Red, 1),

            };

        private float markerRadius = 1.5f;
        private bool isPlayerInMarker;

        public TeleportMarker()
        {
            Tick += OnTick;
        }

        private void OnTick(object sender, EventArgs e)
        {
            isPlayerInMarker = false;

            foreach (var point in teleportPoints)
            {
                Function.Call(Hash.DRAW_MARKER, 1, point.MarkerLocation.X, point.MarkerLocation.Y, point.MarkerLocation.Z - 1.0f,
                              0, 0, 0, 0, 0, 0, 1.5f, 1.5f, 1.0f, point.MarkerColor.R, point.MarkerColor.G, point.MarkerColor.B, 100, false, true, 2, false, null, null, false);

                if (point.BlipHandle == 0)
                {
                    point.BlipHandle = Function.Call<int>(Hash.ADD_BLIP_FOR_COORD, point.MarkerLocation.X, point.MarkerLocation.Y, point.MarkerLocation.Z);
                    if (point.BlipHandle != 0)
                    {
                        Function.Call(Hash.SET_BLIP_SPRITE, point.BlipHandle, 60);
                        Function.Call(Hash.SET_BLIP_COLOUR, point.BlipHandle, point.BlipColor);
                        Function.Call(Hash.SET_BLIP_DISPLAY, point.BlipHandle, 2);
                    }
                }

                if (Game.Player.Character.Position.DistanceTo(point.MarkerLocation) < markerRadius)
                {
                    isPlayerInMarker = true;

                    if (Game.IsControlJustPressed(2, GTA.Control.Context))
                    {
                        ClearSubtitle();
                        TeleportPlayer(point);
                    }
                    else
                    {
                        ShowSubtitle($"PoliceTeleport: Appuyer sur E pour aller {point.Name}.");
                    }
                }
            }
        }

        private void ShowSubtitle(string message)
        {
            UI.ShowSubtitle(message, 1000);
        }

        private void ClearSubtitle()
        {
            UI.ShowSubtitle("");
        }

        private void TeleportPlayer(TeleportPoint point)
        {
            Game.Player.Character.Position = point.TeleportLocation;
            UI.ShowSubtitle("Bienvenue Officier", 5000);
        }

        private class TeleportPoint
        {
            public Vector3 MarkerLocation { get; }
            public Vector3 TeleportLocation { get; }
            public string Name { get; }
            public TeleportColor MarkerColor { get; }
            public int BlipColor { get; }
            public int BlipHandle { get; set; }

            public TeleportPoint(Vector3 markerLocation, Vector3 teleportLocation, string name, TeleportColor markerColor, int blipColor)
            {
                MarkerLocation = markerLocation;
                TeleportLocation = teleportLocation;
                Name = name;
                MarkerColor = markerColor;
                BlipColor = blipColor;
                BlipHandle = 0;
            }
        }
    }

    public class TeleportColor
    {
        public int R { get; }
        public int G { get; }
        public int B { get; }

        public static TeleportColor Blue = new TeleportColor(0, 0, 255);
        public static TeleportColor Green = new TeleportColor(0, 255, 0);
        public static TeleportColor Red = new TeleportColor(255, 0, 0);
        public static TeleportColor Yellow = new TeleportColor(255, 255, 0);

        public TeleportColor(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }
    }
}

namespace SpawnPD
{
    public class SpawnPD : Script
    {
        private const float MINIMUM_DISTANCE = 200f;
        private const int LOAD_TIMEOUT = 500;
        private const int RESPAWN_DELAY_MINUTES = 10; // Délai de réapparition de 10 minutes
        private readonly List<PedConfig> pedConfigs = new List<PedConfig>();
        private readonly Dictionary<int, PedState> spawnedPeds = new Dictionary<int, PedState>();

        public SpawnPD()
        {
            Tick += OnTick;
            LoadPedsFromXML("scripts\\peds.xml");
            UI.ShowSubtitle("SpawnPD est prêt !");
        }

        private void OnTick(object sender, EventArgs e)
        {
            Vector3 playerPosition = Game.Player.Character.Position;
            ManageExistingPeds(playerPosition);
            SpawnNewPeds(playerPosition);
            CheckPedsUnderAttack();
        }

        private void CheckPedsUnderAttack()
        {
            foreach (var pedState in spawnedPeds.Values.ToList())
            {
                if (!IsValidPedState(pedState)) continue;

                var ped = pedState.Ped;
                if (Function.Call<bool>(Hash.HAS_ENTITY_BEEN_DAMAGED_BY_ANY_PED, ped.Handle) ||
                    ped.HasBeenDamagedBy(Game.Player.Character))
                {
                    HandlePedUnderAttack(pedState);
                    Function.Call(Hash.CLEAR_ENTITY_LAST_DAMAGE_ENTITY, ped.Handle);
                }
            }
        }

        private void HandlePedUnderAttack(PedState pedState)
        {
            if (!pedState.IsInCombat)
            {
                Function.Call(Hash.CLEAR_PED_TASKS_IMMEDIATELY, pedState.Ped.Handle);

                foreach (var prop in pedState.Props.ToList())
                {
                    if (prop != null && prop.Exists())
                    {
                        SafelyDeleteProp(prop);
                    }
                }
                pedState.Props.Clear();

                pedState.IsInCombat = true;

                if (pedState.Ped.Model.Hash == Function.Call<int>(Hash.GET_HASH_KEY, "mp_m_freemode_01"))
                {
                    pedState.Ped.Weapons.Give(WeaponHash.Pistol, 50, true, true);
                }

                Ped attacker = null;
                if (pedState.Ped.HasBeenDamagedBy(Game.Player.Character))
                {
                    attacker = Game.Player.Character;
                }
                else
                {
                    var nearbyPeds = World.GetNearbyPeds(pedState.Ped.Position, 20f);
                    attacker = nearbyPeds.FirstOrDefault(p =>
                        p != null &&
                        p.Exists() &&
                        pedState.Ped.HasBeenDamagedBy(p));
                }

                if (attacker != null)
                {
                    Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, pedState.Ped.Handle, 46, true);
                    Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, pedState.Ped.Handle, 5, true);
                    Function.Call(Hash.SET_PED_COMBAT_MOVEMENT, pedState.Ped.Handle, 2);
                    Function.Call(Hash.TASK_COMBAT_PED, pedState.Ped.Handle, attacker.Handle, 0, 16);
                }
            }
        }

        private void ManageExistingPeds(Vector3 playerPosition)
        {
            var keysToRemove = new List<int>();

            foreach (var entry in spawnedPeds)
            {
                var pedState = entry.Value;

                // Si le PNJ n'existe plus ou est mort
                if (!pedState.IsValid)
                {
                    // Si c'est la première fois qu'on détecte sa mort
                    if (pedState.LastDeathTime == null && pedState.Ped != null && pedState.Ped.IsDead)
                    {
                        pedState.LastDeathTime = DateTime.Now;
                    }

                    // Si le PNJ n'existe plus du tout ou est trop loin
                    if (pedState.Ped == null || !pedState.Ped.Exists() ||
                        Vector3.Distance(playerPosition, pedState.Ped.Position) > MINIMUM_DISTANCE)
                    {
                        CleanupPedState(pedState);
                        keysToRemove.Add(entry.Key);
                    }
                    continue;
                }

                float distanceToPlayer = Vector3.Distance(playerPosition, pedState.Ped.Position);
                if (distanceToPlayer > MINIMUM_DISTANCE)
                {
                    CleanupPedState(pedState);
                    keysToRemove.Add(entry.Key);
                }
            }

            foreach (var key in keysToRemove)
            {
                spawnedPeds.Remove(key);
            }
        }

        private bool IsValidPedState(PedState state)
        {
            return state != null && state.Ped != null && state.Ped.Exists() && !state.Ped.IsDead;
        }

        private void SpawnNewPeds(Vector3 playerPosition)
        {
            foreach (var pedConfig in pedConfigs)
            {
                if (ShouldSpawnPed(pedConfig, playerPosition))
                {
                    Ped ped = CreatePed(pedConfig);
                    if (ped != null && ped.Exists())
                    {
                        var pedState = new PedState(ped);
                        spawnedPeds[pedConfig.Id] = pedState;
                        SetupPed(ped, pedConfig, pedState);
                    }
                }
            }
        }

        private bool ShouldSpawnPed(PedConfig pedConfig, Vector3 playerPosition)
        {
            if (spawnedPeds.ContainsKey(pedConfig.Id))
            {
                var pedState = spawnedPeds[pedConfig.Id];

                // Si le PNJ est vivant, pas besoin de le réapparaître
                if (pedState.IsValid)
                    return false;

                // Si le PNJ est mort, vérifier le délai de réapparition
                if (pedState.LastDeathTime.HasValue)
                {
                    TimeSpan timeSinceDeath = DateTime.Now - pedState.LastDeathTime.Value;
                    if (timeSinceDeath.TotalMinutes < RESPAWN_DELAY_MINUTES)
                        return false;
                }
            }

            return Vector3.Distance(playerPosition, pedConfig.SpawnPosition) < MINIMUM_DISTANCE;
        }

        private Ped CreatePed(PedConfig pedConfig)
        {
            var model = new Model(pedConfig.ModelName);
            if (!LoadModel(model)) return null;

            var ped = World.CreatePed(model, pedConfig.SpawnPosition, pedConfig.Heading);
            model.MarkAsNoLongerNeeded();

            return ped;
        }

        private bool LoadModel(Model model)
        {
            model.Request(LOAD_TIMEOUT);
            int attempts = 0;
            while (!model.IsLoaded && attempts < 10)
            {
                Script.Wait(50);
                attempts++;
            }
            return model.IsLoaded;
        }

        private void SetupPed(Ped ped, PedConfig pedConfig, PedState pedState)
        {
            if (pedConfig.ModelName.Contains("mp_m_freemode_01"))
            {
                SetupFreemodePed(ped, pedConfig);
            }

            SetPedClothing(ped, pedConfig.ClothingComponents);
            SetPedProps(ped, pedConfig.Props);
            SetupPedBehavior(ped, pedConfig);
            SetupPedAnimation(ped, pedConfig, pedState);
        }

        private void SetupFreemodePed(Ped ped, PedConfig pedConfig)
        {
            var random = new Random();
            int headIndex = random.Next(0, 21);
            int hairStyle = random.Next(0, 5);
            int hairColor = 0;

            Function.Call(Hash.SET_PED_HEAD_BLEND_DATA, ped.Handle, headIndex, headIndex, 0,
                         headIndex, headIndex, 0, 0.5f, 0.5f, 0, false);
            Function.Call(Hash.SET_PED_COMPONENT_VARIATION, ped.Handle, 2, hairStyle, 0, 0);
            Function.Call(Hash._SET_PED_HAIR_COLOR, ped.Handle, hairColor, hairColor);
            Function.Call(Hash.SET_PED_COMPONENT_VARIATION, ped.Handle, 3,
                         int.Parse(pedConfig.Arms), 0, 0);
        }

        private void SetupPedBehavior(Ped ped, PedConfig pedConfig)
        {
            if (pedConfig.ModelName.Contains("mp_m_freemode_01"))
            {
                Function.Call(Hash.SET_PED_AS_COP, ped.Handle, true);
                Function.Call(Hash.SET_PED_COMBAT_ATTRIBUTES, ped.Handle, 5, true);
                Function.Call(Hash.SET_PED_COMBAT_MOVEMENT, ped.Handle, 2);
                Function.Call(Hash.SET_PED_COMBAT_ABILITY, ped.Handle, 2);
                Function.Call(Hash.SET_PED_COMBAT_RANGE, ped.Handle, 2);
                Function.Call(Hash.SET_PED_SEEING_RANGE, ped.Handle, 100.0f);
                Function.Call(Hash.SET_PED_HEARING_RANGE, ped.Handle, 100.0f);
            }
        }

        private void SetupPedAnimation(Ped ped, PedConfig pedConfig, PedState pedState)
        {
            if (pedConfig.AnimationName == "PROP_HUMAN_SEAT_CHAIR_UPRIGHT")
            {
                SetupSittingAnimation(ped, pedConfig);
            }
            else
            {
                SetupStandingAnimation(ped, pedConfig, pedState);
            }
        }

        private void SetupSittingAnimation(Ped ped, PedConfig pedConfig)
        {
            Vector3 sittingPosition = pedConfig.SpawnPosition + new Vector3(0, 0, 0.5f);
            ped.Position = sittingPosition;
            Script.Wait(200);
            Function.Call(Hash.TASK_START_SCENARIO_AT_POSITION,
                ped.Handle,
                pedConfig.AnimationName,
                sittingPosition.X,
                sittingPosition.Y,
                sittingPosition.Z,
                pedConfig.Heading,
                0,
                true,
                true);
        }

        private void SetupStandingAnimation(Ped ped, PedConfig pedConfig, PedState pedState)
        {
            string animDict = pedConfig.AnimationDict ?? "amb@world_human_stand_mobile@male@text@base";
            string animName = pedConfig.AnimationName ?? "base";

            if (LoadAnimationDictionary(animDict))
            {
                Function.Call(Hash.TASK_PLAY_ANIM, ped.Handle, animDict, animName,
                            8.0f, -8.0f, -1, 49, 0, false, false, false);
                CreateAndAttachProps(ped, pedConfig, pedState);
            }
        }

        private bool LoadAnimationDictionary(string animDict)
        {
            Function.Call(Hash.REQUEST_ANIM_DICT, animDict);
            int attempts = 0;
            while (!Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, animDict) && attempts < 10)
            {
                Script.Wait(50);
                attempts++;
            }
            return Function.Call<bool>(Hash.HAS_ANIM_DICT_LOADED, animDict);
        }

        private void CreateAndAttachProps(Ped ped, PedConfig pedConfig, PedState pedState)
        {
            var propInfo = GetPropInfo(pedConfig.AnimationDict);
            if (propInfo == null) return;

            if (HasPropAttached(ped, propInfo.ModelName)) return;

            var propModel = new Model(propInfo.ModelName);
            if (!LoadModel(propModel)) return;

            try
            {
                var prop = World.CreateProp(propModel,
                    ped.Position + new Vector3(0, 0, 0.5f), true, true);

                if (prop != null && prop.Exists())
                {
                    Function.Call(Hash.SET_ENTITY_AS_MISSION_ENTITY, prop.Handle, true, true);
                    prop.AttachTo(ped, ped.GetBoneIndex(propInfo.Bone),
                        propInfo.PositionOffset, propInfo.RotationOffset);
                    pedState.Props.Add(prop);
                }
            }
            catch (Exception ex)
            {
                UI.ShowSubtitle($"Erreur prop: {ex.Message}");
            }
            finally
            {
                propModel.MarkAsNoLongerNeeded();
            }
        }

        private PropInfo GetPropInfo(string animDict)
        {
            switch (animDict)
            {
                case "amb@world_human_aa_coffee@base":
                    return new PropInfo
                    {
                        ModelName = "p_ing_coffeecup_01",
                        PositionOffset = new Vector3(0.150f, 0.015f, -0.05f),
                        RotationOffset = new Vector3(150f, 90f, 90f),
                        Bone = Bone.SKEL_R_Hand
                    };
                case "amb@world_human_clipboard@male@base":
                    return new PropInfo
                    {
                        ModelName = "prop_fib_clipboard",
                        PositionOffset = new Vector3(0.200f, 0.135f, 0.060f),
                        RotationOffset = new Vector3(200f, 60f, 50f),
                        Bone = Bone.SKEL_L_Hand
                    };
                case "amb@world_human_smoking@male@male_a@base":
                    return new PropInfo
                    {
                        ModelName = "ng_proc_cigarette01a",
                        PositionOffset = new Vector3(0.16f, 0.02f, 0.01f),
                        RotationOffset = new Vector3(20f, 60f, 90f),
                        Bone = Bone.SKEL_R_Hand
                    };
                case "amb@world_human_stand_mobile@male@text@base":
                    return new PropInfo
                    {
                        ModelName = "prop_amb_phone",
                        PositionOffset = new Vector3(0.15f, 0.03f, -0.045f),
                        RotationOffset = new Vector3(150f, 100f, 38f),
                        Bone = Bone.SKEL_R_Hand
                    };
                case "amb@world_human_paparazzi@male@base":
                    return new PropInfo
                    {
                        ModelName = "prop_pap_camera_01",
                        PositionOffset = new Vector3(0.140f, -0.010f, -0.030f),
                        RotationOffset = new Vector3(-20f, 90f, 50f),
                        Bone = Bone.SKEL_R_Hand
                    };
                default:
                    return null;
            }
        }

        private bool HasPropAttached(Ped ped, string propModelName)
        {
            if (!spawnedPeds.ContainsKey(ped.Handle)) return false;

            var propModel = new Model(propModelName);
            return spawnedPeds[ped.Handle].Props.Any(p =>
                p != null && p.Exists() && p.Model.Hash == propModel.Hash);
        }

        private void CleanupPedState(PedState pedState)
        {
            if (pedState == null) return;

            foreach (var prop in pedState.Props.ToList())
            {
                if (prop != null && prop.Exists())
                {
                    SafelyDeleteProp(prop);
                }
            }
            pedState.Props.Clear();

            if (pedState.Ped != null && pedState.Ped.Exists())
            {
                SafelyDeletePed(pedState.Ped);
            }
        }

        private void SafelyDeleteProp(Prop prop)
        {
            try
            {
                Function.Call(Hash.SET_ENTITY_AS_MISSION_ENTITY, prop.Handle, true, true);
                prop.Detach();
                prop.MarkAsNoLongerNeeded();

                int attempts = 0;
                while (prop.Exists() && attempts < 5)
                {
                    prop.Delete();
                    Script.Wait(50);
                    attempts++;
                }
            }
            catch
            {
                // Ignore deletion errors
            }
        }

        private void SafelyDeletePed(Ped ped)
        {
            try
            {
                Function.Call(Hash.SET_ENTITY_AS_MISSION_ENTITY, ped.Handle, true, true);
                ped.MarkAsNoLongerNeeded();
                ped.Delete();
            }
            catch
            {
                // Ignore deletion errors
            }
        }

        private void LoadPedsFromXML(string xmlPath)
        {
            if (!File.Exists(xmlPath))
            {
                UI.ShowSubtitle("Fichier XML introuvable");
                return;
            }

            try
            {
                XElement xml = XElement.Load(xmlPath);
                foreach (XElement pedElement in xml.Elements("Ped"))
                {
                    pedConfigs.Add(ParsePedConfig(pedElement));
                }
            }
            catch (Exception ex)
            {
                UI.ShowSubtitle($"Erreur chargement XML: {ex.Message}");
            }
        }

        private PedConfig ParsePedConfig(XElement pedElement)
        {
            return new PedConfig
            {
                Id = (int)pedElement.Attribute("id"),
                ModelName = pedElement.Attribute("model").Value,
                SpawnPosition = new Vector3(
                    (float)pedElement.Element("Position").Element("X"),
                    (float)pedElement.Element("Position").Element("Y"),
                    (float)pedElement.Element("Position").Element("Z") - 1f
                ),
                Heading = (float)pedElement.Element("Heading"),
                Arms = pedElement.Attribute("Arms")?.Value ?? "0",
                AnimationDict = pedElement.Element("AnimationDict")?.Value,
                AnimationName = pedElement.Element("AnimationName")?.Value,
                ClothingComponents = ParseClothingComponents(pedElement),
                Props = ParseProps(pedElement)
            };
        }

        private Dictionary<string, Tuple<int, int>> ParseClothingComponents(XElement pedElement)
        {
            return new Dictionary<string, Tuple<int, int>>
            {
                { "comp_beard", Tuple.Create((int)pedElement.Attribute("comp_beard"), (int)pedElement.Attribute("tex_beard")) },
                { "comp_shirt", Tuple.Create((int)pedElement.Attribute("comp_shirt"), (int)pedElement.Attribute("tex_shirt")) },
                { "comp_pants", Tuple.Create((int)pedElement.Attribute("comp_pants"), (int)pedElement.Attribute("tex_pants")) },
                { "comp_hands", Tuple.Create((int)pedElement.Attribute("comp_hands"), (int)pedElement.Attribute("tex_hands")) },
                { "comp_shoes", Tuple.Create((int)pedElement.Attribute("comp_shoes"), (int)pedElement.Attribute("tex_shoes")) },
                { "comp_eyes", Tuple.Create((int)pedElement.Attribute("comp_eyes"), (int)pedElement.Attribute("tex_eyes")) },
                { "comp_accessories", Tuple.Create((int)pedElement.Attribute("comp_accessories"), (int)pedElement.Attribute("tex_accessories")) },
                { "comp_tasks", Tuple.Create((int)pedElement.Attribute("comp_tasks"), (int)pedElement.Attribute("tex_tasks")) },
                { "comp_decals", Tuple.Create((int)pedElement.Attribute("comp_decals"), (int)pedElement.Attribute("tex_decals")) },
                { "comp_shirtoverlay", Tuple.Create((int)pedElement.Attribute("comp_shirtoverlay"), (int)pedElement.Attribute("tex_shirtoverlay")) }
            };
        }

        private Dictionary<string, Tuple<int, int>> ParseProps(XElement pedElement)
        {
            return new Dictionary<string, Tuple<int, int>>
            {
                { "prop_hats", Tuple.Create((int)pedElement.Attribute("prop_hats"), (int)pedElement.Attribute("tex_hats")) },
                { "prop_glasses", Tuple.Create((int)pedElement.Attribute("prop_glasses"), (int)pedElement.Attribute("tex_glasses")) },
                { "prop_ears", Tuple.Create((int)pedElement.Attribute("prop_ears"), (int)pedElement.Attribute("tex_ears")) },
                { "prop_watches", Tuple.Create((int)pedElement.Attribute("prop_watches"), (int)pedElement.Attribute("tex_watches")) }
            };
        }

        private void SetPedClothing(Ped ped, Dictionary<string, Tuple<int, int>> components)
        {
            foreach (var component in components)
            {
                int slot = GetClothingSlot(component.Key);
                if (slot != -1)
                {
                    Function.Call(Hash.SET_PED_COMPONENT_VARIATION,
                        ped.Handle, slot, component.Value.Item1, component.Value.Item2, 0);
                }
            }
        }

        private void SetPedProps(Ped ped, Dictionary<string, Tuple<int, int>> props)
        {
            foreach (var prop in props)
            {
                int slot = GetPropSlot(prop.Key);
                if (slot != -1 && prop.Value.Item1 >= 0)
                {
                    Function.Call(Hash.SET_PED_PROP_INDEX,
                        ped.Handle, slot, prop.Value.Item1, prop.Value.Item2, true);
                }
            }
        }

        private int GetClothingSlot(string componentName)
        {
            var slots = new Dictionary<string, int>
            {
                { "comp_beard", 1 },
                { "comp_shirt", 11 },
                { "comp_pants", 4 },
                { "comp_hands", 5 },
                { "comp_shoes", 6 },
                { "comp_eyes", 7 },
                { "comp_accessories", 8 },
                { "comp_tasks", 9 },
                { "comp_decals", 10 },
                { "comp_shirtoverlay", 11 }
            };
            return slots.ContainsKey(componentName) ? slots[componentName] : -1;
        }

        private int GetPropSlot(string propName)
        {
            var slots = new Dictionary<string, int>
            {
                { "prop_hats", 0 },
                { "prop_glasses", 1 },
                { "prop_ears", 2 },
                { "prop_watches", 6 }
            };
            return slots.ContainsKey(propName) ? slots[propName] : -1;
        }
    }

    public class PedState
    {
        public Ped Ped { get; }
        public List<Prop> Props { get; }
        public bool IsValid => Ped != null && Ped.Exists() && !Ped.IsDead;
        public bool IsInCombat { get; set; }
        public DateTime? LastDeathTime { get; set; }

        public PedState(Ped ped)
        {
            Ped = ped;
            Props = new List<Prop>();
            IsInCombat = false;
            LastDeathTime = null;
        }
    }

    public class PedConfig
    {
        public int Id { get; set; }
        public string ModelName { get; set; }
        public Vector3 SpawnPosition { get; set; }
        public float Heading { get; set; }
        public Dictionary<string, Tuple<int, int>> ClothingComponents { get; set; }
        public Dictionary<string, Tuple<int, int>> Props { get; set; }
        public string Arms { get; set; }
        public string AnimationDict { get; set; }
        public string AnimationName { get; set; }
    }

    public class PropInfo
    {
        public string ModelName { get; set; }
        public Vector3 PositionOffset { get; set; }
        public Vector3 RotationOffset { get; set; }
        public Bone Bone { get; set; }
    }
}

namespace LockerRoomMarkers
{
    public class LockerRoomMarkers : Script
    {
        private List<MarkerPoint> markerPoints = new List<MarkerPoint>
        {
            // Vespucci .
            new MarkerPoint(new Vector3(-1052.05f, -804.50f, 11.63f), MarkerColor.Blue),

            // Lamesa .
            new MarkerPoint(new Vector3(846.74f, -1282.98f, 24.32f), MarkerColor.Blue),

            // Davis .
            new MarkerPoint(new Vector3(369.92f, -1599.98f, 33.30f), MarkerColor.Blue),

            // Vinewood .
            new MarkerPoint(new Vector3(591.84f, -16.74f, 82.74f), MarkerColor.Blue),

            // Sandy Shores .
            new MarkerPoint(new Vector3(1838.41f, 3678.07f, 38.93f), MarkerColor.Blue),

            // Paleto .
            new MarkerPoint(new Vector3(-438.20f, 6011.77f, 37.00f), MarkerColor.Blue),

            // Rockford Hills .
            new MarkerPoint(new Vector3(-561.72f, -116.98f, 42.25f), MarkerColor.Blue),

            // Base militaire.
            new MarkerPoint(new Vector3(-2354.73f, 3259.85f, 32.81f), MarkerColor.Blue),
        };

        public LockerRoomMarkers()
        {
            Tick += OnTick;
        }

        private void OnTick(object sender, EventArgs e)
        {
            foreach (var point in markerPoints)
            {
                Function.Call(Hash.DRAW_MARKER, 20, point.Position.X, point.Position.Y, point.Position.Z,
                              0, 0, 0, 0, 0, 0, 1.5f, 1.5f, 1.0f, point.MarkerColor.R, point.MarkerColor.G, point.MarkerColor.B, 100, false, true, 2, false, null, null, false);
            }
        }

        private class MarkerPoint
        {
            public Vector3 Position { get; }
            public MarkerColor MarkerColor { get; }

            public MarkerPoint(Vector3 position, MarkerColor markerColor)
            {
                Position = position;
                MarkerColor = markerColor;
            }
        }

        public class MarkerColor
        {
            public int R { get; }
            public int G { get; }
            public int B { get; }

            public static MarkerColor Blue = new MarkerColor(0, 0, 255);
            public static MarkerColor Green = new MarkerColor(0, 255, 0);
            public static MarkerColor Red = new MarkerColor(255, 0, 0);
            public static MarkerColor Yellow = new MarkerColor(255, 255, 0);

            public MarkerColor(int r, int g, int b)
            {
                R = r;
                G = g;
                B = b;
            }
        }
    }
}

namespace VehicleSpawner
{
    public class VehicleSpawner : Script
    {
        private string xmlFilePath = "scripts\\Vehicles.xml";
        private List<PendingVehicle> pendingVehicles = new List<PendingVehicle>();
        private List<Vehicle> activeVehicles = new List<Vehicle>();
        private List<PendingVehicle> removedVehicles = new List<PendingVehicle>();

        public VehicleSpawner()
        {
            Tick += OnTick;
            LoadVehiclesFromXML();
        }

        private void LoadVehiclesFromXML()
        {
            if (!File.Exists(xmlFilePath))
            {
                UI.ShowSubtitle("Fichier XML non trouvé : " + xmlFilePath);
                return;
            }

            XDocument xmlDoc = XDocument.Load(xmlFilePath);
            IEnumerable<XElement> vehicles = xmlDoc.Descendants("Vehicle");

            foreach (XElement vehicleElement in vehicles)
            {
                int id = int.Parse(vehicleElement.Element("Id").Value);
                string model = vehicleElement.Element("Model").Value;
                float posX = float.Parse(vehicleElement.Element("Position").Element("X").Value, CultureInfo.InvariantCulture);
                float posY = float.Parse(vehicleElement.Element("Position").Element("Y").Value, CultureInfo.InvariantCulture);
                float posZ = float.Parse(vehicleElement.Element("Position").Element("Z").Value, CultureInfo.InvariantCulture);
                float heading = float.Parse(vehicleElement.Element("Position").Element("Heading").Value, CultureInfo.InvariantCulture);

                Model vehicleModel = new Model(model);
                if (vehicleModel.IsValid && vehicleModel.IsInCdImage)
                {
                    vehicleModel.Request();
                    pendingVehicles.Add(new PendingVehicle(id, vehicleModel, new Vector3(posX, posY, posZ), heading));
                }
                else
                {
                    UI.ShowSubtitle("Modèle de véhicule invalide : " + model);
                }
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            Player player = Game.Player;
            Vector3 playerPosition = player.Character.Position;
            for (int i = activeVehicles.Count - 1; i >= 0; i--)
            {
                Vehicle activeVehicle = activeVehicles[i];
                if (!activeVehicle.Exists() || playerPosition.DistanceTo(activeVehicle.Position) > 500f)
                {
                    removedVehicles.Add(new PendingVehicle(activeVehicles[i].Handle, activeVehicle.Model, activeVehicle.Position, activeVehicle.Heading));
                    activeVehicle.Delete();
                    activeVehicles.RemoveAt(i);
                }
            }
            for (int i = pendingVehicles.Count - 1; i >= 0; i--)
            {
                PendingVehicle pendingVehicle = pendingVehicles[i];
                if (pendingVehicle.Model.IsLoaded)
                {
                    Vector3 spawnPosition = pendingVehicle.Position;
                    if (playerPosition.DistanceTo(spawnPosition) <= 500f)
                    {
                        Vehicle vehicle = World.CreateVehicle(pendingVehicle.Model, spawnPosition, pendingVehicle.Heading);
                        if (vehicle != null)
                        {
                            activeVehicles.Add(vehicle);
                        }
                        else
                        {
                            UI.ShowSubtitle("Échec de la création du véhicule : " + pendingVehicle.Model);
                        }

                        pendingVehicle.Model.MarkAsNoLongerNeeded();
                        pendingVehicles.RemoveAt(i);
                    }
                }
            }
            for (int i = removedVehicles.Count - 1; i >= 0; i--)
            {
                PendingVehicle removedVehicle = removedVehicles[i];
                if (playerPosition.DistanceTo(removedVehicle.Position) <= 500f)
                {
                    Vehicle vehicle = World.CreateVehicle(removedVehicle.Model, removedVehicle.Position, removedVehicle.Heading);
                    if (vehicle != null)
                    {
                        activeVehicles.Add(vehicle);
                        removedVehicles.RemoveAt(i);
                    }
                }
            }
        }

        private class PendingVehicle
        {
            public int Id { get; }
            public Model Model { get; }
            public Vector3 Position { get; }
            public float Heading { get; }

            public PendingVehicle(int id, Model model, Vector3 position, float heading)
            {
                Id = id;
                Model = model;
                Position = position;
                Heading = heading;
            }
        }
    }
}

namespace BlipPeage
{
    public class BlipPeage : Script
    {
        public BlipPeage()
        {
            LoadBlipPeage();
        }

        private void LoadBlipPeage()
        {
            CreateBlip(new Vector3(-2421.03f, -246.62f, 29.65f), 225, "Péages National 13");
            CreateBlip(new Vector3(1311.30f, 601.34f, 93.66f), 225, "Péages Autoroute 1");
            CreateBlip(new Vector3(2428.05f, -199.94f, 102.30f), 225, "Péages Autoroute 3");
        }

        private void CreateBlip(Vector3 position, int spriteID, string name)
        {
            Blip blip = World.CreateBlip(position);
            blip.Sprite = (BlipSprite)spriteID;
            blip.Name = name;
        }
    }
}