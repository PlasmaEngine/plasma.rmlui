using PlasmaBuild.Core.Configuration;
using PlasmaBuild.Core.Rules;

/// FreeType 2.13.3 compiled from source and folded into the plugin, for the platforms the SDK has no prebuilt FreeType
/// library for (Android).
public class FreetypeModule : ModuleRules
{
    public FreetypeModule(BuildContext context) : base(context)
    {
        Type = ModuleType.ThirdParty;
        SourceDirectory = "ThirdParty/RmlUi/Dependencies/freetype_plasmabuild";
        ExportsSymbols = false;

        PublicIncludePaths.Add("../freetype/include");
        PrivateDefinitions.Add("FT2_BUILD_LIBRARY");

        if (context.Platform == TargetPlatform.Android)
        {
            PlasmaPackageSdk.ConfigureAndroid(this, context);
        }

        CStandard = CStandard.C17;
        UseUnityBuild = false;
        WarningLevel = WarningLevel.Off;
        TreatWarningsAsErrors = false;
    }
}
