using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

namespace Game.UI
{
    public class SpawnerTimerUI : MonoBehaviour
    {
        [SerializeField] private BoardController _board;
        [SerializeField] private Button _btn;
        [SerializeField] private TextMeshProUGUI _text;

        private void Start()
        {
            _btn.onClick.AddListener(() => StartCoroutine(TimerRoutine()));
            _board.TrySpawnItem(_board.GameConfig.SpawnerItemsChain.Chain[0]);
        }

        private IEnumerator TimerRoutine()
        {
            _btn.interactable = false;
            
            float time = _board.GameConfig.SpawnerTimerDuration; 

            while (time > 0)
            {
                time -= Time.deltaTime;
                _text.text = $"Spawn to {Mathf.CeilToInt(time)}s";
                yield return null;
            }

            var spawnerLvl1 = _board.GameConfig.SpawnerItemsChain.Chain[0];

             if (!_board.TrySpawnItem(spawnerLvl1)) 
            {
                _text.text = "Spawned to limit!";
                yield return new WaitForSeconds(1f);
            }

            _text.text = "Spawned";
            _btn.interactable = true;
        }
    }
}