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
        public override string DisplayName => new TextObject("{=SGD_Menu_Name}禁止驻军捐赠").ToString();
        public override string FolderName => "StopGarrisonDonation";
        public override string FormatType => "xml"; 

 
        [SettingPropertyBool("{=SGD_Prop_DisableGlobally}全局禁用捐兵", Order = 0, RequireRestart = false, HintText = "{=SGD_Hint_DisableGlobally}激活此项将全局拦截所有 AI 领主的驻军捐赠行为。")]
        [SettingPropertyGroup("{=SGD_Group_Defense}防务控制选项")]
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

        [SettingPropertyBool("{=SGD_Prop_ProtectPlayerOnly}仅保护玩家封地", Order = 1, RequireRestart = false, HintText = "{=SGD_Hint_ProtectPlayerOnly}激活此项将仅拦截目标定居点所有者为玩家家族的驻军捐赠行为。")]
        [SettingPropertyGroup("{=SGD_Group_Defense}防务控制选项")]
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

        [SettingPropertyBool("{=SGD_Prop_OnlyForPlayerClan}仅限制玩家家族部队", Order = 2, RequireRestart = false, HintText = "{=SGD_Hint_OnlyForPlayerClan}激活此项将仅拦截隶属于玩家家族的 NPC 部队的驻军捐赠行为。")]
        [SettingPropertyGroup("{=SGD_Group_Defense}防务控制选项")]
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
