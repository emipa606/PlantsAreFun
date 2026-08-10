# GitHub Copilot Instructions for "Plants Are Fun" Mod

## Mod Overview and Purpose

**Mod Name:** Plants Are Fun  
**Author:** Mlie  
**PackageId:** Mlie.PlantsAreFun  

**Description:**  
The "Plants Are Fun" mod introduces a unique recreation activity in the game RimWorld — "Talk to plants." This activity allows colonists (pawns) to interact with and care for colony plants while receiving recreation benefits. The mod emphasizes plant interaction by excluding activities related to hydroponic plants and trees, focusing instead on in-ground plants, particularly in arrangements resembling hedges or lines.

## Key Features and Systems

1. **Recreational Activity: "Talk to Plants"**  
   - Pawns can enjoy a leisure activity that involves interacting with plants.
   - Universally accessible; no skill prerequisite for participation.

2. **Skill Enhancement**  
   - Pawns with a high plant skill offer additional care, providing an incentive for skill development within the colony.

3. **Plant Eligibility Criteria**  
   - Only non-tree plants that are in the ground, grow naturally or are aligned in a line are considered.
   - Plants grown through hydroponics are excluded from this recreational activity.

## Coding Patterns and Conventions

- **File Structure:**  
  The mod consists of three core C# files:
  - `PlantsAreFunSettings.cs`: Manages mod settings using the method `ExposeData`.
  - `PlantsAreFunMod.cs`: Implements mod-specific logic such as settings configuration and UI management with methods like `DoSettingsWindowContents` and `SettingsCategory`.
  - `PlantsAreFun.cs`: Contains foundational logic and definition for interaction `PlantsAreFun`.

- **Naming Conventions:**  
  - Classes and methods use PascalCase.
  - Method names are descriptive, indicating their purpose clearly (e.g., `DoSettingsWindowContents`).

## XML Integration

Currently, the mod does not utilize XML files, which is common in mods that closely mirror existing game functionalities or introduce new code-centric features. Should future updates require XML for defining new game objects or modifying existing elements, consider following RimWorld's XML schema conventions.

## Harmony Patching

If future development requires modifications to existing game behaviors protected by the game's original code, **Harmony** (a popular library for patching .NET methods) can be utilized.

- **Guidelines for Harmony Patching:**
  - Avoid overriding existing game mechanics unless absolutely necessary, aiming to extend or interact cleanly.
  - Use Prefix and Postfix patches to adjust functionality before or after the base method executes.
  - Properly document patches within the codebase to ensure clarity for collaborative efforts.

## Suggestions for Copilot

1. **Code Completion and Suggestions:**
   - Suggest enhancements to "Talk to plants" feature like varied interactions based on plant type.
   - Plan potential automated tests for any new logic introduced.

2. **Logic Check:**
   - Highlight any potential logical inconsistencies, specifically in plant selection criteria or recreation calculation.

3. **Error Handling and Logging:**
   - Recommend implementing consistent error handling and logging patterns to improve mod stability.

4. **Harmony Integration:**
   - Provide boilerplate code for initiating Harmony patches if integrating future modifications that alter internal game behaviors.

By leveraging GitHub Copilot, you can accelerate coding efficiency in extending this mod's features or maintaining code quality during updates. Keep the aforementioned conventions and patterns in mind to ensure a consistent and maintainable codebase.

Enjoy enhancing your RimWorld gameplay with the serenity of plant interaction!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).

