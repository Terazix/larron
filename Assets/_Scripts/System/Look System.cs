using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LookSystem
{
    private int angleMaxLook;
    private float distanceMaxLook;

    private Transform targetLook;
    private Vector3 start;

    private Dictionary<string, Vector3> pointsConeDetection = new();

    public LookSystem(Transform targetLook, int angleMaxLook, float distanceMaxLook, MeshCollider collider, MeshFilter meshFilter)
    {
        this.targetLook = targetLook;
        this.angleMaxLook = angleMaxLook;
        this.distanceMaxLook = distanceMaxLook;

        CreateTriangles();

        Mesh mesh = new Mesh();
        mesh.name = "LookConeMesh";

        start = targetLook.position;

        Vector3[] vertices = new Vector3[]
        {
            targetLook.InverseTransformPoint(start), // 0
            targetLook.InverseTransformPoint(GetPosOfPoint("Right")), // 1
            targetLook.InverseTransformPoint(GetPosOfPoint("Left")), // 2

            targetLook.InverseTransformPoint(GetPosOfPoint("Top")), // 3
            targetLook.InverseTransformPoint(GetPosOfPoint("Bot")), // 4

            targetLook.InverseTransformPoint(GetPosOfPoint("TopRight")), // 5
            targetLook.InverseTransformPoint(GetPosOfPoint("BotRight")), // 6

            targetLook.InverseTransformPoint(GetPosOfPoint("TopLeft")), // 7
            targetLook.InverseTransformPoint(GetPosOfPoint("BotLeft")) // 8

        };

        int[] triangles = new int[]
        {
            // Start - Top - TopRight
            0, 3, 5,

            // Start - TopRight - Right
            0, 5, 1,

            // Start - Right - BotRight
            0, 1, 6,

            // Start - BotRight - Bot
            0, 6, 4,

            // Start - Bot - BotLeft
            0, 4, 8,

            // Start - BotLeft - Left
            0, 8, 2,

            // Start - Left - TopLeft
            0, 2, 7,

            // Start - TopLeft - Top
            0, 7, 3
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        meshFilter.mesh = mesh;

        collider.convex = true;
        collider.isTrigger = true;
        collider.sharedMesh = mesh;
    }

    private Vector3 GetPosOfPoint(string point)
    {
        if (pointsConeDetection.ContainsKey(point))
            return pointsConeDetection[point];

        return Vector3.zero;
    }

    private Vector3 GetPositionByAngle(int dir, float rollRotation)
    {
        float angle = angleMaxLook * dir;

        Quaternion rotationHorizontal = Quaternion.AngleAxis(angle, targetLook.up);
        Quaternion rotationVertical = Quaternion.AngleAxis(rollRotation, targetLook.forward);

        Vector3 direction = rotationVertical * rotationHorizontal * targetLook.forward;


        return targetLook.position + direction.normalized * distanceMaxLook;
    }

    private void CreateTriangle(float rollRotation)
    {
        if (MathF.Abs(rollRotation) > 45)
        {
            pointsConeDetection["Bot"] = GetPositionByAngle(1, rollRotation);
            pointsConeDetection["Top"] = GetPositionByAngle(-1, rollRotation);
        }
        else if (rollRotation == 45)
        {
            pointsConeDetection["TopRight"] = GetPositionByAngle(1, rollRotation);
            pointsConeDetection["BotRight"] = GetPositionByAngle(-1, rollRotation);
        }
        else if (rollRotation == -45)
        {
            pointsConeDetection["TopLeft"] = GetPositionByAngle(1, rollRotation);
            pointsConeDetection["BotLeft"] = GetPositionByAngle(-1, rollRotation);
        }
        else
        {
            pointsConeDetection["Right"] = GetPositionByAngle(1, rollRotation);
            pointsConeDetection["Left"] = GetPositionByAngle(-1, rollRotation);
        }
    }

    private void CreateTriangles()
    {
        CreateTriangle(0f);
        CreateTriangle(90f);

        CreateTriangle(45f);
        CreateTriangle(-45f);
    }
}
