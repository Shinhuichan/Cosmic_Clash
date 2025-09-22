using UnityEngine;

public class GameManager : SingletonBehaviour<GameManager>
{
    protected override bool IsDontDestroy() => true;

    public enum TurnOrder { PlayerFirst, PlayerSecond }

    [System.Serializable]
    public struct PlayerData
    {
        public bool isFirst;          // 선공 여부
        public bool hasTribe;         // 종족 선택 완료 여부
        public TribeType tribe;       // 선택 종족
    }

    public TurnOrder CurrentTurn { get; private set; } = TurnOrder.PlayerFirst;
    public bool IsTurnDecided { get; private set; } = false;

    public PlayerData human;
    public PlayerData ai;

    /// <summary>가위바위보 결과로 선/후공 결정</summary>
    public void SetTurnByRps(bool playerFirst)
    {
        CurrentTurn = playerFirst ? TurnOrder.PlayerFirst : TurnOrder.PlayerSecond;
        IsTurnDecided = true;

        human.isFirst = playerFirst;
        ai.isFirst    = !playerFirst;

        human.hasTribe = false;
        ai.hasTribe    = false;

        Debug.Log($"[GM] Turn decided → {(playerFirst ? "Player FIRST" : "Player SECOND")}");
    }

    public void SetHumanTribe(TribeType tribe)
    {
        human.tribe = tribe;
        human.hasTribe = true;
        Debug.Log($"[GM] Human tribe = {tribe}");
    }

    public void SetAITribe(TribeType tribe)
    {
        ai.tribe = tribe;
        ai.hasTribe = true;
        Debug.Log($"[GM] AI tribe = {tribe}");
    }

    public bool IsTribeSelectable(TribeType t)
    {
        // 이미 누가 골랐다면 중복 선택 불가
        if (human.hasTribe && human.tribe == t) return false;
        if (ai.hasTribe && ai.tribe == t) return false;
        return true;
    }
}
