using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CircleSelector : MonoBehaviour
{
    [Header("Elementos")]
    public Image[] images;
    public RectTransform centerPoint;

    [Header("Ajustes del círculo")]
    public float radius = 200f;
    public float elementsScale = 1f;
    public float spacingOffset = 0f;

    [Header("Rotación")]
    public float rotationStep = 36f;
    public float smoothTime = 0.25f;
    public AudioClip Select;

    private float currentRotation = 0f;
    private bool isRotating = false;

    // Teclas mantenidas
    private bool holdingLeft = false;
    private bool holdingRight = false;

    //Sonidos
    private AudioSource Source;

    void Start()
    {
        Source = GetComponent<AudioSource>();
        PositionImages();
        UpdateImagesRotation();
        HighlightTopImage();
    }

    void Update()
    {
        PositionImages();
        UpdateImagesRotation();

        // Aplicar rotación actual primero (importante)
        centerPoint.localEulerAngles = new Vector3(0, 0, currentRotation);

        // Luego calcular cuál está arriba y colorear
        HighlightTopImage();

        // Detectar si mantiene presionado
        //holdingRight = Input.GetKey(KeyCode.RightArrow);
        //holdingLeft = Input.GetKey(KeyCode.LeftArrow);

        // Primera rotación cuando la PRESIONA
        if (!isRotating)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow)/* || holdingRight*/)
                StartCoroutine(RotateSmooth(-rotationStep));

            if (Input.GetKeyDown(KeyCode.LeftArrow)/* || holdingLeft*/)
                StartCoroutine(RotateSmooth(+rotationStep));
        }
    }

    public void RotateRight()
    {
        if (!isRotating)
            StartCoroutine(RotateSmooth(-rotationStep));
    }

    public void RotateLeft()
    {
        if (!isRotating)
            StartCoroutine(RotateSmooth(+rotationStep));
    }

    public void HoldRight(bool hold)
    {
        holdingRight = hold;
        if (hold && !isRotating)
            StartCoroutine(RotateSmooth(-rotationStep));
    }

    public void HoldLeft(bool hold)
    {
        holdingLeft = hold;
        if (hold && !isRotating)
            StartCoroutine(RotateSmooth(+rotationStep));
    }



    // ==========================================================
    // POSICIÓN
    // ==========================================================
    public void PositionImages()
    {
        int count = images.Length;

        for (int i = 0; i < count; i++)
        {
            float angle = ((360f / count) * i) + spacingOffset;
            float rad = angle * Mathf.Deg2Rad;

            Vector2 pos = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

            images[i].rectTransform.SetParent(centerPoint);
            images[i].rectTransform.anchoredPosition = pos;
            images[i].rectTransform.localScale = Vector3.one * elementsScale;
        }
    }

    // ==========================================================
    // ROTACIÓN INDIVIDUAL
    // ==========================================================
    public void UpdateImagesRotation()
    {
        foreach (var img in images)
        {
            Vector2 dir = img.rectTransform.anchoredPosition.normalized;
            float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            img.rectTransform.localEulerAngles = new Vector3(0, 0, ang - 90f);
        }
    }

    // ==========================================================
    // DETECTAR EL SUPERIOR Y COLOREARLO
    // ==========================================================
    void HighlightTopImage()
    {
        int topIndex = 0;
        float bestDiff = float.MaxValue;

        int count = images.Length;

        for (int i = 0; i < count; i++)
        {
            // Ángulo base de este slot (en grados)
            float baseAngle = (360f / count) * i + spacingOffset;

            // Ángulo real tomando en cuenta la rotación actual del círculo
            float realAngle = baseAngle + currentRotation;

            // Normalizar a 0..360
            realAngle = (realAngle % 360f + 360f) % 360f;

            // Queremos el que esté más cerca de 90° (arriba)
            float diff = Mathf.Abs(Mathf.DeltaAngle(realAngle, 90f)); // DeltaAngle maneja wrap-around
            if (diff < bestDiff)
            {
                bestDiff = diff;
                topIndex = i;
            }
        }

        // Aplicar colores
        for (int i = 0; i < count; i++)
        {
            if (i == topIndex)
                images[i].color = Color.white; // full color
            else
                images[i].color = new Color(0.6f, 0.6f, 0.6f, 1f); // oscurecido
        }
    }


    // ==========================================================
    // ROTACIÓN SUAVE
    // ==========================================================
    IEnumerator RotateSmooth(float delta)
    {
        isRotating = true;

        Source.PlayOneShot(Select);

        float target = currentRotation + delta;
        float start = currentRotation;
        float t = 0f;

        while (t < smoothTime)
        {
            t += Time.deltaTime;
            currentRotation = Mathf.Lerp(start, target, t / smoothTime);
            yield return null;
        }

        currentRotation = Mathf.Round(currentRotation / rotationStep) * rotationStep;
        isRotating = false;

        // SI SIGUE PRESIONADO → rota una vez más
        if (holdingRight && delta < 0)
            StartCoroutine(RotateSmooth(-rotationStep));
        else if (holdingLeft && delta > 0)
            StartCoroutine(RotateSmooth(+rotationStep));
    }
}
