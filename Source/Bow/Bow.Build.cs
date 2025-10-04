// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Bow : ModuleRules
{
	public Bow(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Bow",
			"Bow/Variant_Platforming",
			"Bow/Variant_Platforming/Animation",
			"Bow/Variant_Combat",
			"Bow/Variant_Combat/AI",
			"Bow/Variant_Combat/Animation",
			"Bow/Variant_Combat/Gameplay",
			"Bow/Variant_Combat/Interfaces",
			"Bow/Variant_Combat/UI",
			"Bow/Variant_SideScrolling",
			"Bow/Variant_SideScrolling/AI",
			"Bow/Variant_SideScrolling/Gameplay",
			"Bow/Variant_SideScrolling/Interfaces",
			"Bow/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
