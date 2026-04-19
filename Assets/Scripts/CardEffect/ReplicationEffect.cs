using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName ="ReplicationEffect",menuName ="CardEffect/ReplicationEffect")]

public class ReplicationEffect : Effect
{
    public override void Execute(CharacterBase from, CharacterBase target)
    {
        if (from is Bacteriophage bacteriophage)
        {
            bacteriophage.AddReplication();
        }
    }
}
