using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Localization;

namespace StopGarrisonDonation
{
    public class MyModSettings : AttributeGlobalSettings<MyModSettings>
    {
        private bool _disableGlobally = false;
        private bool _protectPlayerOnly = false;
        private bool _onlyForPlayerClan = true;

        public override string Id => "StopGarrisonDonation_settings";
        public override string DisplayName => new TextObject("{=SGD_Menu_Name}Stop Garrison Donation Settings").ToString();
        public override string FolderName => "StopGarrisonDonation";
        public override string FormatType => "xml"; 

 
        [SettingPropertyBool("{=SGD_Prop_DisableGlobally}Disable Globally", Order = 0, RequireRestart = false, HintText = "{=SGD_Hint_DisableGlobally}Activating this will globally block garrison donation behavior for all AI lords.")]
        [SettingPropertyGroup("{=SGD_Group_Defense}Defense Control Options")]
        public bool DisableGlobally
        {
            get => _disableGlobally;
            set
            {
                if (_disableGlobally != value)
                {
                    _disableGlobally = value;
                    OnPropertyChanged();
                }
            }
        }

        [SettingPropertyBool("{=SGD_Prop_ProtectPlayerOnly}Protect Player Fiefs Only", Order = 1, RequireRestart = false, HintText = "{=SGD_Hint_ProtectPlayerOnly}Activating this will only block donations when the settlement belongs to the player's clan.")]
        [SettingPropertyGroup("{=SGD_Group_Defense}Defense Control Options")]
        public bool ProtectPlayerOnly
        {
            get => _protectPlayerOnly;
            set
            {
                if (_protectPlayerOnly != value)
                {
                    _protectPlayerOnly = value;
                    OnPropertyChanged();
                }
            }
        }

        [SettingPropertyBool("{=SGD_Prop_OnlyForPlayerClan}Restrict Player Clan Only", Order = 2, RequireRestart = false, HintText = "{=SGD_Hint_OnlyForPlayerClan}Activating this will only block garrison donations from NPC parties belonging to the player's clan.")]
        [SettingPropertyGroup("{=SGD_Group_Defense}Defense Control Options")]
        public bool OnlyForPlayerClan
        {
            get => _onlyForPlayerClan;
            set
            {
                if (_onlyForPlayerClan != value)
                {
                    _onlyForPlayerClan = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
