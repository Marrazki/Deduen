using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogoZona
{
    public int zona;
    [TextArea(2, 4)]
    public List<string> lineas = new List<string>();
}

[CreateAssetMenu(fileName = "NuevoNPC", menuName = "RPG/Datos NPC")]
public class DatosNPC : ScriptableObject
{
    public string nombre;
    public int id;
    public Sprite sprite;
    public List<DialogoZona> dialogosPorZona;
}