using UnityEngine;

public class WindTrigger : MonoBehaviour
{
    public WindController windController;  // 연결할 파티클 컨트롤러

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("in the zone");
          // 차에 Player 태그가 있다고 가정
        
        Debug.Log("in the zone222");
        windController.gameObject.SetActive(true);  // 파티클 켜기
        windController.GetComponent<ParticleSystem>().Play();
        
    }
}