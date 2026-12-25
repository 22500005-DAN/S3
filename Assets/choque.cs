using UnityEngine;

public class choque : MonoBehaviour
{
    public Transform esfera1;
    public Transform esfera2;
    public Renderer ren1;
    public Renderer ren2;
    public float dista;
    public float rad1 = .5f;
    public float rad2 = .5f;
    private Color colorBase1;
    private Color colorBase2;
    [SerializeField] private float velocidad=4f;

    private void Awake()
    {
        if (ren1 != null) colorBase1 = ren1.material.color;
        if (ren2 != null) colorBase2 = ren2.material.color;
    }
    void Update()
    {
        float radtot = rad1 + rad2; //radio total      
        if (!esfera1 || !esfera2) return;  //comprueba si existen las esferas

        //input de A y D para esfera1 y flechas derecha e izquierda para esfera2 
        float direccion1 = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f); //"? 1f : 0f" es un "if true 1f, else 0f"
        float direccion2 = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);

        Vector3 posEsf1 = esfera1.position + Vector3.right * (direccion1 * velocidad * Time.deltaTime);
        Vector3 posEsf2 = esfera2.position + Vector3.right * (direccion2 * velocidad * Time.deltaTime);
        dista = Vector3.Distance(posEsf1, posEsf2);//nueva distancia entre esferas
        if (dista > radtot) //revisa si la nueva distancia tendra colicion, si no tiene las esferas se mueven libremente o quedan estaticas si no hay movimiento
        {
            esfera1.position = posEsf1;
            esfera2.position = posEsf2;
            ren1.material.color = colorBase1;
            ren2.material.color = colorBase2;
        }
        else if (direccion1==(-1)*direccion2) //revisa si hay fuerzas encontradas al colisionar, si colisionan con fuerzas encontradas las esferas se tornan color rojo
        {           
            ren1.material.color = Color.red;
            ren2.material.color = Color.red;
        }
        else //si las esferas colicionan, una esfera puede mover a la otra, se tornan color rojo para marcar colision
        {
            esfera1.position = posEsf1- Vector3.right*(radtot-dista);
            esfera2.position = posEsf2+ Vector3.right * (radtot - dista);
            ren1.material.color = Color.red;
            ren2.material.color = Color.red;
        }
    }
}
