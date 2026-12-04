using UnityEngine;

public class TurnAround: MonoBehaviour

{
    public Transform objectToTurn;
    public Transform target;


    [Range(0, 180)]
    public float angle = 45;


    [Tooltip("In turn per minute")]
    [Range(0, 60)]
    public float speed = 10;

    private void Update()
    {
        Vector3 position0angle = transform.position - target.position;

        float currentAngle = angle * Mathf.Sin(Time.timeSinceLevelLoad * speed *2 * Mathf.PI/60);

        objectToTurn.position = Quaternion.Euler(0, currentAngle, 0) * position0angle + target.position;
        objectToTurn.LookAt(target.position);

    }



}
