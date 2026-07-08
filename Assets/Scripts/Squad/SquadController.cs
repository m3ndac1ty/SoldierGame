using System;
using System.Collections.Generic;
using UnityEngine;
using SoldierGame.Core;
using SoldierGame.Combat;
using SoldierGame.Gates;
using SoldierGame.Player;

namespace SoldierGame.Squad
{
    /// <summary>
    /// The heart of the game. Owns the authoritative squad count, drives automatic
    /// forward movement, applies horizontal steering, keeps the visible formation in
    /// sync with the count, and routes gate/hazard effects into count changes.
    /// The number is the source of truth; soldier avatars (capped for performance)
    /// merely visualise it.
    /// </summary>
    public class SquadController : MonoBehaviour
    {
        [Header("Movement")]
        public float runSpeed = 8f;
        public float laneHalfWidth = 4.2f;   // squad centre stays within +/- this X
        public float steerSmoothing = 12f;

        [Header("Formation")]
        public float soldierSpacing = 0.55f;
        public float formationHalfWidth = 3.2f;
        public int maxVisualSoldiers = 60;

        [Header("Contact")]
        public float hazardDamageCooldown = 0.4f;

        public int Count { get; private set; }
        public bool MovementLocked { get; private set; }

        /// <summary>Fired whenever the count changes: (newCount, delta).</summary>
        public event Action<int, int> OnCountChanged;

        private PlayerInputController _input;
        private AutoShooter _shooter;

        private readonly List<Soldier> _active = new List<Soldier>();
        private readonly Stack<Soldier> _inactive = new Stack<Soldier>();
        private readonly List<Vector3> _slots = new List<Vector3>();

        private float _targetX;
        private float _hazardTimer;

        public AutoShooter Shooter => _shooter;

        public void Init(int startCount, PlayerInputController input)
        {
            _input = input;
            _shooter = gameObject.GetComponent<AutoShooter>();
            if (_shooter == null) _shooter = gameObject.AddComponent<AutoShooter>();
            _shooter.Init(this);

            // Kinematic trigger body so gates/hazards can detect the squad cheaply.
            var rb = gameObject.GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            // Deliberately NARROW: gate/lane selection is driven by the squad's
            // centre, so a centred squad only triggers the lane it steers into
            // (not every gate in the row). Visual formation width is separate.
            var box = gameObject.GetComponent<BoxCollider>();
            if (box == null) box = gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 0.6f, 0f);
            box.size = new Vector3(1.2f, 1.2f, 1.2f);

            _targetX = transform.position.x;
            SetCount(startCount, announce: true, snap: true);
        }

        // ------------------------------------------------------------------ update

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

            if (_hazardTimer > 0f) _hazardTimer -= Time.deltaTime;

            // Forward auto-run (locked during the boss fight).
            if (!MovementLocked)
            {
                transform.position += Vector3.forward * (runSpeed * Time.deltaTime);
            }

            // Horizontal steering from drag input, clamped to the road.
            if (_input != null)
            {
                _targetX = Mathf.Clamp(_targetX + _input.HorizontalDelta, -laneHalfWidth, laneHalfWidth);
                var pos = transform.position;
                pos.x = Mathf.Lerp(pos.x, _targetX, steerSmoothing * Time.deltaTime);
                transform.position = pos;
            }
        }

        public void SetMovementLocked(bool locked) => MovementLocked = locked;

        // -------------------------------------------------------------- count logic

        public void ApplyGate(GateType type, float value)
        {
            int newCount = type.Apply(Count, value);
            SetCount(newCount, announce: true, snap: false);
        }

        public void AddSoldiers(int amount)
        {
            SetCount(Count + amount, announce: true, snap: false);
        }

        /// <summary>Removes soldiers from a hazard, respecting a short i-frame window.</summary>
        public void DamageSquad(int amount)
        {
            if (_hazardTimer > 0f) return;
            _hazardTimer = hazardDamageCooldown;

            SetCount(Count - amount, announce: true, snap: false);
            EffectsManager.Instance?.SpawnFloatingText("-" + amount, HeadPosition(), ColorPalette.GateBad, 0.9f);
            EffectsManager.Instance?.AddTrauma(0.25f);
        }

        private void SetCount(int newCount, bool announce, bool snap)
        {
            newCount = Mathf.Max(0, newCount);
            int delta = newCount - Count;
            Count = newCount;

            SyncVisuals(snap);

            if (announce) OnCountChanged?.Invoke(Count, delta);

            if (Count <= 0 && GameManager.Instance != null && GameManager.Instance.IsPlaying)
                GameManager.Instance.Lose();
        }

        // ------------------------------------------------------------- visuals sync

        private void SyncVisuals(bool snap)
        {
            int target = Mathf.Min(Count, maxVisualSoldiers);

            // Grow: pull from pool or build new soldiers.
            while (_active.Count < target)
            {
                Soldier s = _inactive.Count > 0 ? _inactive.Pop() : Soldier.Build(transform);
                s.gameObject.SetActive(true);
                s.ResetForSpawn();
                _active.Add(s);
            }

            // Shrink: return extras to the pool.
            while (_active.Count > target)
            {
                Soldier s = _active[_active.Count - 1];
                _active.RemoveAt(_active.Count - 1);
                s.gameObject.SetActive(false);
                _inactive.Push(s);
            }

            // Re-assign formation slots.
            FormationManager.GetPositions(_active.Count, soldierSpacing, formationHalfWidth, _slots);
            for (int i = 0; i < _active.Count; i++)
            {
                if (snap) _active[i].SnapTo(_slots[i]);
                else _active[i].SetTargetLocalPosition(_slots[i]);
            }
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>Fills <paramref name="results"/> with muzzle world positions of the front soldiers.</summary>
        public void GetFrontMuzzles(int max, List<Vector3> results)
        {
            results.Clear();
            int n = Mathf.Min(max, _active.Count);
            for (int i = 0; i < n; i++)
                results.Add(_active[i].MuzzleWorldPosition);
        }

        /// <summary>A point above the squad, used to anchor floating popups and UI.</summary>
        public Vector3 HeadPosition() => transform.position + Vector3.up * 2.2f;

        public float ForwardZ => transform.position.z;
    }
}
