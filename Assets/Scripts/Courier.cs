using System.Collections.Generic;
using UnityEngine;

public class Courier : GameBase
{
    private class Traffic
    {
        public GameObject Body;
        public bool Parcel;
    }
    private readonly List<Traffic> traffic = new List<Traffic>();
    private readonly List<GameObject> markings = new List<GameObject>();
    private GameObject player;
    private int lane = 1, parcels, dodged, lives = 3;
    private float elapsed, spawnTimer = 0.8f, invincible;
    private bool finished, paused;
    private int bestScore;
    private int Score => parcels * 100 + dodged * 10;
    private float Lane(int value) => (value - 1) * 2.4f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot() => new GameObject("Neon Courier").AddComponent<Courier>();

    private void Start()
    {
        bestScore = PlayerPrefs.GetInt("NeonCourier.BestScore", 0);
        SetupCamera(new Vector3(0, 12, 1), new Vector3(90, 0, 0), 8.5f);
        Shape(PrimitiveType.Cube, "Road", new Vector3(0, -0.3f, 1), new Vector3(7.6f, 0.2f, 40), Ink * 2);
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 10; j++)
                markings.Add(Shape(PrimitiveType.Cube, "Lane stripe", new Vector3(-1.2f + i * 2.4f, -0.12f, -8 + j * 2.5f),
                    new Vector3(0.07f, 0.02f, 1.1f), Cyan * 0.5f));
        player = Shape(PrimitiveType.Cube, "Courier", new Vector3(0, 0.3f, -5), new Vector3(1.15f, 0.55f, 1.65f), Cyan);
        Shape(PrimitiveType.Cube, "Left boundary", new Vector3(-3.9f, 0, 1), new Vector3(0.15f, 0.2f, 40), Cyan);
        Shape(PrimitiveType.Cube, "Right boundary", new Vector3(3.9f, 0, 1), new Vector3(0.15f, 0.2f, 40), Cyan);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) { Restart(); return; }
        if (finished) return;
        if (Input.GetKeyDown(KeyCode.P)) paused = !paused;
        if (paused) return;
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) lane = Mathf.Max(0, lane - 1);
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) lane = Mathf.Min(2, lane + 1);
        float dt = Time.deltaTime;
        elapsed += dt;
        invincible = Mathf.Max(0, invincible - dt);
        player.transform.position = Vector3.MoveTowards(player.transform.position, new Vector3(Lane(lane), 0.3f, -5), 16 * dt);
        player.GetComponent<Renderer>().enabled = invincible <= 0 || Mathf.FloorToInt(invincible * 12) % 2 == 0;
        float speed = 5f + Mathf.Min(elapsed * 0.13f, 8f);
        foreach (var mark in markings)
        {
            mark.transform.position -= Vector3.forward * speed * dt;
            if (mark.transform.position.z < -9) mark.transform.position += Vector3.forward * 25;
        }
        spawnTimer -= dt;
        if (spawnTimer <= 0)
        {
            int first = Random.Range(0, 3);
            Spawn(first, false);
            if (Random.value < 0.7f) Spawn((first + Random.Range(1, 3)) % 3, true);
            spawnTimer = Mathf.Max(0.52f, 1.05f - elapsed * 0.009f);
        }
        for (int i = traffic.Count - 1; i >= 0; i--)
        {
            var item = traffic[i];
            item.Body.transform.position -= Vector3.forward * speed * dt;
            Vector3 delta = item.Body.transform.position - player.transform.position;
            if (Mathf.Abs(delta.x) < 0.85f && Mathf.Abs(delta.z) < 1.15f)
            {
                if (item.Parcel) parcels++;
                else if (invincible <= 0) { lives--; invincible = 1.2f; }
                Destroy(item.Body); traffic.RemoveAt(i);
            }
            else if (item.Body.transform.position.z < -9)
            {
                if (!item.Parcel) dodged++;
                Destroy(item.Body); traffic.RemoveAt(i);
            }
        }
        finished = lives <= 0 || parcels >= 20;
        if (finished && Score > bestScore)
        {
            bestScore = Score;
            PlayerPrefs.SetInt("NeonCourier.BestScore", bestScore);
            PlayerPrefs.Save();
        }
    }

    private void Spawn(int atLane, bool parcel)
    {
        var obj = Shape(parcel ? PrimitiveType.Sphere : PrimitiveType.Cube, parcel ? "Parcel" : "Traffic",
            new Vector3(Lane(atLane), 0.35f, 10), parcel ? Vector3.one * 0.65f : new Vector3(1.3f, 0.7f, 1.4f), parcel ? Gold : Coral);
        traffic.Add(new Traffic { Body = obj, Parcel = parcel });
    }

    private void OnGUI()
    {
        BeginHUD("NEON COURIER", $"Parcels  {parcels}/20    Lives  {lives}    Dodged  {dodged}");
        GUI.Label(new Rect(30, 132, 430, 28), "A / D or arrows • P pause • R restart", Small);
        GUI.Label(new Rect(30, 160, 430, 28), $"Score {Score}   Best {bestScore}", Small);
        if (paused) GUI.Label(new Rect(30, 188, 430, 28), "Paused — press P to resume", Body);
        if (finished) EndScreen(lives > 0 ? "Delivery complete" : "Courier down", $"Parcels: {parcels}   •   Time: {elapsed:0}s");
    }
}
