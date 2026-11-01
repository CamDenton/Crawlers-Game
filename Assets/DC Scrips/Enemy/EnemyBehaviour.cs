using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] private EnemyRefs references;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        references = GetComponent<EnemyRefs>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
