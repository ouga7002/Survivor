
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WeaponSelectUI : MonoBehaviour
{
    [Header("武器UI")]
    [SerializeField] private GameObject knifeHighlight;
    [SerializeField] private GameObject gunHighlight;

    [Header("武器画像")]
    [SerializeField] private Image knifeImage;
    [SerializeField] private Image gunImage;

    [Header("武器選択UI全体")]
    [SerializeField] private GameObject weaponSelectPanel;

    [Header("表示設定")]
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    [Header("光る動作")]
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseScale = 1.08f;

    private int selectedIndex = 0;
    private bool isSelecting = true;
    private bool isAxisInUse = false;

    private Vector3 knifeOriginalScale;
    private Vector3 gunOriginalScale;

    void Start()
    {
        Time.timeScale = 0f;
        isSelecting = true;

        if (weaponSelectPanel != null)
            weaponSelectPanel.SetActive(true);

        // 両方の画像を常に表示
        if (knifeHighlight != null)
            knifeHighlight.SetActive(true);

        if (gunHighlight != null)
            gunHighlight.SetActive(true);

        if (knifeHighlight != null)
            knifeOriginalScale = knifeHighlight.transform.localScale;

        if (gunHighlight != null)
            gunOriginalScale = gunHighlight.transform.localScale;

        UpdateHighlight();
    }

    void Update()
    {
        if (!isSelecting) return;

        float horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A) ||
            (horizontal < -0.5f && !isAxisInUse))
        {
            selectedIndex = 0;
            UpdateHighlight();
            StartCoroutine(AxisCooldown());
        }
        else if (
            Input.GetKeyDown(KeyCode.RightArrow) ||
            Input.GetKeyDown(KeyCode.D) ||
            (horizontal > 0.5f && !isAxisInUse))
        {
            selectedIndex = 1;
            UpdateHighlight();
            StartCoroutine(AxisCooldown());
        }

        if (Input.GetButtonDown("Fire1") ||
            Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.Space))
        {
            ConfirmSelection();
        }
    }

    void UpdateHighlight()
    {
        // 両方の画像を表示したままにする
        if (knifeHighlight != null)
            knifeHighlight.SetActive(true);

        if (gunHighlight != null)
            gunHighlight.SetActive(true);

        // 選択中の色を明るくする
        if (knifeImage != null)
            knifeImage.color = selectedIndex == 0
                ? selectedColor : unselectedColor;

        if (gunImage != null)
            gunImage.color = selectedIndex == 1
                ? selectedColor : unselectedColor;
    }

    void LateUpdate()
    {
        if (!isSelecting) return;

        // Time.timeScale = 0 でも動くようにする
        float pulse = 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * 0.04f;

        if (knifeHighlight != null)
        {
            knifeHighlight.transform.localScale =
                selectedIndex == 0
                ? knifeOriginalScale * pulse
                : knifeOriginalScale;
        }

        if (gunHighlight != null)
        {
            gunHighlight.transform.localScale =
                selectedIndex == 1
                ? gunOriginalScale * pulse
                : gunOriginalScale;
        }
    }

    void ConfirmSelection()
    {
        isSelecting = false;

        if (selectedIndex == 0)
        {
            WeaponSelectManager.SelectedWeapon = "Knife";
            Debug.Log("【武器選択】ナイフで決定！");
        }
        else
        {
            WeaponSelectManager.SelectedWeapon = "Gun";
            Debug.Log("【武器選択】銃で決定！");
        }

        WeaponInitializer initializer =
            FindFirstObjectByType<WeaponInitializer>();

        if (initializer != null)
        {
            initializer.ApplyWeapon();
        }

        if (weaponSelectPanel != null)
            weaponSelectPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    IEnumerator AxisCooldown()
    {
        isAxisInUse = true;

        yield return new WaitForSecondsRealtime(0.2f);

        isAxisInUse = false;
    }
}
