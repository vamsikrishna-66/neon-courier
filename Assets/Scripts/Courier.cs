using System.Collections.Generic;
using UnityEngine;

public class Courier : MonoBehaviour
{
    private enum ItemKind { Van, Barrier, Parcel }
    private class RoadItem
    {
        public GameObject Body;
        public ItemKind Kind;
    }

    private readonly List<RoadItem> traffic = new List<RoadItem>();
    private readonly List<Transform> stripes = new List<Transform>();
    private readonly List<Transform> buildings = new List<Transform>();
    private readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
    private readonly Color road = new Color(.08f, .09f, .15f);
    private readonly Color violet = new Color(.31f, .19f, .54f);
    private readonly Color pink = new Color(1f, .26f, .51f);
    private readonly Color mint = new Color(.15f, .95f, .8f);
    private Camera chaseCamera;
    private Transform bike;
    private int lane = 1, parcels, lives = 3, dodged, best;
    private float elapsed, spawnTimer = .7f, hitTimer, jump, boost;
    private bool paused, finished;
    private int Score => parcels * 100 + dodged * 10;
    private float LaneX(int value) => (value - 1) * 2.5f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot() => new GameObject("Neon Courier").AddComponent<Courier>();

    private GameObject Make(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color, Transform parent = null)
    {
        GameObject body = GameObject.CreatePrimitive(type);
        body.name = name;
        body.transform.SetParent(parent == null ? transform : parent, false);
        body.transform.localPosition = pos;
        body.transform.localScale = scale;
        Renderer renderer = body.GetComponent<Renderer>();
        if (!materials.TryGetValue(color, out Material material))
        {
            material = new Material(renderer.sharedMaterial);
            material.color = color;
            materials.Add(color, material);
        }
        renderer.sharedMaterial = material;
        body.GetComponent<Collider>().enabled = false;
        return body;
    }

    private void Start()
    {
        best = PlayerPrefs.GetInt("NeonCourier.BestScore", 0);
        chaseCamera = new GameObject("Chase camera").AddComponent<Camera>();
        chaseCamera.transform.SetParent(transform);
        chaseCamera.fieldOfView = 68;
        chaseCamera.clearFlags = CameraClearFlags.SolidColor;
        chaseCamera.backgroundColor = new Color(.075f, .045f, .15f);
        var sun = new GameObject("Dusk light").AddComponent<Light>();
        sun.transform.SetParent(transform);
        sun.type = LightType.Directional;
        sun.color = new Color(.86f, .77f, 1f);
        sun.intensity = 1.3f;
        sun.transform.rotation = Quaternion.Euler(35, -25, 0);

        Make(PrimitiveType.Cube, "Asphalt", new Vector3(0,-.45f,29), new Vector3(8.3f,.7f,100), road);
        for (int side = -1; side <= 1; side += 2)
        {
            Make(PrimitiveType.Cube, "Neon curb", new Vector3(side*4.2f,-.03f,29), new Vector3(.12f,.15f,100), pink);
            for (int i = 0; i < 14; i++)
            {
                float height = 3 + (i*7%8);
                var block = Make(PrimitiveType.Cube, "City block", new Vector3(side*(7f + i%3),height*.5f-0.2f,-12+i*6),
                    new Vector3(3,height,4.7f), i%2==0?violet:road*2);
                buildings.Add(block.transform);
                for (int window = 1; window < Mathf.CeilToInt(height); window++)
                    Make(PrimitiveType.Cube, "Window", new Vector3(-side*.51f,window/height-.5f,0), new Vector3(.02f,.05f,.60f), window%2==0?mint:pink, block.transform);
            }
        }
        for (int i=0; i<20; i++)
            for (int side=-1; side<=1; side+=2)
                stripes.Add(Make(PrimitiveType.Cube,"Road marking",new Vector3(side*1.25f,-.08f,-12+i*3.6f),
                    new Vector3(.07f,.035f,1.5f), mint).transform);

        bike = new GameObject("Courier bike").transform;
        bike.SetParent(transform);
        Make(PrimitiveType.Cube,"Bike body",new Vector3(0,.3f,0),new Vector3(.72f,.44f,1.55f),mint,bike);
        Make(PrimitiveType.Cube,"Seat",new Vector3(0,.62f,-.25f),new Vector3(.5f,.24f,.56f),road,bike);
        for (int side=-1;side<=1;side+=2)
        {
            var wheel = Make(PrimitiveType.Cylinder,"Wheel",new Vector3(0,.18f,side*.6f),new Vector3(.55f,.13f,.55f),road,bike);
            wheel.transform.localRotation = Quaternion.Euler(0,0,90);
        }
        AimCamera(1);
    }

    private void AimCamera(float blend)
    {
        Vector3 target = new Vector3(bike.position.x*.36f,5.1f,-9);
        chaseCamera.transform.position = Vector3.Lerp(chaseCamera.transform.position,target,blend);
        chaseCamera.transform.LookAt(new Vector3(bike.position.x*.22f,1.3f,12));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) { Restart(); return; }
        if (finished) return;
        if (Input.GetKeyDown(KeyCode.P)) paused = !paused;
        if (paused) return;
        if (Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)) lane=Mathf.Max(0,lane-1);
        if (Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)) lane=Mathf.Min(2,lane+1);
        if (Input.GetKeyDown(KeyCode.Space)&&jump<=0) jump=.7f;
        float dt=Time.deltaTime;
        elapsed+=dt;
        jump=Mathf.Max(0,jump-dt);
        hitTimer=Mathf.Max(0,hitTimer-dt);
        boost=Mathf.Max(0,boost-dt);
        float height=jump>0 ? Mathf.Sin(jump/.7f*Mathf.PI)*1.7f : 0;
        float x=Mathf.MoveTowards(bike.position.x,LaneX(lane),13*dt);
        bike.position=new Vector3(x,height,0);
        bike.localRotation=Quaternion.Euler(0,0,(LaneX(lane)-x)*-8);
        AimCamera(1-Mathf.Exp(-6*dt));

        float speed=12+Mathf.Min(elapsed*.23f,15)+(boost>0?5:0);
        foreach (Transform stripe in stripes)
        {
            stripe.position-=Vector3.forward*speed*dt;
            if (stripe.position.z<-13) stripe.position+=Vector3.forward*72;
        }
        foreach (Transform building in buildings)
        {
            building.position-=Vector3.forward*speed*dt*.75f;
            if(building.position.z<-16) building.position+=Vector3.forward*84;
        }
        spawnTimer-=dt;
        if (spawnTimer<=0)
        {
            int blocked=Random.Range(0,3);
            Spawn(blocked, Random.value<.42f?ItemKind.Barrier:ItemKind.Van);
            if (Random.value<.85f) Spawn((blocked+Random.Range(1,3))%3,ItemKind.Parcel);
            spawnTimer=Mathf.Max(.68f,1.35f-elapsed*.009f);
        }
        for(int i=traffic.Count-1;i>=0;i--)
        {
            RoadItem item=traffic[i];
            float oldZ=item.Body.transform.position.z;
            item.Body.transform.position-=Vector3.forward*speed*dt;
            if (item.Kind==ItemKind.Parcel) item.Body.transform.Rotate(0,120*dt,0);
            Vector3 at=item.Body.transform.position;
            bool crossing=oldZ>=-1.2f&&at.z<=1.2f;
            bool aligned=Mathf.Abs(at.x-bike.position.x)<.95f;
            bool reachable=item.Kind!=ItemKind.Parcel||height<.85f;
            bool blockedByHeight=item.Kind!=ItemKind.Barrier||height<.85f;
            if(crossing&&aligned&&reachable&&blockedByHeight)
            {
                if(item.Kind==ItemKind.Parcel)
                {
                    parcels++;
                    if(parcels%5==0) boost=3;
                }
                else if(hitTimer<=0&&boost<=0)
                {
                    lives=Mathf.Max(0,lives-1);
                    hitTimer=1.1f;
                }
                Remove(i);
            }
            else if(at.z<-12)
            {
                if(item.Kind!=ItemKind.Parcel) dodged++;
                Remove(i);
            }
        }
        finished=lives<=0||parcels>=20;
        if(finished&&Score>best)
        {
            best=Score;
            PlayerPrefs.SetInt("NeonCourier.BestScore",best);
            PlayerPrefs.Save();
        }
    }

    private void Spawn(int atLane,ItemKind kind)
    {
        Vector3 pos=new Vector3(LaneX(atLane),.4f,48);
        GameObject body;
        if(kind==ItemKind.Parcel)
        {
            body=Make(PrimitiveType.Cube,"Parcel",pos,Vector3.one*.6f,new Color(1,.75f,.22f));
            body.transform.rotation=Quaternion.Euler(0,45,0);
        }
        else if(kind==ItemKind.Barrier)
            body=Make(PrimitiveType.Cube,"Jump barrier",pos,new Vector3(1.8f,.55f,.6f),pink);
        else
            body=Make(PrimitiveType.Cube,"Delivery van",pos+Vector3.up*.42f,new Vector3(1.6f,1.65f,2.7f),violet);
        traffic.Add(new RoadItem{Body=body,Kind=kind});
    }

    private void Remove(int index) { Destroy(traffic[index].Body);traffic.RemoveAt(index); }
    private void Restart() { gameObject.SetActive(false); Destroy(gameObject); Boot(); }
    private void OnDestroy() { foreach(Material material in materials.Values) Destroy(material); }

    private void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/1000f,Screen.height/650f);
        GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
        var label=new GUIStyle(GUI.skin.label){fontSize=24,fontStyle=FontStyle.Bold};
        label.normal.textColor=mint;
        GUI.Label(new Rect(24,20,430,40),"NEON COURIER",label);
        var stat=new GUIStyle(GUI.skin.label){fontSize=17};
        stat.normal.textColor=Color.white;
        GUI.Label(new Rect(24,64,450,30),$"DELIVERIES {parcels}/20    LIVES {lives}    SCORE {Score}",stat);
        GUI.Label(new Rect(24,95,350,25),$"BEST {best}     {elapsed:0}s",stat);
        float width=Screen.width/scale;
        GUI.Label(new Rect(24,Screen.height/scale-38,750,28),"A/D: steer   SPACE: jump barriers   P: pause   R: restart",stat);
        if(boost>0) GUI.Label(new Rect(width-180,24,170,40),"BOOST!",label);
        if(hitTimer>0) GUI.Label(new Rect(width*.5f-75,75,170,40),"HIT!",label);
        if(paused||finished)
        {
            Rect box=new Rect(width*.5f-170,Screen.height/scale*.5f-70,340,140);
            GUI.Box(box,"");
            GUI.Label(new Rect(box.x+18,box.y+15,310,42),paused?"Paused":lives>0?"Delivery complete":"Run over",label);
            if(GUI.Button(new Rect(box.x+20,box.y+75,300,36),paused?"Resume":"Try again"))
            { if(paused) paused=false; else Restart(); }
        }
    }
}
