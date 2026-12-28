using UnrealBuildTool;

public class C1144008_W08ClientTarget : TargetRules
{
	public C1144008_W08ClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("C1144008_W08");
	}
}
