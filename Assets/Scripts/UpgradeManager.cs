using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    private AttackZone elecScript;
    public List<Generator> generators = new List<Generator>();
    public int currentGeneratorIndex = 0;

    private void Start()
    {
        elecScript = FindAnyObjectByType<AttackZone>();

    }

}
