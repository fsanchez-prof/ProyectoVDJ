using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour
{
    [SerializeField] private float timeToOpen = 1;
    //Tipo de suavizado de LeanTween usado
    [SerializeField] private LeanTweenType easingType;
    [SerializeField] private float rotationAmount = 135;
    [SerializeField] private UnityEvent onDoorOpened;


    private void Start()
    {
        Open();
    }

    void Open()
    {
        transform.LeanRotateY(transform.eulerAngles.y + rotationAmount, timeToOpen).setEase(easingType).setOnComplete(OnDoorOpened);
    }

    void OnDoorOpened()
    {
        onDoorOpened.Invoke();
    }
}
