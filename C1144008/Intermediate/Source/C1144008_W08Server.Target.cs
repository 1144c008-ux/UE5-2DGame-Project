using UnrealBuildTool;

public class C1144008_W08ServerTarget : TargetRules
{
	public C1144008_W08ServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("C1144008_W08");
	}
}
