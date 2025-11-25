using UnityEngine;

public class Player : MonoBehaviour
{
    CharacterController characterController;

    [SerializeField]
    float moveSpeed = 3f;

    [SerializeField]
    Transform cameraTransform;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float v = Input.GetAxisRaw("Vertical");
        float h = Input.GetAxisRaw("Horizontal");        


        Vector3 yon = new Vector3(h,0f,v);

        characterController.Move(yon * moveSpeed * Time.deltaTime);
        
    }
}
