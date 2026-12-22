using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Hand-ported from the recovered bodies (same order of operations).
public partial class MainMenu
{
    public void RefreshButtons()
    {
        if (!SaveManager.loaded || SaveManager.__field_Instance == null) return;
        var save = SaveManager.__field_Instance;
        if (save.progression == null || save.config == null) return;
        var fresh = new List<GameObject>();
        var meta = save.progression.menuMeta; var prefs = save.config.preferences;
        if (ShowButton(this.btnUnlocks, meta.HasMenuUnlocks()) && !(prefs.hasShownUnlocks)) { prefs.hasShownUnlocks = true; fresh.Add(this.btnUnlocks); }
        if (ShowButton(this.btnQuests, meta.HasMenuQuests()) && !(prefs.hasShownQuests)) { prefs.hasShownQuests = true; fresh.Add(this.btnQuests); }
        if (ShowButton(this.btnShop, meta.HasMenuShop()) && !(prefs.hasShownShop)) { prefs.hasShownShop = true; fresh.Add(this.btnShop); }
        if (ShowButton(this.leaderboards, meta.HasLeaderboards()) && !(prefs.hasShownLeaderboards)) { prefs.hasShownLeaderboards = true; fresh.Add(this.leaderboards); }
        if (ShowButton(this.quickQuests, meta.HasQuickQuests()) && !(prefs.hasShownQuickQuests)) { prefs.hasShownQuickQuests = true; fresh.Add(this.quickQuests); }
        if (fresh.Count > 0 && !this.isAnimating) this.StartCoroutine(this.AnimateNewButtons(fresh));
    }
    private static bool ShowButton(GameObject button, bool shown) { button.SetActive(shown); return shown; }
}
public partial class MenuEnts
{
    public void Start()
    {
        this.ents = new List<MenuEnts.EntData>();
        int count = UnityEngine.Random.Range(1, 7);
        for (int i = 0; i < count; i++)
        {
            Vector3 at = Vector3.Lerp(this.leftPos.position, this.rightPos.position, UnityEngine.Random.value);
            GameObject ent = UnityEngine.Object.Instantiate<GameObject>(this.entPrefab, at, Quaternion.identity);
            float scale = UnityEngine.Random.Range(0.85f, 1.5f);
            ent.transform.localScale = this.entPrefab.transform.localScale * scale;
            ent.transform.position += Vector3.forward * UnityEngine.Random.Range(0f, 50f);
            Animator animator = ent.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play("Walking_Menu", 0, UnityEngine.Random.value);
                animator.speed = UnityEngine.Random.Range(0.85f, 1.15f);
            }
            int dir = UnityEngine.Random.value < 0.5f ? -1 : 1;
            this.FaceDirection(ent.transform, dir);
            this.ents.Add(new MenuEnts.EntData { obj = ent, dir = dir, speed = scale * this.baseSpeed });
        }
        this.entPrefab.SetActive(false);
    }
    public void Update()
    {
        foreach (var ent in this.ents)
        {
            Transform t = ent.obj.transform;
            t.position += Vector3.right * ent.dir * ent.speed * Time.deltaTime;
            if (ent.dir > 0 && t.position.x > this.rightPos.position.x) t.position = new Vector3(this.leftPos.position.x, t.position.y, t.position.z);
            else if (ent.dir < 0 && t.position.x < this.leftPos.position.x) t.position = new Vector3(this.rightPos.position.x, t.position.y, t.position.z);
        }
    }
}
public partial class MyButton
{
    public void SetInteractable(bool interactable)
    {
        this.state = (MyButton.EButtonState)(interactable ? 0 : 1);
        this.RefreshState();
    }
}
public partial class MyButtonNormal
{
    public void SetColor(Color c)
    {
        if (!this.colorInited)
        {
            this.defaultColor = c;
            this.colorInited = true;
            this.hoverColor = Color.LerpUnclamped(c, Color.black, 0.2f);
        }
        this.background.color = c;
    }
}
public partial class MyButtonOffersUtility
{
    public void SetColor(Color c)
    {
        if (!this.colorInited)
        {
            this.defaultColor = c;
            this.colorInited = true;
            this.hoverColor = Color.LerpUnclamped(c, Color.black, 0.2f);
        }
        this.background.color = c;
    }
    public void SetAmount(int n, int price)
    {
        this.t_amount.text = n.ToString();
        this.t_price.text = price > 0 ? string.Format("<sprite name=gold> {0}", price) : "";
        this.cantAfford = n > 0 && (float)price > MyPlayer.Instance.inventory.__field_gold;
        this.disbaledOverlay.SetActive(n <= 0 || this.cantAfford);
        this.GetButton().interactable = true;
        this.t_price.enabled = n > 0;
        this.refreshedAtTime = Time.time;
    }
}
