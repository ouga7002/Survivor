
using UnityEngine;
using System.Collections;

public class WeaponSelectUI : MonoBehaviour
{
    [Header("武器画像（常に表示するオブジェクト）")]
    [SerializeField] private GameObject knifeOption;
    [SerializeField] private GameObject gunOption;

    [Header("選択中に光らせる枠")]
    [SerializeField] private GameObject knifeHighlight;
    [SerializeField] private GameObject gunHighlight;

    [Header("武器選択UI全体")]
    [SerializeField] private GameObject weaponSelectPanel;

    [Header("光る演出")]
    [SerializeField] private float pulseSpeed = 3f;
    [SerializeField] private float pulseScale = 1.05f;

    private int selectedIndex = 0;
    private bool isSelecting = true;
    private bool isAxisInUse = false;

    private Vector3 knifeOriginalScale;
    private Vector3 gunOriginalScale;

    void Start()
    {
        Time.timeScale = 0f;

        isSelecting = true;
        selectedIndex = 0;

        if (weaponSelectPanel != null)
            weaponSelectPanel.SetActive(true);

        // 武器画像は両方とも常に表示
        if (knifeOption != null)
            knifeOption.SetActive(true);

        if (gunOption != null)
            gunOption.SetActive(true);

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
        // 武器画像は常に表示
        if (knifeOption != null)
            knifeOption.SetActive(true);

        if (gunOption != null)
            gunOption.SetActive(true);

        // 選択中の枠だけ表示
        if (knifeHighlight != null)
            knifeHighlight.SetActive(selectedIndex == 0);

        if (gunHighlight != null)
            gunHighlight.SetActive(selectedIndex == 1);
    }

    void LateUpdate()
    {
        if (!isSelecting) return;

        // 選択中の枠を少し拡大・縮小させて光っているように見せる
        float pulse = 1f + (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f)
            * 0.5f * (pulseScale - 1f);

        if (selectedIndex == 0 && knifeHighlight != null)
        {
            knifeHighlight.transform.localScale =
                knifeOriginalScale * pulse;
        }
        else if (selectedIndex == 1 && gunHighlight != null)
        {
            gunHighlight.transform.localScale =
                gunOriginalScale * pulse;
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

        // 選択した武器をプレイヤーに適用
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
