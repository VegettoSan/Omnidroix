using UnityEngine;
using UnityEngine.U2D;     // Necesario para SpriteAtlas
using UnityEngine.UI;
using System.Collections.Generic;

public class RandomSpriteAssigner : MonoBehaviour
{
    public SpriteAtlas atlas;      // Arrastra tu atlas aquí
    public Image[] imageSlots;     // Arrastra tus 10 imágenes de UI

    private void Start()
    {
        Application.targetFrameRate = 30;
        QualitySettings.vSyncCount = 0; // necesario para que funcione en Android
        AssignRandomSprites();
    }

    public void AssignRandomSprites()
    {
        // Obtener todos los sprites del atlas
        Sprite[] allSprites = new Sprite[atlas.spriteCount];
        atlas.GetSprites(allSprites);

        if (allSprites.Length < imageSlots.Length)
        {
            Debug.LogError("No hay suficientes sprites en el atlas para llenar todas las Image sin repetir.");
            return;
        }

        // Crear una lista para mezclar
        List<Sprite> spriteList = new List<Sprite>(allSprites);

        // Mezclar la lista (Fisher-Yates shuffle)
        for (int i = 0; i < spriteList.Count; i++)
        {
            int rand = Random.Range(i, spriteList.Count);
            Sprite temp = spriteList[i];
            spriteList[i] = spriteList[rand];
            spriteList[rand] = temp;
        }

        // Asignar los primeros 10 sprites a las Image
        for (int i = 0; i < imageSlots.Length; i++)
        {
            imageSlots[i].sprite = spriteList[i];
        }
    }
}
