using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using UnityEngine;

namespace ResourceLocator
{
    /// <summary>
    /// The settings for this mod.
    /// </summary>
    [FileLocation("ModsSettings/" + nameof(ResourceLocator) + "/" + nameof(ResourceLocator))]
    [SettingsUIGroupOrder(GroupInclude, GroupAbout)]
    [SettingsUIShowGroupName(GroupInclude, GroupAbout)]
    public class ModSettings : ModSetting
    {
        // Group constants.
        public const string GroupInclude = "Include";
        public const string GroupAbout   = "About";
        
        // Whether or not settings are loaded.
        private bool _loaded;
        public void Loaded()
        {
            _loaded = true;
        }

        // Constructor.
        public ModSettings(IMod mod) : base(mod)
        {
            Mod.log.Info($"{nameof(ModSettings)}.{nameof(ModSettings)}");

            SetDefaults();
        }

        /// <summary>
        /// Set a default value for every setting that has a value that can change.
        /// </summary>
        public override void SetDefaults()
        {
            // It is important to set a default for every value.
            IncludeRecyclingCenter   = false;
            IncludeCoalPowerPlant    = false;
            IncludeGasPowerPlant     = false;
            IncludeMedicalFacility   = false;
            IncludeEmeregencyShelter = false;
            IncludeCargoStation      = false;

            DisplayOption = DisplayOption.Requires;

            DataOption = DataOption.Latest;

            ColorOption = ColorOption.Multiple;

            OneColorR = 1f;
            OneColorG = 0f;
            OneColorB = 0f;
        }

        // Normally, settings are saved only when the game exits normally.
        // If the game crashes, then changed settings are not saved.
        // To prevent this, every setting has a set accessor that saves all settings when the setting is changed.

        // General description for special case buildings.
        [SettingsUISection(GroupInclude)]
        [SettingsUIMultilineText]
        public string IncludeGeneralDescription => Translation.Get(UITranslationKey.SettingIncludeGeneralDescription);

        // Include special case buildings.
        private bool _includeRecyclingCenter;
        private bool _includeCoalPowerPlant;
        private bool _includeGasPowerPlant;
        private bool _includeMedicalFacility;
        private bool _includeEmeregencyShelter;
        private bool _includeCargoStation;
        [SettingsUISection(GroupInclude)] public bool IncludeRecyclingCenter   { get => _includeRecyclingCenter;   set { _includeRecyclingCenter   = value; Save(); } }
        [SettingsUISection(GroupInclude)] public bool IncludeCoalPowerPlant    { get => _includeCoalPowerPlant;    set { _includeCoalPowerPlant    = value; Save(); } }
        [SettingsUISection(GroupInclude)] public bool IncludeGasPowerPlant     { get => _includeGasPowerPlant;     set { _includeGasPowerPlant     = value; Save(); } }
        [SettingsUISection(GroupInclude)] public bool IncludeMedicalFacility   { get => _includeMedicalFacility;   set { _includeMedicalFacility   = value; Save(); } }
        [SettingsUISection(GroupInclude)] public bool IncludeEmeregencyShelter { get => _includeEmeregencyShelter; set { _includeEmeregencyShelter = value; Save(); } }
        [SettingsUISection(GroupInclude)] public bool IncludeCargoStation      { get => _includeCargoStation;      set { _includeCargoStation      = value; Save(); } }

        // Display mod version in settings.
        [SettingsUISection(GroupAbout)]
        public string ModVersion => ModAssemblyInfo.Version;


        // Hidden setting for display option.
        private DisplayOption _displayOption;
        [SettingsUIHidden] public DisplayOption DisplayOption { get => _displayOption; set { _displayOption = value; Save(); } }

        // Hidden setting for data option.
        private DataOption _dataOption;
        [SettingsUIHidden] public DataOption DataOption { get => _dataOption; set { _dataOption = value; Save(); } }

        // Hidden setting for color option.
        private ColorOption _colorOption;
        [SettingsUIHidden] public ColorOption ColorOption { get => _colorOption; set { _colorOption = value; Save(); } }

        // Hidden settings for the one color.
        private float _oneColorR;
        private float _oneColorG;
        private float _oneColorB;
        [SettingsUIHidden] public float OneColorR { get => _oneColorR; set { _oneColorR = value; Save(); } }
        [SettingsUIHidden] public float OneColorG { get => _oneColorG; set { _oneColorG = value; Save(); } }
        [SettingsUIHidden] public float OneColorB { get => _oneColorB; set { _oneColorB = value; Save(); } }
        public Color OneColor => new(OneColorR, OneColorG, OneColorB, 1f);

        /// <summary>
        /// Save settings.
        /// </summary>
        private void Save()
        {
            // Settings must be loaded.
            // This prevents saving while settings are being initialized.
            if (_loaded)
            {
                // For unknown reasons, calling ApplyAndSave here does not immediately write settings to the file for this mod.
                // So save settings for the game and all mods.
                // Unfortunately, this causes a very brief pause in the game.
                AssetDatabase.global.SaveSettings();
            }
        }
    }
}
