using System.Collections;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UIElements;

public class HealthBarController : MonoBehaviour
{
    private CharacterBase currentCharacter;
    private Player player;
    [Header(header: "Elements")]
    public Transform healthBarTransform;
    private UIDocument healthBarDocument;
    private ProgressBar healthBar;
    private VisualElement defenseElement;
    private Label defenseAmountLabel;
    public VisualElement buffElement;
    private Label buffRound;
    [Header(header: "buff sprite")]
    public Sprite buffSprite;
    public Sprite debuffSprite;
    private Enemy enemy;
    private VisualElement intentSprite;
    private Label intentAmount;
    
    // 效果元素
    private VisualElement effectContainer;
    private VisualElement wuyanghuxiElement;
    private VisualElement gaoerjitiElement;
    private VisualElement neizhiwangElement;
    private VisualElement xianlitiElement;
    private VisualElement xibaomoElement;
    private VisualElement linzhiElement;
    private VisualElement xibaoheElement;
    private VisualElement youyanghuxiElement;
    private VisualElement hetangtiElement;
    private VisualElement yishangElement;
    private VisualElement zhongduElement;
    private VisualElement bacteriophageElement;
    private VisualElement hivElement;
    private VisualElement danbaizhiyunshuElement;
    
    private void Awake()
    {
        currentCharacter = GetComponent<CharacterBase>();
        player = GetComponent<Player>();
        enemy = GetComponent<Enemy>();
        
    }
    private void OnEnable()
    {
        InitHealthBar();
    }
    private void MoveToWorldPosition(VisualElement element,Vector3 worldPosition,Vector2 size)
    {
        Rect rect = RuntimePanelUtils.CameraTransformWorldToPanelRect(element.panel, worldPosition, size, Camera.main);
        element.transform.position = rect.position;
    }
    [ContextMenu(itemName:"Get UI Position")]
    public void InitHealthBar()
    {
        healthBarDocument = GetComponent<UIDocument>();
        if (healthBarDocument == null)
        {
            Debug.LogError("HealthBarDocument is null!");
            return;
        }
        
        healthBar = healthBarDocument.rootVisualElement.Q<ProgressBar>(name: "HealthBar");
        if (healthBar == null)
        {
            Debug.LogError("HealthBar is null!");
            return;
        }
        
        // 确保HealthBar默认显示
        healthBar.style.display = DisplayStyle.Flex;
        healthBar.highValue = currentCharacter.MaxHp;
        MoveToWorldPosition(healthBar, healthBarTransform.position, Vector2.zero);

        defenseElement = healthBar.Q<VisualElement>("Defense");
        if (defenseElement != null)
        {
            defenseAmountLabel = defenseElement.Q<Label>(name: "DefenseAmount");
            defenseElement.style.display = DisplayStyle.None;
        }

        buffElement= healthBar.Q<VisualElement>(name: "Buff");
        if (buffElement != null)
        {
            buffRound = buffElement.Q<Label>(name: "BuffRound");
            buffElement.style.display = DisplayStyle.None;
        }

        intentSprite = healthBar.Q<VisualElement>(name: "Intent");
        if (intentSprite != null)
        {
            intentAmount = healthBar.Q<Label>(name: "IntentAmount");
            intentSprite.style.display = DisplayStyle.None;
        }
        
        // 初始化效果容器和效果元素
        effectContainer = healthBar.Q<VisualElement>(name: "effectContainer");
        if (effectContainer != null)
        {
            wuyanghuxiElement = effectContainer.Q<VisualElement>(name: "wuyanghuxi");
            gaoerjitiElement = effectContainer.Q<VisualElement>(name: "gaoerjiti");
            neizhiwangElement = effectContainer.Q<VisualElement>(name: "neizhiwang");
            xianlitiElement = effectContainer.Q<VisualElement>(name: "xianliti");
            xibaomoElement = effectContainer.Q<VisualElement>(name: "xibaomo");
            linzhiElement = effectContainer.Q<VisualElement>(name: "linzhi");
            xibaoheElement = effectContainer.Q<VisualElement>(name: "xibaohe");
            youyanghuxiElement = effectContainer.Q<VisualElement>(name: "youyanghuxi");
            hetangtiElement = effectContainer.Q<VisualElement>(name: "hetangti");
            yishangElement = effectContainer.Q<VisualElement>(name: "yishang");
            zhongduElement = effectContainer.Q<VisualElement>(name: "zhongdu");
            bacteriophageElement = effectContainer.Q<VisualElement>(name: "bacteriophage");
            hivElement = effectContainer.Q<VisualElement>(name: "hiv");
            danbaizhiyunshuElement = effectContainer.Q<VisualElement>(name: "danbaizhiyunshu");
        }
    }

    public void Update()
    {
        UpdateHealthBar();
    }

    public void UpdateHealthBar()
    {
        if (currentCharacter.isDead)
        {
            if (healthBar != null)
            {
                healthBar.style.display = DisplayStyle.None;
            }
            return;
        }
        if(healthBar != null){
            // 确保HealthBar始终显示
            healthBar.style.display = DisplayStyle.Flex;
            
            healthBar.highValue = currentCharacter.MaxHp;
            healthBar.title = $"{currentCharacter.CurrentHP}/{currentCharacter.MaxHp}";
            healthBar.value = currentCharacter.CurrentHP;

            healthBar.RemoveFromClassList(className: "highHealth");
            healthBar.RemoveFromClassList(className: "mediumHealth");
            healthBar.RemoveFromClassList(className: "lowHealth");

            var percentage = (float)currentCharacter.CurrentHP / (float)currentCharacter.MaxHp;
            if (percentage < 0.3f)
            {
                healthBar.AddToClassList(className: "lowHealth");
            }
            else if (percentage < 0.6f)
            {
                healthBar.AddToClassList(className: "mediumHealth");
            }
            else
            {
                healthBar.AddToClassList(className: "highHealth");
            }

            // 防御显示
            if (defenseElement != null && defenseAmountLabel != null)
            {
                defenseElement.style.display = currentCharacter.defense.currentValue > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                defenseAmountLabel.text = currentCharacter.defense.currentValue.ToString();
            }

            // buff显示
            if (buffElement != null && buffRound != null)
            {
                buffElement.style.display = currentCharacter.buffRound.currentValue > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                buffRound.text = currentCharacter.buffRound.currentValue.ToString();
                buffElement.style.backgroundImage = currentCharacter.baseStrength > 1 ? new StyleBackground(buffSprite) : new StyleBackground(debuffSprite);
            }
            
            // 效果显示
            if (player != null)
            {
                // 无氧呼吸
                if (wuyanghuxiElement != null)
                {
                    wuyanghuxiElement.style.display = player.anaerobicDuration > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var wuyanghuxiLabel = wuyanghuxiElement.Q<Label>(name: "BuffRound");
                    if (wuyanghuxiLabel != null)
                    {
                        wuyanghuxiLabel.text = player.anaerobicDuration.ToString();
                    }
                }
                
                // 检查是否有下回合防御效果
                bool hasNextTurnDefense = false;
                foreach (var effect in player.delayedEffects)
                {
                    if (effect.targetTurn == player.turnCounter + 1)
                    {
                        hasNextTurnDefense = true;
                        break;
                    }
                }
                
                // 高尔基体：当有高尔基体效果且有下回合防御效果时显示
                if (gaoerjitiElement != null)
                {
                    bool showGolgi = player.hasGolgiEffect && hasNextTurnDefense;
                    gaoerjitiElement.style.display = showGolgi ? DisplayStyle.Flex : DisplayStyle.None;
                    var gaoerjitiLabel = gaoerjitiElement.Q<Label>(name: "BuffRound");
                    if (gaoerjitiLabel != null)
                    {
                        // 显示为1，表示下回合获得防御
                        gaoerjitiLabel.text = "1";
                    }
                }
                
                // 内质网：当有内质网效果且有下回合防御效果时显示
                if (neizhiwangElement != null)
                {
                    bool showER = player.hasEndoplasmicReticulumEffect && hasNextTurnDefense;
                    neizhiwangElement.style.display = showER ? DisplayStyle.Flex : DisplayStyle.None;
                    var neizhiwangLabel = neizhiwangElement.Q<Label>(name: "BuffRound");
                    if (neizhiwangLabel != null)
                    {
                        // 显示为1，表示下回合获得防御
                        neizhiwangLabel.text = "1";
                    }
                }
                
                // 线粒体
                if (xianlitiElement != null)
                {
                    xianlitiElement.style.display = player.mitochondriaDuration > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var xianlitiLabel = xianlitiElement.Q<Label>(name: "BuffRound");
                    if (xianlitiLabel != null)
                    {
                        xianlitiLabel.text = player.mitochondriaDuration.ToString();
                    }
                }
                
                // 细胞膜
                if (xibaomoElement != null)
                {
                    // 细胞膜效果只在特定条件下显示，而不是根据防御值
                    // 暂时隐藏，需要根据具体的细胞膜效果逻辑来显示
                    xibaomoElement.style.display = DisplayStyle.None;
                }
                
                // 磷脂
                if (linzhiElement != null)
                {
                    // 暂时隐藏磷脂效果，因为Player.cs中没有定义phospholipidCount属性
                    linzhiElement.style.display = DisplayStyle.None;
                }
                
                // 细胞核
                if (xibaoheElement != null)
                {
                    // 当有氧呼吸激活时不显示细胞核图标
                    bool showNucleus = player.turnDamageMultiplier > 1 && player.aerobicDuration == 0;
                    xibaoheElement.style.display = showNucleus ? DisplayStyle.Flex : DisplayStyle.None;
                    var xibaoheLabel = xibaoheElement.Q<Label>(name: "BuffRound");
                    if (xibaoheLabel != null)
                    {
                        xibaoheLabel.text = player.turnDamageMultiplier.ToString();
                    }
                }
                
                // 有氧呼吸
                if (youyanghuxiElement != null)
                {
                    youyanghuxiElement.style.display = player.aerobicDuration > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var youyanghuxiLabel = youyanghuxiElement.Q<Label>(name: "BuffRound");
                    if (youyanghuxiLabel != null)
                    {
                        youyanghuxiLabel.text = player.aerobicDuration.ToString();
                    }
                }
                
                // 核糖体
                if (hetangtiElement != null)
                {
                    // 核糖体效果显示逻辑
                    // 使用Player类中新增的hasRibosomeEffect属性来判断
                    hetangtiElement.style.display = player.hasRibosomeEffect ? DisplayStyle.Flex : DisplayStyle.None;
                    var hetangtiLabel = hetangtiElement.Q<Label>(name: "BuffRound");
                    if (hetangtiLabel != null)
                    {
                        hetangtiLabel.text = player.ribosomeTurns.ToString();
                    }
                }
                
                // 易伤
                if (yishangElement != null)
                {
                    yishangElement.style.display = player.vulnerabilityDuration > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var yishangLabel = yishangElement.Q<Label>(name: "BuffRound");
                    if (yishangLabel != null)
                    {
                        yishangLabel.text = player.vulnerabilityDuration.ToString();
                    }
                }
                
                // 中毒
                if (zhongduElement != null)
                {
                    zhongduElement.style.display = player.poisonStacks > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var zhongduLabel = zhongduElement.Q<Label>(name: "BuffRound");
                    if (zhongduLabel != null)
                    {
                        zhongduLabel.text = player.poisonStacks.ToString();
                    }
                }
                
                // 蛋白质运输
                if (danbaizhiyunshuElement != null)
                {
                    danbaizhiyunshuElement.style.display = player.regenDefenseDuration > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                    var danbaizhiyunshuLabel = danbaizhiyunshuElement.Q<Label>(name: "BuffRound");
                    if (danbaizhiyunshuLabel != null)
                    {
                        danbaizhiyunshuLabel.text = player.regenDefenseDuration.ToString();
                    }
                }
            }
            
            // 敌人效果显示
            if (enemy != null)
            {
                // 噬菌体效果
                if (bacteriophageElement != null)
                {
                    // 检查敌人是否是噬菌体
                    Bacteriophage bacteriophage = enemy as Bacteriophage;
                    if (bacteriophage != null)
                    {
                        // 噬菌体效果：复制计数
                        bool hasPhageEffect = bacteriophage.replicationCount > 0;
                        bacteriophageElement.style.display = hasPhageEffect ? DisplayStyle.Flex : DisplayStyle.None;
                        var bacteriophageLabel = bacteriophageElement.Q<Label>(name: "BuffRound");
                        if (bacteriophageLabel != null)
                        {
                            // 显示噬菌体的复制计数
                            bacteriophageLabel.text = bacteriophage.replicationCount.ToString();
                        }
                    }
                    else
                    {
                        bacteriophageElement.style.display = DisplayStyle.None;
                    }
                }
                
                // HIV效果
                if (hivElement != null)
                {
                    // 检查敌人是否是HIV
                    HIV hiv = enemy as HIV;
                    if (hiv != null)
                    {
                        // HIV效果：免疫抑制计数
                        bool hasHIVEffect = hiv.immuneSuppressionCount > 0;
                        hivElement.style.display = hasHIVEffect ? DisplayStyle.Flex : DisplayStyle.None;
                        var hivLabel = hivElement.Q<Label>(name: "BuffRound");
                        if (hivLabel != null)
                        {
                            // 显示HIV的免疫抑制计数
                            hivLabel.text = hiv.immuneSuppressionCount.ToString();
                        }
                    }
                    else
                    {
                        hivElement.style.display = DisplayStyle.None;
                    }
                }
            }
        }
    }

    /// <summary>
    /// 敌人回合开始时
    /// </summary>
    public void SetIntentElement()
    {
        intentSprite.style.display = DisplayStyle.Flex;
        intentSprite.style.backgroundImage = new StyleBackground(enemy.currentAction.intentSprite);

        //判断是否要计算
        var value = enemy.currentAction.effect.value;
        if (enemy.currentAction.effect.GetType() == typeof(DamageEffect))
        {
            value = (int)Mathf.Round(enemy.currentAction.effect.value * enemy.baseStrength);
        }

        intentAmount.text = value.ToString();
    }

    /// <summary>
    /// 敌人回合结束后
    /// </summary>
    public void HideIntentElement()
    {
        intentSprite.style.display = DisplayStyle.None;
    }
}
