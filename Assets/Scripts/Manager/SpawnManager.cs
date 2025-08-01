using UnityEngine;
using System.Collections.Generic;

public enum EnemyTypes
{
    CapsuleEnemy,
    CubeEnemy,
    SphereEnemy
}

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnZones;
}
