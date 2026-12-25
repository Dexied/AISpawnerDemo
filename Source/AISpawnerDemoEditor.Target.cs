// Copyright (C) 2027 | Created by dexied | Dexied Games | Sultan Sultanov

using UnrealBuildTool;
using System.Collections.Generic;

public class AISpawnerDemoEditorTarget : TargetRules
{
	public AISpawnerDemoEditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.V8;
		IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_9;

		ExtraModuleNames.AddRange( new string[] { "AISpawnerDemo" } );
	}
}
