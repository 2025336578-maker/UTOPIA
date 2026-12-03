
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Utopia;

[InitializeOnLoad]
public static class UTOPIAProjectSetup
{
    static UTOPIAProjectSetup()
    {
        EditorApplication.delayCall += EnsureProject;
    }
    [MenuItem("UTOPIA/Generate Demo Scene")]
    public static void EnsureProject()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets","Scenes");
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets","Prefabs");
        ConfigureSprites();
        if (!System.IO.File.Exists("Assets/Scenes/01_GreyZone.unity"))
            CreateScene();
    }
    static void ConfigureSprites()
    {
        foreach(string file in new[]{"Player","Creature","IndustrialTile","MemoryFragment","EnergyPulse","Background_GreyZone"})
        {
            string path="Assets/Art/"+file+".png";
            var ti=AssetImporter.GetAtPath(path) as TextureImporter;
            if(ti!=null){ti.textureType=TextureImporterType.Sprite;ti.spritePixelsPerUnit=32;ti.filterMode=FilterMode.Point;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.SaveAndReimport();}
        }
    }
    static Sprite Spr(string name)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/"+name+".png");
    static GameObject SpriteObject(string name,Sprite sprite,Vector3 pos,Vector3 scale)
    {
        var go=new GameObject(name);go.transform.position=pos;go.transform.localScale=scale;
        var sr=go.AddComponent<SpriteRenderer>();sr.sprite=sprite;return go;
    }
    static void CreateScene()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var bg=SpriteObject("GreyZone_Backdrop",Spr("Background_GreyZone"),new Vector3(20,5,5),new Vector3(2,1,1)); bg.GetComponent<SpriteRenderer>().sortingOrder=-10;
        var ground=new GameObject("Ground");ground.layer=6;ground.transform.position=new Vector3(10,-.4f,0);
        var box=ground.AddComponent<BoxCollider2D>();box.size=new Vector2(40,1);
        var sr=ground.AddComponent<SpriteRenderer>();sr.sprite=Spr("IndustrialTile");sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(40,1);sr.sortingOrder=-1;
        for(int i=0;i<4;i++)
        {
            var plat=new GameObject("RuinPlatform_"+i);plat.layer=6;plat.transform.position=new Vector3(5+i*6,2+i%2*1.5f,0);
            var pc=plat.AddComponent<BoxCollider2D>();pc.size=new Vector2(3.5f,.35f);
            var ps=plat.AddComponent<SpriteRenderer>();ps.sprite=Spr("IndustrialTile");ps.drawMode=SpriteDrawMode.Tiled;ps.size=new Vector2(3.5f,.35f);
        }
        var pulse=SpriteObject("EnergyPulsePrefab",Spr("EnergyPulse"),Vector3.zero,Vector3.one*.7f);
        var pc2=pulse.AddComponent<CircleCollider2D>();pc2.isTrigger=true;pulse.AddComponent<EnergyPulse>();
        PrefabUtility.SaveAsPrefabAsset(pulse,"Assets/Prefabs/EnergyPulse.prefab");Object.DestroyImmediate(pulse);
        var player=SpriteObject("Player",Spr("Player"),new Vector3(2,1,0),new Vector3(1.3f,1.3f,1));
        player.tag="Player";player.AddComponent<BoxCollider2D>().size=new Vector2(.55f,.85f);
        var rb=player.AddComponent<Rigidbody2D>();rb.freezeRotation=true;rb.gravityScale=3.2f;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        player.AddComponent<PlayerStats>();
        var groundCheck=new GameObject("GroundCheck");groundCheck.transform.SetParent(player.transform);groundCheck.transform.localPosition=new Vector3(0,-.48f,0);
        var cast=new GameObject("CastPoint");cast.transform.SetParent(player.transform);cast.transform.localPosition=new Vector3(.55f,0,0);
        var controller=player.AddComponent<PlayerController>();controller.groundCheck=groundCheck.transform;controller.groundLayer=1<<6;controller.castPoint=cast.transform;
        controller.pulsePrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnergyPulse.prefab");
        var camgo=new GameObject("Main Camera");camgo.tag="MainCamera";var cam=camgo.AddComponent<Camera>();cam.orthographic=true;cam.orthographicSize=5.2f;cam.backgroundColor=new Color(.055f,.045f,.06f);
        var follow=camgo.AddComponent<CameraFollow>();follow.target=player.transform;camgo.transform.position=new Vector3(2,1,-10);
        var enemy=SpriteObject("Wanderer",Spr("Creature"),new Vector3(11,1,0),new Vector3(1.4f,1.4f,1));
        enemy.AddComponent<BoxCollider2D>().size=new Vector2(.55f,.8f);var erb=enemy.AddComponent<Rigidbody2D>();erb.freezeRotation=true;erb.gravityScale=3.2f;enemy.AddComponent<CreatureAI>();
        var memory=SpriteObject("MemoryFragment",Spr("MemoryFragment"),new Vector3(17,1.4f,0),Vector3.one*1.1f);
        memory.AddComponent<CircleCollider2D>().isTrigger=true;memory.AddComponent<MemoryFragment>();
        var gate=new GameObject("ExitSignal");gate.transform.position=new Vector3(27,1,0);
        var gs=gate.AddComponent<SpriteRenderer>();gs.sprite=Spr("MemoryFragment");gs.color=new Color(1,.2f,.3f);gate.AddComponent<BoxCollider2D>().isTrigger=true;gate.AddComponent<ExitGate>();
        CreateHUD(player.GetComponent<PlayerStats>());
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/01_GreyZone.unity");
        AssetDatabase.SaveAssets();AssetDatabase.Refresh();
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/01_GreyZone.unity",true)};
        Debug.Log("UTOPIA: cena de demonstração criada. Abra Assets/Scenes/01_GreyZone.unity.");
    }
    static void CreateHUD(PlayerStats stats)
    {
        var canvasGO=new GameObject("HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasGO.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);
        Text MakeText(string name,string value,int size,Vector2 pos,Vector2 dims,Transform parent)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
            var rt=go.GetComponent<RectTransform>();rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=pos;rt.sizeDelta=dims;
            var t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=size;t.color=new Color(1,.82f,.78f);t.alignment=TextAnchor.MiddleLeft;return t;
        }
        Image Bar(string name,Vector2 pos,Color color,Transform parent,out Image fill)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);
            var rt=go.GetComponent<RectTransform>();rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=pos;rt.sizeDelta=new Vector2(220,15);
            go.GetComponent<Image>().color=new Color(.12f,.1f,.13f);
            var f=new GameObject("Fill",typeof(RectTransform),typeof(Image));f.transform.SetParent(go.transform,false);
            var fr=f.GetComponent<RectTransform>();fr.anchorMin=Vector2.zero;fr.anchorMax=Vector2.one;fr.offsetMin=Vector2.zero;fr.offsetMax=Vector2.zero;
            fill=f.GetComponent<Image>();fill.color=color;fill.type=Image.Type.Filled;fill.fillMethod=Image.FillMethod.Horizontal;fill.fillAmount=1;return go.GetComponent<Image>();
        }
        MakeText("Title","UTOPIA  //  ZONA CINZENTA",22,new Vector2(28,-20),new Vector2(520,36),canvasGO.transform);
        var h=Bar("HealthBar",new Vector2(30,-68),new Color(.75f,.08f,.16f),canvasGO.transform,out var hf);
        var e=Bar("EnergyBar",new Vector2(30,-106),new Color(.12f,.42f,.78f),canvasGO.transform,out var ef);
        var ht=MakeText("HealthText","VIDA 100/100",13,new Vector2(36,-65),new Vector2(200,22),canvasGO.transform);
        var et=MakeText("EnergyText","ENERGIA 100/100",13,new Vector2(36,-103),new Vector2(200,22),canvasGO.transform);
        var mt=MakeText("MemoryText","MEMÓRIAS 0/3",16,new Vector2(30,-137),new Vector2(240,28),canvasGO.transform);
        var msg=MakeText("MessageText","",16,new Vector2(30,-190),new Vector2(620,100),canvasGO.transform);msg.enabled=false;
        var hud=canvasGO.AddComponent<HUDController>();hud.player=stats;hud.healthFill=hf;hud.energyFill=ef;hud.healthText=ht;hud.energyText=et;hud.memoryText=mt;hud.messageText=msg;
        MakeText("Controls","A/D mover   SHIFT correr   ESPAÇO pular   Z onda   X recarregar",13,new Vector2(30,-680),new Vector2(900,25),canvasGO.transform);
    }
}
#endif
