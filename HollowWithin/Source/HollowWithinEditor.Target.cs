using UnrealBuildTool;
public class HollowWithinEditorTarget : TargetRules
{
    public HollowWithinEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.Latest;
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
        ExtraModuleNames.Add("HollowWithin");
    }
}
