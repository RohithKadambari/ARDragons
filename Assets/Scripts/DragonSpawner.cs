using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;


public class DragonSpawner : MonoBehaviour
{
    [SerializeField] private GameObject Dragon;
    [SerializeField] private Vector3 Offset;
    private GameObject dragon;
    private ARTrackedImageManager imageManager;
    // Start is called before the first frame update
    void Start()
    {
        imageManager = GetComponent<ARTrackedImageManager>();

        imageManager.trackedImagesChanged += OnImageChanged;

    }

    private void OnImageChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (ARTrackedImage image in args.added)
        {
            dragon = Instantiate(Dragon, image.transform);
            dragon.transform.position += Offset;

        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
