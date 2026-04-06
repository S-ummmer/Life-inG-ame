using UnityEngine;
using System.Collections.Generic;
using DreamFarm.Data;

namespace DreamFarm.Systems.Farm
{
    /// <summary>
    /// 动物管理器 - 管理农场中的所有动物
    /// </summary>
    public class AnimalManager : MonoBehaviour
    {
        private static AnimalManager _instance;
        public static AnimalManager Instance => _instance;

        [Header("设置")]
        public Animal animalPrefab;
        public Transform animalsParent;

        private List<Animal> _animals = new List<Animal>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        public void AddAnimal(AnimalData animalData, Vector3 position)
        {
            if (animalPrefab == null)
            {
                Debug.LogError("Animal Prefab 未设置!");
                return;
            }

            Animal animal = Instantiate(animalPrefab, position, Quaternion.identity, animalsParent);
            animal.Initialize(animalData);
            _animals.Add(animal);

            Debug.Log($"添加动物：{animalData.displayName}");
        }

        public void OnAnimalClicked(Animal animal)
        {
            animal.Interact();
        }

        public void FeedAllAnimals()
        {
            foreach (var animal in _animals)
            {
                animal.Feed();
            }
        }

        public Animal GetAnimalByIndex(int index)
        {
            if (index >= 0 && index < _animals.Count)
            {
                return _animals[index];
            }
            return null;
        }
    }
}
