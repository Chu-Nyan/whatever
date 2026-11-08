using Chunity.Core;
using Chunity.GameSystem.Physics;
using Chunity.Utility;
using System;
using UnityEngine;
using Whatever.Entities.Effect;

namespace Whatever.Entities.Skill
{
    public class Projectile : MonoBehaviour, INyanCollisionProvider
    {
        private const NyanLayer _layer = NyanLayer.Projectile;
        private const int _hitUnityLayer = 0;

        public int ID;
        [SerializeField]
        private MeshFilter _meshFilter;
        private NyanCollider _nyanCollider;
        private ProjectileData _data;
        private int _currentSequence;
        private float _timer;

        public event Action<Projectile> Destroyed;

        public NyanCollider Collider => _nyanCollider;

        public IEffectData[] CurrentEffect => _data.SkillData.SequenceData[_currentSequence].EffectDatas;
        public ProjectileData data => _data;
        public int LogicStep => _currentSequence;

        private void Awake()
        {
            ID = IDGenerator.Next();
            _nyanCollider = NyanColliderFactory.Instance.Create(this, new RectShape(), false, $"Projectile {ID}");
            _nyanCollider.SetInstigatorID(0);
            _data = new();
        }

        private void Update()
        {
            var sequenceData = _data.SkillData.SequenceData;
            _timer += Time.deltaTime;

            if (_timer > sequenceData[_currentSequence].ActiveTime)
            {
                _currentSequence++;
                if (_currentSequence < sequenceData.Length)
                    ChangeShape(_currentSequence);
                else
                {
                    SetActive(false);
                    return;
                }
            }

            transform.position += sequenceData[_currentSequence].Speed * Time.deltaTime * transform.forward;
            _nyanCollider.SetTransform(transform.position.ToVector2XZ(), transform.eulerAngles.y);
        }

        private void OnTriggerEnter(Collider other)
        {
            if ((1 << other.gameObject.layer & _hitUnityLayer) == 0)
                return;

            Debug.Log("환경 오브젝트 충돌");
            SetActive(false);
        }

        public void Setup(int instigatorID, SkillBaseData data, float dmg, int targetFactionMask, NyanLayerMask worldMask)
        {
            _data.Setup(data, new(dmg), targetFactionMask, worldMask);
            _nyanCollider.SetInstigatorID(instigatorID);
            _nyanCollider.SetLayer(_layer, _data.Mask);
            _currentSequence = 0;
            ChangeShape(_currentSequence);
            _nyanCollider.SetTransform(transform.position.ToVector2XZ(), transform.eulerAngles.y);
            _nyanCollider.SetActive(true);
        }

        public void SetActive(bool value)
        {
            if (value == false)
            {
                Destroyed?.Invoke(this);
                Destroyed = null;
            }

            _nyanCollider.SetActive(value);
            gameObject.SetActive(value);
        }

        private void ChangeShape(int step)
        {
            var sequenceData = _data.SkillData.SequenceData[step];
            var shape = ShapeParam.ConvertShape(sequenceData.Hitboxes);
            //_meshFilter.mesh = sequenceData.HitBoxMesh;
            _nyanCollider.SetShape(shape);
            _timer = 0;
        }

        public void SetTarget(Vector3 start, Vector3 dir)
        {
            transform.position = start;
            _timer = 0f;
            transform.rotation = Quaternion.LookRotation(dir);
            _nyanCollider.SetTransform(transform.position.ToVector2XZ(), transform.eulerAngles.y);
        }

        public void OnNyanCollisionEnter(INyanCollisionProvider provider)
        {
            SetActive(false);
        }

        public void OnNyanCollisionExit(INyanCollisionProvider collider)
        {
        }
    }
}
