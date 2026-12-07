using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Keybinds", menuName = "Scriptable Objects/Keybinds")]
public class Keybinds : ScriptableObject
{
    [SerializeField] public List<Keybind> keybinds;
}
