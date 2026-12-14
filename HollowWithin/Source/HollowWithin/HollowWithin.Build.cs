using UnrealBuildTool;
public class HollowWithin : ModuleRules
{
    public HollowWithin(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new[] { "Core", "CoreUObject", "Engine", "InputCore", "Json", "Slate", "SlateCore" });
    }
}
