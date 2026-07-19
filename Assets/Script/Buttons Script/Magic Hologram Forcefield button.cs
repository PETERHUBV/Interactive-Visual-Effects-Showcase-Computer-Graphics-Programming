using UnityEngine;

public class MagicHologramForcefieldbutton : MonoBehaviour
{
    public GameObject[] ForceFields;

    public GameObject normalDirectionalLight;
    public GameObject magicDirectionalLight;

    private bool magicMode = false;

    public void ToggleMagicHologramForceField()
    {
        magicMode = !magicMode;

        // Show or hide all force fields
        foreach (GameObject field in ForceFields)
        {
            if (field != null)
            {
                field.SetActive(magicMode);
            }
        }

        // Switch Lights
        if (normalDirectionalLight != null)
            normalDirectionalLight.SetActive(!magicMode);

        if (magicDirectionalLight != null)
            magicDirectionalLight.SetActive(magicMode);
    }
}
