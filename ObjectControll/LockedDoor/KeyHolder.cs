using System.Collections.Generic;
using UnityEngine;

public enum KeyColor { Red, Blue, Green, Yellow }

public class KeyHolder : MonoBehaviour
{
    // 색상별로 보유한 키 개수 및 참조(시각용 KeyItem들)
    readonly Dictionary<KeyColor, List<KeyItem>> _keys = new();

    public void AddKey(KeyColor color, KeyItem item)
    {
        if (!_keys.TryGetValue(color, out var list))
        {
            list = new List<KeyItem>();
            _keys[color] = list;
        }
        if (!list.Contains(item)) list.Add(item);
    }

    public bool HasKey(KeyColor color)
    {
        return _keys.TryGetValue(color, out var list) && list.Count > 0;
    }

    /// <summary>키 1개 소모. 시각 오브젝트도 정리.</summary>
    public bool ConsumeKey(KeyColor color)
    {
        if (!_keys.TryGetValue(color, out var list) || list.Count == 0) return false;

        var item = list[0];
        list.RemoveAt(0);

        if (item != null)
            item.ConsumeAndVanish();

        return true;
    }
}
