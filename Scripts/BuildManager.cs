using UnityEngine;
using UnityEngine.EventSystems;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private Camera worldCamera;
    [SerializeField] private Tower towerPrefab;
    [SerializeField] private int towerCost = 50;
    [SerializeField] private LayerMask buildableMask = ~0;

    private void Awake()
    {
        if (worldCamera == null) worldCamera = Camera.main;
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver) return;
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (towerPrefab == null || worldCamera == null) return;

        Vector3 screen = Input.mousePosition;
        Vector3 world = worldCamera.ScreenToWorldPoint(screen);
        Vector2 point = new Vector2(world.x, world.y);
        RaycastHit2D hit = Physics2D.Raycast(point, Vector2.zero, 0f, buildableMask);
        if (hit.collider == null) return;
        if (hit.collider.GetComponent<Tower>() != null) return;

        if (GameManager.Instance.SpendGold(towerCost))
            Instantiate(towerPrefab, hit.collider.transform.position, Quaternion.identity);
    }
    
}
