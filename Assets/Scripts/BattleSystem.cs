using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public enum BattleState { EXPLORATION, START, PLAYERTURN, ENEMYTURN, WON, LOST}

public class BattleSystem : MonoBehaviour
{
    [HideInInspector] public GameObject playerObject;
    [HideInInspector] public GameObject enemyObject;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    Unit playerUnit;
    Unit enemyUnit;

    public TextMeshProUGUI dialogueText;

    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public BattleState state;

    private bool battleStarted;

    [SerializeField] private Camera explorationCamera;
    [SerializeField] private Camera battleCamera;

    [SerializeField] private GameObject battleCanvas;

    private Vector3 playerPreviousPosition;
    private Quaternion playerPreviousRotation;

    public void StartBattle(GameObject player, GameObject enemy)
    {
        if (battleStarted) return;
        battleStarted = true;

        playerObject = player;
        enemyObject = enemy;

        playerPreviousPosition = player.transform.position;
        playerPreviousRotation = player.transform.rotation;

        battleCanvas.SetActive(true);

        battleCamera.enabled = true;
        explorationCamera.enabled = false;

        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }
    IEnumerator SetupBattle()
    {
        playerObject.transform.position = playerBattleStation.position;
        playerObject.transform.rotation = playerBattleStation.rotation;

        enemyObject.transform.position = enemyBattleStation.position;
        enemyObject.transform.rotation = enemyBattleStation.rotation;

        playerUnit = playerObject.GetComponent<Unit>();
        enemyUnit = enemyObject.GetComponent<Unit>();

        dialogueText.text = "A wild " + enemyUnit.unitName + " approaches...";

        playerHUD.SetHUD(playerUnit);
        enemyHUD.SetHUD(enemyUnit);

        yield return new WaitForSeconds(2f);

        state = BattleState.PLAYERTURN;
        PlayerTurn();
    }
    void PlayerTurn()
    {
        dialogueText.text = "Choose an action:";
    }

    IEnumerator PlayerHeal()
    {
        playerUnit.Heal(5);

        playerHUD.SetHP(playerUnit.currentHP);
        dialogueText.text = "You feel renewed strength!";

        yield return new WaitForSeconds(2f);

        state = BattleState.ENEMYTURN;
        StartCoroutine(EnemyTurn());
    }

    IEnumerator PlayerAttack()
    {
        bool isDead = enemyUnit.TakeDamage(playerUnit.damage);

        enemyHUD.SetHP(enemyUnit.currentHP);

        dialogueText.text = "The attack is successful!";

        yield return new WaitForSeconds(2f);

        if (isDead)
        {
            state = BattleState.WON;
            EndBattle();
        }
        else
        {
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator EnemyTurn()
    {
        dialogueText.text = enemyUnit.unitName + " attacks!";

        yield return new WaitForSeconds(1f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.damage);

        playerHUD.SetHP(playerUnit.currentHP);

        yield return new WaitForSeconds(1f);

        if (isDead)
        {
            state = BattleState.LOST;
            EndBattle();
        }
        else
        {
            state = BattleState.PLAYERTURN;
            PlayerTurn();
        }
    }

    void EndBattle()
    {
        if (state == BattleState.WON)
        {
            dialogueText.text = "You won the battle!";

            Destroy(enemyObject);

            playerObject.transform.position = playerPreviousPosition;
            playerObject.transform.rotation = playerPreviousRotation;

            battleCanvas.SetActive(false);

            battleCamera.enabled = false;
            explorationCamera.enabled = true;

            battleStarted = false;
        }
        else if (state == BattleState.LOST)
        {
            dialogueText.text = "You were defeated.";
        }
    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
        {
            return;
        }
        StartCoroutine(PlayerAttack());
    }
    public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN)
        {
            return;
        }
        StartCoroutine(PlayerHeal());
    }
}
