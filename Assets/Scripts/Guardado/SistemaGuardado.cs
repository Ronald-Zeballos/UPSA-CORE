using System.IO;
using UnityEngine;

public static class SistemaGuardado
{
    private static string ruta => Application.persistentDataPath + "/progreso.json";

    public static void Guardar(DatosGuardado datos)
    {
        string json = JsonUtility.ToJson(datos, true);
        File.WriteAllText(ruta, json);
        Debug.Log("? Progreso guardado en: " + ruta);
    }

    public static DatosGuardado Cargar()
    {
        if (File.Exists(ruta))
        {
            string json = File.ReadAllText(ruta);
            return JsonUtility.FromJson<DatosGuardado>(json);
        }
        Debug.Log("?? No hay progreso guardado. Usando valores por defecto.");
        return new DatosGuardado();
    }

    public static void BorrarProgreso()
    {
        if (File.Exists(ruta))
            File.Delete(ruta);
    }
}
