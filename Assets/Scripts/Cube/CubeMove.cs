using System.Collections.Generic;
using UnityEngine;

// 各種輸入與動畫共用的世界面記號。
public static class CubeMove
{
    public const string Faces = "UDLRFB";
    public const string Slices = "MES";
    public static readonly string[] OuterMoves = MovesFor(Faces);
    public static readonly string[] AllMoves = MovesFor(Faces + Slices);
    static readonly Vector3[] Normals = { Vector3.up,    Vector3.down, Vector3.left,
                                          Vector3.right, Vector3.back, Vector3.forward };

    public static char FaceOf(string move) => move[0];
    public static bool IsPrime(string move) => move.Length == 2 && move[1] == '\'';
    public static string Make(char face, bool prime) => face + (prime ? "'" : "");
    public static string Inverse(string move) => Make(FaceOf(move), !IsPrime(move));
    public static Vector3 FaceNormal(char face) => Normals[Faces.IndexOf(face)];

    static string[] MovesFor(string layers)
    {
        var moves = new string[2 * layers.Length];
        for (int i = 0; i < layers.Length; i++)
        {
            moves[2 * i] = Make(layers[i], false);
            moves[2 * i + 1] = Make(layers[i], true);
        }
        return moves;
    }

    public static bool IsSlice(char layer) => Slices.IndexOf(layer) >= 0;

    // M、E、S 的正轉方向分別與 L、D、F 相同，三層的座標都是 0。
    public static Vector3 TurnAxis(char layer)
    {
        int index = Slices.IndexOf(layer);
        return FaceNormal(index >= 0 ? "LDF"[index] : layer);
    }

    public static string SliceFromAxis(Vector3 axis)
    {
        foreach (char layer in Slices)
        {
            float dot = Vector3.Dot(axis, TurnAxis(layer));
            if (Mathf.Abs(dot) > 0.5f)
                return Make(layer, dot < 0);
        }
        return null;
    }

    public static int AxisOf(string move)
    {
        var v = TurnAxis(FaceOf(move));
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
            else if (token.Length == 2 && token[1] == '2' && (Faces + Slices).IndexOf(token[0]) >= 0)
            {
                moves.Add(token[0].ToString());
                moves.Add(token[0].ToString());
            }
        }
        return moves;
    }
}
