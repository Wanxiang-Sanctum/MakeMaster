return {
    Title = "[测试]制作大师",
    Author = "dai",
    Cover = "cover2.jpg",
    BackendPlugins = {
        "MakeMaster.dll",
    },
    DefaultSettings = {
        -- noTool
        {
            SettingType = "Toggle",
            Key = "noTool",
            DisplayName = "不消耗工具耐久",
            Description = "制作时不消耗工具耐久（只对太吾生效）",
            DefaultValue = true,
        },
        -- noMaterial
        {
            SettingType = "Toggle",
            Key = "noMaterial",
            DisplayName = "不消耗引子",
            Description = "制作时不消耗引子（只对太吾生效）",
            DefaultValue = true,
        },
        -- noResource
        {
            SettingType = "Toggle",
            Key = "noResource",
            DisplayName = "不消耗资源",
            Description = "制作时不消耗资源（只对太吾生效）",
            DefaultValue = true,
        },
        -- upgrade
        {
            SettingType = "Toggle",
            Key = "upgrade",
            DisplayName = "产出升级",
            Description = "即使没有成品升级的建筑，也能将产出的品级升一级（全局生效）",
            DefaultValue = true,
        },
    },
}
