using UnityEngine;

public class NPC
{
    private string name;
    private int id;
    private Sprite sprite;
    private string[,] dialogos = new string[100, 5];
    public GameManager gameManager;

    public void Hablar()
    {
        // Aquí puedes implementar la lógica para que el NPC hable, por ejemplo, mostrando un diálogo en pantalla.
        for (int i = 0; i < 5; i++)
        {
            Debug.Log(dialogos[gameManager.zona, i]);
        }
    }
}
