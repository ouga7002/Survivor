
using UnityEngine;

public enum SkillRarity
{
    N,
    R,
    SR,
    UR
}

[CreateAssetMenu(
    fileName = "NewSkillData",
    menuName = "Game/Skill Data"
)]
public class SkillData : ScriptableObject
{
    [Header("スキル情報")]
    public string skillId;
    public string skillName;
    public Sprite skillIcon;

    [Header("レアリティ")]
    public SkillRarity rarity = SkillRarity.N;

    [Header("旧ガチャ設定（新方式では未使用）")]
    [Min(0f)]
    public float drawWeight = 1f;
}
