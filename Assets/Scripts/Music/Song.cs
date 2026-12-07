using UnityEngine;

[CreateAssetMenu(fileName = "Song", menuName = "Scriptable Objects/Song")]
public class Song : ScriptableObject
{
     public AudioClip music;
     public string musicName;
     public string authorName;
}
