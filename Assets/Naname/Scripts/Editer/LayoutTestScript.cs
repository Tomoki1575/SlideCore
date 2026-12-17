using UnityEngine;

public class LayoutTestScript : MonoBehaviour
{
    [UnityEditor.ShortcutManagement.Shortcut("テスト用レイアウトの表示/非表示切り替え",KeyCode.Space)]
    private void LayoutTest()
    {
        GameObject childGameObject = transform.GetChild(0).gameObject;
        childGameObject.SetActive(!childGameObject.activeSelf);
    }
}
