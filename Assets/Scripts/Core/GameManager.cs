using UnityEngine;
using System;

namespace DreamFarm.Core
{
    /// <summary>
    /// 全局游戏管理器 - 单例模式
    /// 管理全局状态、时间系统、存档管理、事件总线
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        // 游戏状态
        public GameState State { get; private set; } = GameState.MainMenu;

        // 时间系统
        public int CurrentDay { get; private set; } = 1;
        public Season CurrentSeason { get; private set; } = Season.Spring;
        public float CurrentTime { get; private set; } = 8f; // 8:00 AM
        public float TimeScale { get; set; } = 1f; // 1 秒 = 1 分钟游戏时间

        // 事件
        public event Action<int> OnDayChanged;
        public event Action<Season> OnSeasonChanged;
        public event Action<float> OnTimeChanged;
        public event Action<GameState> OnStateChanged;

        public enum GameState
        {
            MainMenu,
            Playing,
            Paused,
            Dialog
        }

        public enum Season
        {
            Spring,
            Summer,
            Fall,
            Winter
        }

        protected virtual void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(this);
        }

        protected virtual void Update()
        {
            if (State == GameState.Playing)
            {
                UpdateTime();
            }
        }

        private void UpdateTime()
        {
            CurrentTime += Time.deltaTime * TimeScale;

            if (CurrentTime >= 24f)
            {
                CurrentTime -= 24f;
                AdvanceDay();
            }

            OnTimeChanged?.Invoke(CurrentTime);
        }

        private void AdvanceDay()
        {
            CurrentDay++;

            // 每 30 天切换季节
            if (CurrentDay % 30 == 1 && CurrentDay > 1)
            {
                AdvanceSeason();
            }

            OnDayChanged?.Invoke(CurrentDay);
        }

        private void AdvanceSeason()
        {
            CurrentSeason++;
            if (CurrentSeason > Season.Winter)
            {
                CurrentSeason = Season.Spring;
            }

            OnSeasonChanged?.Invoke(CurrentSeason);
        }

        public void SetState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(newState);
        }

        public void StartGame()
        {
            State = GameState.Playing;
            OnStateChanged?.Invoke(State);
        }

        public string GetSeasonName() => CurrentSeason.ToString();
        public string GetTimeDisplay() => $"{(int)CurrentTime:D2}:{((int)(CurrentTime * 60) % 60):D2}";
    }
}
