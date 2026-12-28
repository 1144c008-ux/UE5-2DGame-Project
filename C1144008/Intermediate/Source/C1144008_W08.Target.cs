using UnrealBuildTool;

public class C1144008_W08Target : TargetRules
{
	public C1144008_W08Target(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("C1144008_W08");
	}
}
