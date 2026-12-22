using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class CharacterReport
{
    [MenuItem("Tools/Export Character Report")]
    static void Export()
    {
        StringBuilder text = new StringBuilder();

        text.AppendLine("=== PREFABS ===");
        foreach (string path in FindPaths("t:Prefab"))
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            GameObject obj = Object.Instantiate(prefab);
            obj.transform.position = Vector3.zero;

            text.Append(path);

            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                Bounds bounds = renderers[0].bounds;
                foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
                text.Append(" | size " + bounds.size.ToString("F2"));
                text.Append(" | center " + bounds.center.ToString("F2"));

                Material material = renderers[0].sharedMaterial;
                text.Append(" | shader " + (material != null ? material.shader.name : "none"));
            }

            Animator animator = obj.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                bool human = animator.avatar != null && animator.avatar.isHuman;
                string controller = animator.runtimeAnimatorController != null
                    ? animator.runtimeAnimatorController.name : "none";
                text.Append(" | animator on " + animator.name);
                text.Append(" | humanoid " + human);
                text.Append(" | controller " + controller);
                text.Append(" | root motion " + animator.applyRootMotion);
            }

            text.Append(" | components");
            foreach (Component c in obj.GetComponents<Component>())
            {
                text.Append(" " + (c != null ? c.GetType().Name : "MissingScript"));
            }

            text.AppendLine();
            Object.DestroyImmediate(obj);
        }

        text.AppendLine();
        text.AppendLine("=== ANIMATIONS ===");
        foreach (string path in FindPaths("t:AnimationClip"))
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                AnimationClip clip = asset as AnimationClip;
                if (clip == null || clip.name.StartsWith("__preview__")) continue;

                text.Append(clip.name);
                text.Append(" | length " + clip.length.ToString("F2", CultureInfo.InvariantCulture));
                text.Append(" | loop " + clip.isLooping);
                text.Append(" | humanoid " + clip.isHumanMotion);
                text.Append(" | speed " + clip.averageSpeed.ToString("F2"));
                text.AppendLine(" | " + path);
            }
        }

        text.AppendLine();
        text.AppendLine("=== CONTROLLERS ===");
        foreach (string path in FindPaths("t:AnimatorController"))
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (controller == null) continue;

            text.AppendLine(path);
            foreach (AnimatorControllerParameter p in controller.parameters)
            {
                text.AppendLine("  parameter " + p.name + " (" + p.type + ")");
            }
            foreach (AnimatorControllerLayer layer in controller.layers)
            {
                foreach (ChildAnimatorState s in layer.stateMachine.states)
                {
                    string motion = s.state.motion != null ? s.state.motion.name : "none";
                    text.AppendLine("  state " + s.state.name + " -> " + motion);
                }
            }
        }

        File.WriteAllText("character_report.txt", text.ToString());
        Debug.Log("Saved character_report.txt in the project folder");
    }

    static List<string> FindPaths(string filter)
    {
        List<string> paths = new List<string>();
        foreach (string guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            bool unrelated = path.Contains("Cute_Furniture_Free")
                || path.Contains("VintageVictorian")
                || path.Contains("Game Buffs")
                || path.Contains("TextMesh Pro");
            if (!unrelated && !paths.Contains(path)) paths.Add(path);
        }
        return paths;
    }
}