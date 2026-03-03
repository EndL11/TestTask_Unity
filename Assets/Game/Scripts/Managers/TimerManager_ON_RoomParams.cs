using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace Managers
{
    using System.Collections;
    using UI;
    using UnityEngine.Events;
    using Hashtable = ExitGames.Client.Photon.Hashtable;

    public class TimerManager_ON_RoomParams : MonoBehaviourPunCallbacks
    {
        public static TimerManager_ON_RoomParams Instance;

        [SerializeField] private GameConfig config;
        [SerializeField] private TimerUI timerUI;

        private double turnEndTime;
        private bool timerRunning;

        private UnityEvent onTimerFinished = new();

        private Coroutine timerCoro;


        private void Awake()
        {
            Instance = this;
        }

        #region Core

        public void StartTurn()
        {
            if (!PhotonNetwork.IsMasterClient)
                return;

            double endTime = PhotonNetwork.Time + config.TURN_DURATION;

            Hashtable props = new Hashtable
            {
                { RoomKeys.TurnEndTime, endTime },
                { RoomKeys.TurnActive, true }
            };

            PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        }

        private IEnumerator TimerCoroutine()
        {
            var awaiter = new WaitForSeconds(1f);

            double remaining = turnEndTime - PhotonNetwork.Time;

            while (remaining > 0)
            {
                if (PhotonNetwork.IsMasterClient)
                {
                    OnTurnExpired();
                }

                timerUI.SetTime((float)Mathf.Max(0, (float)remaining));

                remaining -= 1f;

                yield return awaiter;
            }

            timerRunning = false;
        }

        private void OnTurnExpired()
        {
            Hashtable props = new Hashtable
            {
                { RoomKeys.TurnActive, false }
            };

            PhotonNetwork.CurrentRoom.SetCustomProperties(props);

            timerRunning = false;
            // moving to next player and next turn
            onTimerFinished?.Invoke();
        }

        #endregion

        #region Room Sync

        public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            if (propertiesThatChanged.ContainsKey(RoomKeys.TurnEndTime))
            {
                turnEndTime = (double)propertiesThatChanged[RoomKeys.TurnEndTime];
            }

            if (propertiesThatChanged.ContainsKey(RoomKeys.TurnActive))
            {
                timerRunning = (bool)propertiesThatChanged[RoomKeys.TurnActive];

                if (timerCoro != null)
                    StopCoroutine(timerCoro);

                if (timerRunning)
                {
                    timerCoro = StartCoroutine(TimerCoroutine());
                }
            }
        }

        #endregion

        #region Master Migration

        public override void OnMasterClientSwitched(Player newMasterClient)
        {

        }

        #endregion
    }
}