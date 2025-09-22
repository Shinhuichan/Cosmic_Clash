using UnityEngine;

public class RockScissorsPaper : MonoBehaviour
{
    public enum Rps { Rock = 0, Paper = 1, Scissors = 2 }

    [Header("UI Root to hide after decision")]
    [SerializeField] private GameObject rpsUIRoot;

    /// <summary>
    /// 버튼에서 0(바위)/1(보)/2(가위)로 호출
    /// </summary>
    public void PlayerPick(int choiceIndex)
    {
        var player = (Rps)Mathf.Clamp(choiceIndex, 0, 2);

        int outcome;   // 0=무, 1=플레이어 승, 2=AI 승
        Rps ai;
        int tieCount = 0;

        // 무승부가 나오면 같은 플레이어 선택으로 즉시 재경기
        int safety = 0;
        do
        {
            ai = (Rps)Random.Range(0, 3);
            outcome = (3 + (int)player - (int)ai) % 3;
            if (outcome == 0) tieCount++;
            safety++;
        }
        while (outcome == 0 && safety < 32); // 안전장치

        // 결과 처리
        if (outcome == 1)
        {
            // 플레이어 승 → 선공
            GameManager.I.SetTurnByRps(true);
            Debug.Log($"[RPS] Player: {Name(player)} vs AI: {Name(ai)} → Player Win (ties: {tieCount})");
        }
        else if (outcome == 2)
        {
            // AI 승 → 후공
            GameManager.I.SetTurnByRps(false);
            Debug.Log($"[RPS] Player: {Name(player)} vs AI: {Name(ai)} → AI Win (ties: {tieCount})");
        }

        // 승부가 결정됐으면 RPS UI 닫기
        if (rpsUIRoot != null && outcome != 0) rpsUIRoot.SetActive(false);
    }

#region 가위바위보
    public void PickRock() => PlayerPick((int)Rps.Rock);
    public void PickPaper()    => PlayerPick((int)Rps.Paper);
    public void PickScissors() => PlayerPick((int)Rps.Scissors);
#endregion 가위바위보

    private string Name(Rps r) => r switch
    {
        Rps.Rock => "Rock",
        Rps.Paper => "Paper",
        _ => "Scissors"
    };
}