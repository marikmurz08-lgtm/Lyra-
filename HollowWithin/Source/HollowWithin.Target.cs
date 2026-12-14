using UnrealBuildTool;
public class HollowWithinTarget : TargetRules
{
    public HollowWithinTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.Latest;
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
        ExtraModuleNames.Add("HollowWithin");
    }
}
