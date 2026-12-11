using REP2P;
using UnityEngine;

public static class BinaryExtensions
{
    public static void Write(this P2PMessage message, Vector3 value)
    {
        message.Write(value.x);
        message.Write(value.y);
        message.Write(value.z);
    }
    public static Vector3 ReadVector3(this P2PMessage message)
    {
        return new Vector3(message.ReadFloat(), message.ReadFloat(), message.ReadFloat());
    }
    public static void Write(this P2PMessage message, Vector2 value)
    {
        message.Write(value.x);
        message.Write(value.y);
    }
    public static Vector2 ReadVector2(this P2PMessage message)
    {
        return new Vector2(message.ReadFloat(), message.ReadFloat());
    }
    public static void Write(this P2PMessage message, Quaternion value)
    {
        message.Write(value.x);
        message.Write(value.y);
        message.Write(value.z);
        message.Write(value.w);
    }
    public static Quaternion ReadQuaternion(this P2PMessage message)
    {
        return new Quaternion(message.ReadFloat(), message.ReadFloat(), message.ReadFloat(), message.ReadFloat());
    }
}
