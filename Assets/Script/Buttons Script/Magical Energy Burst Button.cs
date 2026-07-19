using UnityEngine;
using UnityEngine.VFX;
using System.Collections;
using UnityEngine.TextCore.Text;

public class MagicalEnergyBurstButton : MonoBehaviour
{
    public GameObject OldCharacter;
    public GameObject NewCharacter;

    public VisualEffect energyBurst;

    private bool CharacterNEWActive = false;


    public void SwitchCharacter()
    {
        // Stop current VFX first
        StopEnergyBurst();


        // Play new burst
        PlayEnergyBurst();


        if (CharacterNEWActive)
        {
            NewCharacter.SetActive(false);
            OldCharacter.SetActive(true);

            CharacterNEWActive = false;
        }
        else
        {
            OldCharacter.SetActive(false);
            NewCharacter.SetActive(true);

            CharacterNEWActive = true;
        }
    }



    private void PlayEnergyBurst()
    {
        energyBurst.gameObject.SetActive(true);

        energyBurst.SetFloat("SpawnRate", 1000);

        energyBurst.SendEvent("OnPlay");
    }


  private void StopEnergyBurst()
    {
        energyBurst.SetFloat("SpawnRate", 0);

        energyBurst.SendEvent("OnStop");

        energyBurst.gameObject.SetActive(false);
    }
}