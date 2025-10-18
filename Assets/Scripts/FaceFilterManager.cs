using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class FaceFilterManager : MonoBehaviour
{
    public ARFaceManager faceManager;

    public Material maskMaterial1;
    public Material maskMaterial2;
    public Material maskMaterial3;

    private Material currentMaterial;

    void Start()
    {
        faceManager.facesChanged += OnFacesChanged;
    }

    void OnDestroy()
    {
        faceManager.facesChanged -= OnFacesChanged;
    }

    private void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        // Apply the current material to any newly detected face
        foreach (var face in args.added)
        {
            if (currentMaterial != null)
                ApplyMaterial(face, currentMaterial);
        }
    }

    public void SetMaskMaterial(Material newMaterial)
    {
        currentMaterial = newMaterial;

        // Apply to all currently tracked faces
        foreach (var face in faceManager.trackables)
        {
            ApplyMaterial(face, newMaterial);
        }
    }

    public void ClearMask()
    {
        currentMaterial = null;

        // Revert to the default material
        foreach (var face in faceManager.trackables)
        {
            var renderer = face.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material = faceManager.facePrefab.GetComponent<MeshRenderer>().sharedMaterial;
            }
        }
    }

    private void ApplyMaterial(ARFace face, Material mat)
    {
        var renderer = face.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.material = mat;
    }
}
