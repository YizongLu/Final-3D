using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] private GameObject _startGameUI;
    [SerializeField] private GameObject _gameOverUI;

    // Add member variables to store references to all of the UI text.
    [SerializeField] private TMP_Text _gameTime;
    [SerializeField] private TMP_Text _commonPointText;
    [SerializeField] private TMP_Text _uncommonPointText;
    [SerializeField] private TMP_Text _rarePointText;
    [SerializeField] private TMP_Text _finalCommonText;
    [SerializeField] private TMP_Text _finalUncommonText;
    [SerializeField] private TMP_Text _finalRareText;
    [SerializeField] private TMP_Text _finalTotalText;

    private int _commonPoints=0;
    private int _uncommonPoints=0;
    private int _rarePoints=0;

    private float _timeRemaining;
    private bool _runGame;


    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void Start()
    {
        SetGameEnabled(false);
        
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            
            // Update the game timer text.
            _gameTime.text="Time: "+(int)_timeRemaining;
            if (_timeRemaining <= 0)
            {
                EndGame();
            }
        }
    }

    // ------------------------------------------------------------------------
    public void StartGame()
    {
        _startGameUI.SetActive(false);
        _gameOverUI.SetActive(false);
        
        SetGameEnabled(true);

        _timeRemaining = _maxTimeSeconds;
        
        // Update the game timer text.
        _gameTime.text="Time: "+(int)_timeRemaining;
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);
        _gameOverUI.SetActive(true);
        _gameTime.text="Time: 0";
        // Update the final score text in the game over UI.
        _finalCommonText.text="common: "+_commonPoints;
        _finalUncommonText.text="uncommon: "+_uncommonPoints;
        _finalRareText.text="rare: "+_rarePoints;
        int _finalscore=_commonPoints+_uncommonPoints*2+_rarePoints*3;
        _finalTotalText.text="Final Score: "+_finalscore;
    }

    // ------------------------------------------------------------------------
    // You don't need to code anything in this method :)
    private void SetGameEnabled(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        _player.enabled = enabled;
        _runGame = enabled;
    }

    public bool IsGameEnabled()
    {
        return _runGame;
    }
    // ------------------------------------------------------------------------
    // Add a paramter to this method to represent the item's rarity.
    public void CollectItem (Rarity _rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (_rarity)
        {
            case Rarity.Common:
                _commonPoints++;break;
            case Rarity.Uncommon:
                _uncommonPoints++;break;
            case Rarity.Rare:
                _rarePoints++;break;
        }

        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    public void RemoveItem (Rarity _rarity)
    {
        // Using a SWITCH STATEMENT,
        // based on the item's rarity, update the appropriate points variable.
        switch (_rarity)
        {
            case Rarity.Common:
                _commonPoints--;break;
            case Rarity.Uncommon:
                _uncommonPoints--;break;
            case Rarity.Rare:
                _rarePoints--;break;
        }
        UpdatePointsText();
    }

    // ------------------------------------------------------------------------
    private void UpdatePointsText()
    {
        // Update your points text.
        _commonPointText.text="common: "+_commonPoints;
        _uncommonPointText.text="uncommon: "+_uncommonPoints;
        _rarePointText.text="rare: "+_rarePoints;
    }
}