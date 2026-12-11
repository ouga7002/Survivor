
public interface ILevelableSkill
{
    // 現在のレベル
    int CurrentLevel { get; }

    // 最大レベル
    int MaxLevel { get; }

    // レベルアップ
    bool LevelUp();
}
