using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Altr.ItemsSystem.Editor
{
    public sealed class ItemConfigIdValidator : AssetPostprocessor
    {
        private const string IdPropertyPath = "<Id>k__BackingField";

        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            var importedConfigs = new HashSet<ItemConfig>(
                imported.Select(AssetDatabase.LoadAssetAtPath<ItemConfig>).Where(config => config != null));

            if (importedConfigs.Count > 0)
                ResolveDuplicates(importedConfigs);
        }

        [MenuItem("Altr/Items/Validate Item Ids")]
        private static void ValidateAll()
        {
            int resolved = ResolveDuplicates(new HashSet<ItemConfig>(LoadAllConfigs()));
            Debug.Log($"{nameof(ItemConfigIdValidator)}: дубликатов Id исправлено — {resolved}");
        }

        private static int ResolveDuplicates(HashSet<ItemConfig> candidates)
        {
            var owners = new Dictionary<string, ItemConfig>();
            int resolved = 0;

            IEnumerable<ItemConfig> ordered = LoadAllConfigs()
                .OrderBy(config => candidates.Contains(config))
                .ThenBy(AssetDatabase.GetAssetPath);

            foreach (ItemConfig config in ordered)
            {
                if (string.IsNullOrEmpty(config.Id))
                    continue;

                if (owners.TryAdd(config.Id, config))
                    continue;

                if (!candidates.Contains(config))
                {
                    Debug.LogWarning($"{nameof(ItemConfigIdValidator)}: '{config.name}' и '{owners[config.Id].name}' имеют одинаковый Id", config);
                    continue;
                }

                AssignNewId(config);
                resolved++;

                Debug.LogWarning($"{nameof(ItemConfigIdValidator)}: '{config.name}' повторял Id '{owners[config.Id].name}' и получил новый Id", config);
            }

            return resolved;
        }

        private static IEnumerable<ItemConfig> LoadAllConfigs() =>
            AssetDatabase.FindAssets($"t:{nameof(ItemConfig)}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<ItemConfig>)
                .Where(config => config != null);

        private static void AssignNewId(ItemConfig config)
        {
            var serializedConfig = new SerializedObject(config);
            serializedConfig.FindProperty(IdPropertyPath).stringValue = Guid.NewGuid().ToString();
            serializedConfig.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(config);
        }
    }
}
