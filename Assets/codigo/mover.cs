using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class mover: MonoBehaviour
{
    public Rigidbody variavel;
    public TMP_Text pontos;
    public TMP_Text vida;
    public AudioSource som;
    public AudioClip sombom;
    public AudioClip sombarreira;

    // Update is called before the first frame update
    void Update()
    {
        variavel.AddForce(0,0,10);
        if(Keyboard.current.leftArrowKey.isPressed)
        {
            variavel.AddForce(-10,0,0);
        }
        if(Keyboard.current.rightArrowKey.isPressed)
        {
            variavel.AddForce(10, 0, 0);
        }
    }    

    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag=="barreira")
        {
            vida.text=(int.Parse(vida.text)-1).ToString();
            som.PlayOneShot(sombarreira);
        }
    }
    private void OnTriggerEnter(Collider quem)
    {
        if(quem.gameObject.tag=="bom")
        {
            pontos.text=(int.Parse(pontos.text)+10).ToString();
            som.PlayOneShot(sombom);
        }
    }
}
 