using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using TMPro;

// Herramienta de edición explícita. No modifica la escena al importar el proyecto.
public static class PRIA03SceneSetup
{
    [MenuItem("PRIA03/Fase 3 - Añadir reloj y botón de ataque")]
    public static void ConfigureScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Detén el modo Play primero.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var canvasObject = GameObject.Find("Canvas");
        if (!scene.isLoaded || canvasObject == null || canvasObject.GetComponent<Canvas>() == null)
            throw new System.InvalidOperationException("Abre la escena de PRIA03.");
        if (GameObject.Find("MatchTimer") != null || canvasObject.transform.Find("AttackButton") != null)
            throw new System.InvalidOperationException("La escena ya tiene una ampliación. Revísala antes de repetir.");
        var sourceText = canvasObject.GetComponentInChildren<TMP_Text>(true);
        Undo.IncrementCurrentGroup();
        var undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("PRIA03 - Reloj y ataque");
        var timerLabelGo = new GameObject("MatchTimerText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(timerLabelGo, "Crear texto de reloj");
        timerLabelGo.transform.SetParent(canvasObject.transform, false);
        var labelRect = timerLabelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = labelRect.anchorMax = new Vector2(1, 1);
        labelRect.pivot = new Vector2(1, 1);
        labelRect.anchoredPosition = new Vector2(-30, -110);
        labelRect.sizeDelta = new Vector2(400, 72);
        var timerText = timerLabelGo.GetComponent<TextMeshProUGUI>();
        if (sourceText != null) timerText.font = sourceText.font;
        timerText.text = "Tiempo: --:--";
        timerText.fontSize = 42f;
        timerText.color = Color.white;
        timerText.alignment = TextAlignmentOptions.Right;
        timerText.raycastTarget = false;

        var timer = new GameObject("MatchTimer");
        Undo.RegisterCreatedObjectUndo(timer, "Crear reloj de red");
        Undo.AddComponent<NetworkObject>(timer);
        var timerComponent = Undo.AddComponent<MatchTimer>(timer);
        var serializedTimer = new SerializedObject(timerComponent);
        serializedTimer.FindProperty("timerText").objectReferenceValue = timerText;
        serializedTimer.ApplyModifiedProperties();

        var buttonGo = new GameObject("AttackButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(buttonGo, "Crear botón atacar");
        buttonGo.transform.SetParent(canvasObject.transform, false);
        var buttonRect = buttonGo.GetComponent<RectTransform>();
        buttonRect.anchorMin = buttonRect.anchorMax = new Vector2(1, 0);
        buttonRect.pivot = new Vector2(1, 0);
        buttonRect.anchoredPosition = new Vector2(-35, 35);
        buttonRect.sizeDelta = new Vector2(250, 80);
        var image = buttonGo.GetComponent<Image>();
        image.color = new Color(0.16f, 0.25f, 0.39f, 1f);
        buttonGo.GetComponent<Button>().targetGraphic = image;
        Undo.AddComponent<AttackButton>(buttonGo);
        var textGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(textGo, "Crear etiqueta de ataque");
        textGo.transform.SetParent(buttonGo.transform, false);
        var textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        var buttonText = textGo.GetComponent<TextMeshProUGUI>();
        if (sourceText != null) buttonText.font = sourceText.font;
        buttonText.text = "ATACAR";
        buttonText.color = Color.white;
        buttonText.fontSize = 34f;
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.raycastTarget = false;
        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = timer;
        Debug.Log("PRIA03: reloj y botón creados. Verifica NetworkObject, TMP y layout en la Game view.");
    }
    [MenuItem("PRIA03/Identificar escena del alumno")]
    public static void IdentifyStudentScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Detén Play antes de identificar la escena.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        const string expectedGuid = "99c9720ab356a0642a771bea13969a05";
        string path = AssetDatabase.GUIDToAssetPath(expectedGuid);
        if (!scene.isLoaded || scene.path != path)
            throw new System.InvalidOperationException("Abre la escena de PRIA03 antes de renombrarla.");
        if (scene.isDirty && !EditorSceneManager.SaveScene(scene))
            throw new System.InvalidOperationException("No se pudo guardar la escena.");
        string error = AssetDatabase.RenameAsset(path, "Cepero_Gonzalez_JoseCarlos");
        if (!string.IsNullOrEmpty(error)) throw new System.InvalidOperationException(error);
        var scenes = EditorBuildSettings.scenes;
        for (int i = 0; i < scenes.Length; i++)
            if (scenes[i].guid.ToString() == expectedGuid)
                scenes[i].path = AssetDatabase.GUIDToAssetPath(expectedGuid);
        EditorBuildSettings.scenes = scenes;
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("PRIA03: escena identificada como Cepero_Gonzalez_JoseCarlos; GUID conservado.");
    }
    [MenuItem("PRIA03/Preparar nueva secuencia documentada")]
    public static void PrepareDocumentedSequence()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new System.InvalidOperationException("Detén Play antes de preparar la secuencia.");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.name != "Cepero_Gonzalez_JoseCarlos")
            throw new System.InvalidOperationException("Abre la escena identificada del alumno.");
        foreach (var name in new[] { "MatchTimer", "AttackButton", "MatchTimerText" })
        {
            GameObject target = name == "MatchTimer" ? GameObject.Find(name) : GameObject.Find("Canvas/" + name);
            if (target != null) Undo.DestroyObjectImmediate(target);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("PRIA03: nueva secuencia documentada preparada; se han retirado solo reloj y botón de ataque. Los scripts de vida y ataque se conservan para revisar su configuración real.");
    }
}
