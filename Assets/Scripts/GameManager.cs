using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Visitor Setup")]
    public Visitor visitorPrefab;
    public Transform spawnPoint;
    public Transform cornerPoint;
    public Transform deskPoint;
    public List<PersonData> possiblePeople = new List<PersonData>();

    [Header("Door Paths")]
    public Transform allowDoorMidPoint;
    public Transform allowDoorPoint;
    public Transform denyDoorMidPoint;
    public Transform denyDoorPoint;

    [Header("ID Card Setup")]
    public IDCard idCardPrefab;
    public Transform cardSpawnPoint;
    public Transform cardInsertPoint;
    public Vector3 cardRotationOffset;

    [Header("Game State")]
    public int score;
    public int processedCount;

    public GameOverUI gameOverUI;

    [Tooltip("Set this to 5 or 6 for your game-over limit.")]
    public int maxVisitors = 6;

    // ✅ Tutorial win condition
    [Header("Tutorial Win Condition")]
    public bool tutorialMode = false;
    [Tooltip("Scene name to load after tutorial completes.")]
    public string mainMenuSceneName = "MainMenu";

    private Visitor _currentVisitor;
    private IDCard _currentCard;
    private bool _awaitingDecision;
    private bool _cardInserted;

    // when true, we end AFTER the current visitor exits
    private bool _endAfterExit;

    [Header("UI")]
    public UIManager uiManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        Debug.Log("GameManager Awake");
    }

    private void Start()
    {
        score = 0;
        processedCount = 0;
        _currentVisitor = null;
        _currentCard = null;
        _awaitingDecision = false;
        _cardInserted = false;
        _endAfterExit = false;

        Debug.Log("GameManager Start - calling SpawnNextVisitor");
        SpawnNextVisitor();
    }

    public void InteractWithMainPC()
    {
        Debug.Log("GameManager: InteractWithMainPC called.");

        if (_currentVisitor == null || _currentCard == null)
        {
            Debug.Log("GameManager: No current visitor or card yet.");
            return;
        }

        if (!_cardInserted)
        {
            InsertCurrentCard();
        }
        else
        {
            ShowCardOnMonitor();
        }
    }

    public void SpawnNextVisitor()
    {
        Debug.Log("SpawnNextVisitor called. processedCount = " + processedCount);

        // do NOT end the game here anymore.
        if (processedCount >= maxVisitors)
        {
            Debug.Log("SpawnNextVisitor called but max already reached; ignoring.");
            return;
        }

        _awaitingDecision = false;
        _cardInserted = false;

        if (_currentCard != null)
        {
            Destroy(_currentCard.gameObject);
            _currentCard = null;
        }

        if (uiManager != null)
        {
            uiManager.HideCardPanel();
        }

        if (possiblePeople == null || possiblePeople.Count == 0)
        {
            Debug.LogError("GameManager: No possiblePeople assigned, cannot spawn visitor.");
            return;
        }

        if (visitorPrefab == null || spawnPoint == null)
        {
            Debug.LogError("GameManager: Missing visitorPrefab or spawnPoint, cannot spawn visitor.");
            return;
        }

        PersonData chosenPerson = possiblePeople[Random.Range(0, possiblePeople.Count)];
        Debug.Log("Chosen person: " + chosenPerson.personName);

        _currentVisitor = Instantiate(visitorPrefab, spawnPoint.position, Quaternion.identity);
        _currentVisitor.trueIdentity = chosenPerson;

        if (cornerPoint != null && deskPoint != null)
        {
            _currentVisitor.SetPath(new Transform[] { cornerPoint, deskPoint }, Visitor.FinishNotify.ArrivedAtDesk);
        }
        else if (deskPoint != null)
        {
            _currentVisitor.SetPath(new Transform[] { deskPoint }, Visitor.FinishNotify.ArrivedAtDesk);
        }
        else
        {
            Debug.LogWarning("GameManager: No deskPoint set, visitor will not move.");
        }

        bool cardCorrect = Random.value > 0.5f;
        _currentVisitor.cardIsCorrect = cardCorrect;
        _currentVisitor.cardIdentity = GenerateCardIdentity(chosenPerson, cardCorrect);
    }

    private PersonData GenerateCardIdentity(PersonData trueIdentity, bool cardCorrect)
    {
        if (cardCorrect)
            return trueIdentity;

        PersonData randomOther = trueIdentity;
        int safety = 0;
        while (randomOther == trueIdentity && safety < 10)
        {
            randomOther = possiblePeople[Random.Range(0, possiblePeople.Count)];
            safety++;
        }
        return randomOther;
    }

    public void OnVisitorArrived(Visitor v)
    {
        Debug.Log("Visitor arrived at desk.");

        if (idCardPrefab != null && cardSpawnPoint != null)
        {
            _currentCard = Instantiate(
                idCardPrefab,
                cardSpawnPoint.position,
                cardSpawnPoint.rotation
            );

            if (cardRotationOffset != Vector3.zero)
            {
                _currentCard.transform.rotation =
                    Quaternion.Euler(cardRotationOffset) * _currentCard.transform.rotation;
            }

            _currentCard.cardData = _currentVisitor.cardIdentity;
        }
        else
        {
            Debug.LogWarning("GameManager: Missing idCardPrefab or cardSpawnPoint, cannot spawn card.");
        }
    }

    // called when a visitor finishes the DOOR path
    public void OnVisitorExited(Visitor v)
    {
        Debug.Log("Visitor exited through door endpoint.");

        if (v != null)
            Destroy(v.gameObject);

        // If that was the last visitor, end game NOW
        if (_endAfterExit)
        {
            // ✅ Tutorial win: load main menu instead of game over
            if (tutorialMode)
            {
                Debug.Log("[Tutorial] Completed. Loading Main Menu: " + mainMenuSceneName);
                Time.timeScale = 1f;
                SceneManager.LoadScene(mainMenuSceneName);
                return;
            }

            EndGame();
        }
        else
        {
            // otherwise spawn the next one normally
            SpawnNextVisitor();
        }
    }

    private void InsertCurrentCard()
    {
        _cardInserted = true;

        if (_currentCard != null)
        {
            if (cardInsertPoint != null)
            {
                _currentCard.transform.position = cardInsertPoint.position;
                _currentCard.transform.rotation = cardInsertPoint.rotation;

                if (cardRotationOffset != Vector3.zero)
                {
                    _currentCard.transform.rotation =
                        Quaternion.Euler(cardRotationOffset) * _currentCard.transform.rotation;
                }
            }
            else
            {
                _currentCard.gameObject.SetActive(false);
            }
        }

        ShowCardOnMonitor();
        _awaitingDecision = true;
    }

    private void ShowCardOnMonitor()
    {
        if (uiManager != null && _currentVisitor != null)
        {
            uiManager.ShowCard(_currentVisitor.cardIdentity);
        }
    }

    public void PlayerChoseAllow()
    {
        if (!_awaitingDecision) return;
        ResolveDecision(true);
    }

    public void PlayerChoseDeny()
    {
        if (!_awaitingDecision) return;
        ResolveDecision(false);
    }

    private void ResolveDecision(bool playerAllowed)
    {
        _awaitingDecision = false;

        bool shouldAllow = _currentVisitor.cardIsCorrect;
        bool playerCorrect = (playerAllowed == shouldAllow);

        if (playerCorrect)
        {
            score++;
            uiManager.ShowResultText("Correct", true);
        }
        else
        {
            uiManager.ShowResultText("Incorrect", false);
        }

        processedCount++;
        uiManager.UpdateScore(score, processedCount, maxVisitors);

        // If that was the last visitor, we will end AFTER they exit the door path.
        _endAfterExit = (processedCount >= maxVisitors);

        // Send visitor out and notify when they reach the door endpoint
        if (_currentVisitor != null)
        {
            if (playerAllowed)
            {
                if (allowDoorMidPoint != null && allowDoorPoint != null)
                    _currentVisitor.SetPath(
                        new Transform[] { allowDoorMidPoint, allowDoorPoint },
                        Visitor.FinishNotify.ExitedThroughDoor
                    );
                else if (allowDoorPoint != null)
                    _currentVisitor.SetPath(
                        new Transform[] { allowDoorPoint },
                        Visitor.FinishNotify.ExitedThroughDoor
                    );
            }
            else
            {
                if (denyDoorMidPoint != null && denyDoorPoint != null)
                    _currentVisitor.SetPath(
                        new Transform[] { denyDoorMidPoint, denyDoorPoint },
                        Visitor.FinishNotify.ExitedThroughDoor
                    );
                else if (denyDoorPoint != null)
                    _currentVisitor.SetPath(
                        new Transform[] { denyDoorPoint },
                        Visitor.FinishNotify.ExitedThroughDoor
                    );
            }
        }

        // Next spawn / end happens when the visitor reaches the door endpoint.
    }

    public PersonData GetCurrentVisitorData()
    {
        return _currentVisitor != null ? _currentVisitor.trueIdentity : null;
    }

    public PersonData FindPersonByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || possiblePeople == null)
            return null;

        string query = name.Trim().ToLowerInvariant();

        foreach (var person in possiblePeople)
        {
            if (person == null || string.IsNullOrWhiteSpace(person.personName))
                continue;

            string candidate = person.personName.Trim().ToLowerInvariant();

            if (candidate == query || candidate.Contains(query))
                return person;
        }

        Debug.Log($"[GameManager] No match for '{name}' in possiblePeople.");
        return null;
    }

    private void EndGame()
    {
        Debug.Log("EndGame called");

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver(maxVisitors, score);
        }
    }
}
