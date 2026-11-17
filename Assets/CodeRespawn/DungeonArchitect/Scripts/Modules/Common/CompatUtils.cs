//$ Copyright 2015-25, Code Respawn Technologies Pvt Ltd - All Rights Reserved $//
using UnityEngine;

namespace DungeonArchitect.Utils
{
    /// <summary>
    /// Version-safe wrappers around the scene object lookup api, which changed across unity versions.
    /// FindObjectOfType/FindObjectsOfType were deprecated in favor of FindAnyObjectByType/FindObjectsByType,
    /// and the FindObjectsSortMode overloads were deprecated again in 6000.5
    /// </summary>
    public static class CompatUtils
    {
        public static T FindAnyObjectByType<T>() where T : Object
        {
#if UNITY_2022_2_OR_NEWER
            return Object.FindAnyObjectByType<T>();
#else
            return Object.FindObjectOfType<T>();
#endif
        }

        public static T[] FindObjectsByType<T>() where T : Object
        {
#if UNITY_6000_5_OR_NEWER
            return Object.FindObjectsByType<T>();
#elif UNITY_2022_2_OR_NEWER
            return Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
            return Object.FindObjectsOfType<T>();
#endif
        }
    }
}
