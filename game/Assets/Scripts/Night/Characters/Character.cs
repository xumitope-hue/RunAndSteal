using System.Collections.Generic;
using UnityEngine.Tilemaps;
using UnityEngine;

namespace RunAndSteal
{
    enum InjuryStatus
    {
        Healthy,
        Minor,
        Serious,
        Dead
    }
    
    public abstract class Character : MonoBehaviour
    {
        public int HealthPoint;
        public Vector3Int CurrentCell;

        public void Initialize(
            int healthPoint, 
            Vector3Int currentCell,
            Vector3 worldPos
        )
        {
            HealthPoint = healthPoint;
            CurrentCell = currentCell;
            transform.position = worldPos;
        }
    }


}