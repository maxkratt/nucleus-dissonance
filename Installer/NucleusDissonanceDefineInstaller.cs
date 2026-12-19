using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Compilation;
using UnityEngine;

namespace Nucleus.Integrations.DissonanceVoice.Installer
{
    /// <summary>
    /// Adds the <c>NUCLEUS_DISSONANCE</c> scripting define while Dissonance is in the project, and removes it when it is not.
    /// </summary>
    /// <remarks>
    /// Dissonance is an Asset Store asset, which a <c>versionDefines</c> entry cannot detect, so this looks for its <c>DissonanceVoip</c> assembly on every domain reload.
    /// The define is set on every installed build target.
    /// This assembly has no define constraint and no references, so it loads even when the rest of the package is not compiled.
    /// </remarks>
    [InitializeOnLoad]
    public static class NucleusDissonanceDefineInstaller
    {
        /// <summary>
        /// The scripting define the package's assemblies are constrained on.
        /// </summary>
        public const string DefineSymbol = "NUCLEUS_DISSONANCE";

        /// <summary>
        /// The name of the assembly Dissonance compiles its runtime into.
        /// </summary>
        private const string DissonanceAssemblyName = "DissonanceVoip";

        /// <summary>
        /// Updates the define when the editor loads or reloads, except on entering play mode.
        /// </summary>
        static NucleusDissonanceDefineInstaller()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            Synchronize();
        }

        /// <summary>
        /// Adds or removes the define on every installed build target, and logs once when any of them changed.
        /// </summary>
        private static void Synchronize()
        {
            bool isDissonanceInstalled = IsDissonanceInstalled();
            uint changedTargetCount = 0;

            foreach (NamedBuildTarget namedBuildTarget in GetInstalledBuildTargets())
            {
                if (TrySetDefine(namedBuildTarget, isDissonanceInstalled))
                    changedTargetCount++;
            }

            if (changedTargetCount == 0)
                return;

            if (isDissonanceInstalled)
                Debug.Log($"[{nameof(NucleusDissonanceDefineInstaller)}] Dissonance was found, so [{DefineSymbol}] was added to [{changedTargetCount}] build targets.");
            else
                Debug.Log($"[{nameof(NucleusDissonanceDefineInstaller)}] Dissonance was not found, so [{DefineSymbol}] was removed from [{changedTargetCount}] build targets.");
        }

        /// <summary>
        /// Returns whether the project contains the Dissonance runtime assembly.
        /// </summary>
        /// <returns>True when the <c>DissonanceVoip</c> assembly is among the editor's assemblies.</returns>
        private static bool IsDissonanceInstalled()
        {
            foreach (Assembly assembly in CompilationPipeline.GetAssemblies())
            {
                if (assembly.name == DissonanceAssemblyName)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Lists the build targets whose platform support is installed in this editor.
        /// </summary>
        /// <returns>The named build target of every installed platform, without repeats.</returns>
        private static HashSet<NamedBuildTarget> GetInstalledBuildTargets()
        {
            HashSet<NamedBuildTarget> namedBuildTargets = new();

            /* Several members of the enum share a value, so an obsolete alias can only be recognised by its field.
             * Unity warns when an obsolete target is used. */
            foreach (System.Reflection.FieldInfo fieldInfo in typeof(BuildTarget).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
            {
                if (Attribute.IsDefined(fieldInfo, typeof(ObsoleteAttribute)))
                    continue;

                BuildTarget buildTarget = (BuildTarget)fieldInfo.GetValue(null);
                BuildTargetGroup buildTargetGroup = BuildPipeline.GetBuildTargetGroup(buildTarget);

                if (buildTargetGroup is BuildTargetGroup.Unknown || !BuildPipeline.IsBuildTargetSupported(buildTargetGroup, buildTarget))
                    continue;

                namedBuildTargets.Add(NamedBuildTarget.FromBuildTargetGroup(buildTargetGroup));
            }

            if (namedBuildTargets.Contains(NamedBuildTarget.Standalone))
                namedBuildTargets.Add(NamedBuildTarget.Server);

            return namedBuildTargets;
        }

        /// <summary>
        /// Adds the define to one build target or removes it.
        /// </summary>
        /// <param name="namedBuildTarget">The build target to change.</param>
        /// <param name="isDefineWanted"><see langword="true"/> to add the define, <see langword="false"/> to remove it.</param>
        /// <returns>True when the list was changed.</returns>
        private static bool TrySetDefine(NamedBuildTarget namedBuildTarget, bool isDefineWanted)
        {
            List<string> defines = new(PlayerSettings.GetScriptingDefineSymbols(namedBuildTarget).Split(';', StringSplitOptions.RemoveEmptyEntries));

            if (defines.Contains(DefineSymbol) == isDefineWanted)
                return false;

            if (isDefineWanted)
                defines.Add(DefineSymbol);
            else
                defines.Remove(DefineSymbol);

            PlayerSettings.SetScriptingDefineSymbols(namedBuildTarget, string.Join(";", defines));

            return true;
        }
    }
}
