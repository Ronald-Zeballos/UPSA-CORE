using System;
using System.Collections.Generic;

[Serializable]
public class DatosGuardado
{
    public int monedas;
    public int nivel;
    public int jefeActual;
    public bool[] jefesDerrotados = new bool[7];
    public List<string> npcsEntregados = new List<string>();
    public int vidaActual = 100;
    public int vidaMaxima = 100;
    public float velocidad = 3f;

    public float posX, posY, posZ; // última posición
}

