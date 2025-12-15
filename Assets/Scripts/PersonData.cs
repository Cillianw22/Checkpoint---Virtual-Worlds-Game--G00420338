using UnityEngine;

[CreateAssetMenu(menuName = "Europa/Person Data")]
public class PersonData : ScriptableObject
{
    [Header("Identity")]
    public string personName;
    public string occupation;
    public string bloodType;

    [Header("Travel Info")]
    public string origin;     // e.g. "Ganymede Station", "Earth Orbital"
    public string purpose;    // e.g. "Work assignment", "Transit", "Tourism"

    [Header("Visual")]
    public Sprite portrait;
}
