using System;
using UnityEngine;

namespace Altr.ItemsSystem.Demo
{
    public sealed class SaveSystem
    {
        private const string SaveKey = "items_demo_save";

        public Saves Data { get; private set; } = new();

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                Data = new Saves();
                return;
            }

            try
            {
                Data = JsonUtility.FromJson<Saves>(PlayerPrefs.GetString(SaveKey)) ?? new Saves();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Data = new Saves();
            }
        }

        public void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
            Data = new Saves();
        }
    }
}
