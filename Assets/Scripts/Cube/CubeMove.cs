using System.Collections.Generic;
using UnityEngine;

// 各種輸入與動畫共用的世界面記號。
public static class CubeMove
{
    public static readonly string[] AllMoves = { "U", "U'", "D", "D'", "L", "L'",
                                                 "R", "R'", "F", "F'", "B", "B'" };
    public const string Faces = "UDLRFB";
    static readonly Vector3[] Normals = { Vector3.up,    Vector3.down, Vector3.left,
                                          Vector3.right, Vector3.back, Vector3.forward };

    public static char FaceOf(string move) => move[0];
    public static bool IsPrime(string move) => move.Length == 2 && move[1] == '\'';
    public static string Make(char face, bool prime) => face + (prime ? "'" : "");
    public static string Inverse(string move) => Make(FaceOf(move), !IsPrime(move));
    public static Vector3 FaceNormal(char face) => Normals[Faces.IndexOf(face)];

    public static int AxisOf(string move)
    {
        var v = FaceNormal(FaceOf(move));
        return v.x != 0 ? 0 : v.y != 0 ? 1 : 2;
    }

    public static char FaceFromNormal(Vector3 n)
    {
        // 取內積最大的方向，排除旋轉造成的微小浮點誤差。
        int best = 0;
        for (int i = 1; i < Normals.Length; i++)
            if (Vector3.Dot(n, Normals[i]) > Vector3.Dot(n, Normals[best]))
                best = i;
        return Faces[best];
    }

    public static List<string> ParseFormula(string formula)
    {
        var moves = new List<string>();
        foreach (var token in formula.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries))
        {
            if (System.Array.IndexOf(AllMoves, token) >= 0)
                moves.Add(token);
            else if (token.Length == 2 && token[1] == '2' && Faces.IndexOf(token[0]) >= 0)
            {
                moves.Add(token[0].ToString());
                moves.Add(token[0].ToString());
            }
        }
        return moves;
    }
}
