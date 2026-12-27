using UnityEngine;

// Auto-starts the game in any empty scene: world, car, camera, sun.
// So Ilyan only opens the project and presses Play.
public class GameBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (FindAnyObjectByType<GameBootstrap>()) return;
        new GameObject("GameBootstrap").AddComponent<GameBootstrap>();
    }

    void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.84f, 0.88f, 0.89f);
        RenderSettings.fogDensity = 0.00035f;
        RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.68f);

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 2.6f;
        sun.color = new Color(1f, 0.9f, 0.75f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(38f, -35f, 0f);

        new GameObject("World").AddComponent<WorldBuilder>();

        // Starter SUV: white boxy off-roader, fictional, no badge.
        var car = new GameObject("Alpen G Offroad");
        car.transform.position = new Vector3(40, 1.2f, 205);
        car.transform.rotation = Quaternion.Euler(0, 180, 0);
        var rb = car.AddComponent<Rigidbody>();
        rb.mass = 1800f;
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.transform.SetParent(car.transform);
        body.transform.localPosition = new Vector3(0, 0.55f, 0);
        body.transform.localScale = new Vector3(2.02f, 1.15f, 4.72f);
        var paint = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        paint.color = new Color(0.95f, 0.94f, 0.91f);
        paint.SetFloat("_Smoothness", 0.85f);
        body.GetComponent<Renderer>().material = paint;
        var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(car.transform);
        cabin.transform.localPosition = new Vector3(0, 1.45f, -0.62f);
        cabin.transform.localScale = new Vector3(1.9f, 0.95f, 3.05f);
        var glass = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        glass.color = new Color(0.04f, 0.07f, 0.09f);
        glass.SetFloat("_Smoothness", 0.95f);
        cabin.GetComponent<Renderer>().material = glass;

        var controller = car.AddComponent<CarController>();
        controller.frontLeft = Wheel(car, -0.85f, 1.55f);
        controller.frontRight = Wheel(car, 0.85f, 1.55f);
        controller.rearLeft = Wheel(car, -0.85f, -1.55f);
        controller.rearRight = Wheel(car, 0.85f, -1.55f);

        var camObj = new GameObject("Main Camera");
        var cam = camObj.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.fieldOfView = 62f;
        cam.farClipPlane = 2500f;
        camObj.AddComponent<AudioListener>();
        var chase = camObj.AddComponent<ChaseCamera>();
        chase.target = car.transform;
        camObj.transform.position = car.transform.position + new Vector3(0, 3.1f, 9.2f);
    }

    WheelCollider Wheel(GameObject car, float x, float z)
    {
        var obj = new GameObject("Wheel");
        obj.transform.SetParent(car.transform);
        obj.transform.localPosition = new Vector3(x, 0.1f, z);
        var wheel = obj.AddComponent<WheelCollider>();
        wheel.radius = 0.42f;
        wheel.suspensionDistance = 0.25f;
        var mesh = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mesh.transform.SetParent(obj.transform);
        mesh.transform.localRotation = Quaternion.Euler(0, 0, 90);
        mesh.transform.localScale = new Vector3(0.84f, 0.18f, 0.84f);
        var tyre = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        tyre.color = new Color(0.05f, 0.05f, 0.05f);
        mesh.GetComponent<Renderer>().material = tyre;
        return wheel;
    }
}
