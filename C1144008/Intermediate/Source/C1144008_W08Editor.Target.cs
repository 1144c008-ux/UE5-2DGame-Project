using UnrealBuildTool;

public class C1144008_W08EditorTarget : TargetRules
{
	public C1144008_W08EditorTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Editor;
		ExtraModuleNames.Add("C1144008_W08");
	}
}
