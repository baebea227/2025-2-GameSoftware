using UnityEngine;

[CreateAssetMenu(fileName = "NewBarbedWireData", menuName = "Game/Structures/BarbedWire Data")]
public class BarbedWireData : BuildableData
{
    [Header("둔화 속성")]
    public float slowFactor = 0.5f;
}