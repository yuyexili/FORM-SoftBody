using UnityEngine;
using static UnityEngine.Mathf;

namespace Form.Physics
{
 public static class SoftBodyMath
 {
    // Semi-implicit Euler. Frequencies in rad/s, step in seconds.
    public static void Integrate(ref Vector3 position, ref Vector3 velocity,
        Vector3 target, float omega, float dampingRatio, float step, int substeps)
    {
        for (int i = 0; i < substeps; i++)
        {
            velocity += ((target - position) * omega * omega - 2 * omega * dampingRatio * velocity) * step;
            position += velocity * step;
        }
    }

    // Six times the signed volume relative to the origin.
    public static float SignedVolume6(Vector3 a, Vector3 b, Vector3 c)
        => Vector3.Dot(a, Vector3.Cross(b, c));

    public static Vector3 PlaneCorrection(Vector3 normal, float gap, float shell, ref Vector3 velocity)
    {
        if (gap >= shell) return Vector3.zero;
        velocity -= normal * Min(0, Vector3.Dot(velocity, normal));
        return normal * (shell - gap);
    }

    // Closest point test includes edges and triangle interiors, not just simulated vertices.
    public static Vector3 Nearest(Vector3 p,Vector3 a,Vector3 b,Vector3 c){
     Vector3 ab=b-a,ac=c-a,ap=p-a;
     float d1=Vector3.Dot(ab,ap),d2=Vector3.Dot(ac,ap);
     if(d1<=0&&d2<=0)return a;
     Vector3 bp=p-b;float d3=Vector3.Dot(ab,bp),d4=Vector3.Dot(ac,bp);
     if(d3>=0&&d4<=d3)return b;
     float vc=d1*d4-d3*d2;
     if(vc<=0&&d1>=0&&d3<=0)return a+ab*(d1/Max(1e-16f,d1-d3));
     Vector3 cp=p-c;float d5=Vector3.Dot(ab,cp),d6=Vector3.Dot(ac,cp);
     if(d6>=0&&d5<=d6)return c;
     float vb=d5*d2-d1*d6;
     if(vb<=0&&d2>=0&&d6<=0)return a+ac*(d2/Max(1e-16f,d2-d6));
     float va=d3*d6-d5*d4;
     if(va<=0&&d4>=d3&&d5>=d6)return b+(c-b)*((d4-d3)/Max(1e-16f,d4-d3+d5-d6));
     return a+(ab*vb+ac*vc)/Max(1e-25f,va+vb+vc);
    }
 }
}
