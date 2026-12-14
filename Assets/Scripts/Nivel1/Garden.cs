using System.Collections.Generic;
using UnityEngine;

namespace MonteHua
{
    // Procedural shapes are baked once. The particles reuse the same renderers.
    public sealed class Garden
    {
        struct Petal
        {
            public float x,y,vx,vy,age,life,spin,size;
        }
        readonly Petal[] petals = new Petal[138];
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
        readonly GameObject parent = new GameObject("Patio · efectos");
        readonly Sprite disc,ring,glow,leaf,arc;
        readonly System.Random random = new System.Random(742);
        int count,head;
        float trail;
        double previousBurst=10,previousAge;
        Move previous;

        static Sprite Mask(string name,int n,System.Func<float,float,float,float> alpha)
        {
            var pixels = new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++)
            {
                float x=(i+.5f)*2/n-1, y=(j+.5f)*2/n-1;
                pixels[j*n+i]=new Color(1,1,1,Mathf.Clamp01(alpha(x,y,Mathf.Sqrt(x*x+y*y))));
            }
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,false){name=name,wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(pixels);tex.Apply(false,false);
            return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),n,0,SpriteMeshType.FullRect);
        }
        public Garden()
        {
            disc=Mask("Círculo",100,(x,y,r)=>(.99f-r)*65);
            glow=Mask("Bruma",160,(x,y,r)=>Mathf.Pow(Mathf.Max(0,1-r*r),3));
            ring=Mask("Anillo",192,(x,y,r)=>(.025f-Mathf.Abs(r-.935f))*85);
            leaf=Mask("Pétalo",96,(x,y,r)=>(.96f-r-.25f*Mathf.Exp(-100*y*y)*Mathf.Max(0,x))*48);
            arc=Mask("Arco",384,(x,y,r)=>Mathf.Min((.98f-r)*140,(r-.96f+.115f*x)*95)*Mathf.Clamp01(x*7));
        }
        void Paint(Sprite sprite,float x,float y,float w,float h,uint rgb,float alpha,int order,float angle=0)
        {
            if (alpha<=0 || w==0 || h==0) return;
            if (count==pool.Count)
            {
                var go = new GameObject("Tinta");
                go.transform.SetParent(parent.transform,false);
                pool.Add(go.AddComponent<SpriteRenderer>());
            }
            var sr=pool[count++];sr.enabled=true;sr.sprite=sprite;sr.sortingOrder=order;
            sr.color=new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f,Mathf.Clamp01(alpha));
            sr.transform.SetPositionAndRotation(new Vector3(x/100,y/100,0),Quaternion.Euler(0,0,angle));
            sr.transform.localScale=new Vector3(w/100f,h/100f,1);
        }
        float R() => (float)random.NextDouble();
        void Emit(float x,float y,int number,float power)
        {
            for(int i=0;i<number;i++)
            {
                petals[head]=new Petal{x=x,y=y,vx=(R()-.5f)*power,vy=(R()-.25f)*power*.77f,
                    age=0,life=.48f+R()*.74f,spin=620*R()-310,size=8+15*R()};
                head=(head+1)%petals.Length;
            }
        }
        public void Clear()
        {
            System.Array.Clear(petals,0,petals.Length);previousBurst=10;previous=Move.Arrive;previousAge=trail=0;
        }
        public void Advance(Dojo d,float dt)
        {
            if (dt<=0)return;
            for(int i=0;i<petals.Length;i++)
            {
                ref Petal v=ref petals[i];if(v.age>=v.life)continue;
                v.age+=dt;v.x+=v.vx*dt;v.vy-=300*dt;v.y=Mathf.Max(1,v.y+dt*v.vy);
            }
            float x=(float)d.X,y=(float)d.DisplayHeight();
            if(d.State==Move.Dash&&d.Age>.04&&d.Age<.26)
            {
                trail+=dt*380;
                while(trail>=1){Emit(x-45*d.Face,y+R()*133,1,316);trail--;}
            }
            if(d.State==Move.Land && previous!=d.State)Emit(x,5,26,360);
            if(d.BurstAge<previousBurst)Emit((float)d.BurstX,123,d.Strength<=0?72:24,457);
            previous=d.State;previousAge=d.Age;previousBurst=d.BurstAge;
        }
        public void Draw(Dojo d,Sprite[] frames)
        {
            count=0;
            float t=(float)d.Clock,x=(float)d.X,age=(float)d.Age,tx=(float)d.Target;
            Paint(glow,x,0,278,27,0x160d24,.74f,-8);
            float ty=122+7*Mathf.Sin(t*2.9f);
            if(d.Strength>0)
            {
                bool warning=d.NextPulse<.78 && !d.Practice;
                bool twin=d.Current is TwinSeal;
                Paint(glow,tx,1,151,15,0x201229,.5f,-9);
                Paint(glow,tx,ty,204,204,warning?0xfd0547u:twin?0xd92638u:0xff82a2u,.72f,-7);
                Paint(disc,tx,ty,116,116,d.HitFlash>0?0xffced0u:twin?0x3b121eu:0x25172eu,.96f,-6);
                Paint(ring,tx,ty,119,119,twin?0xff7058u:0xffd099u,.96f,-5);
                if(warning)Paint(ring,tx,ty,146+16*Mathf.Cos(t*20),146+16*Mathf.Cos(t*20),0xd91a54,.88f,-5);
                for(int i=0;i<5;i++)
                {
                    float a=i*1.256637f+t*.45f;
                    Paint(leaf,tx+22*Mathf.Cos(a),ty+22*Mathf.Sin(a),43,29,twin?0xd91a3cu:0xff5382u,1,-4,a*Mathf.Rad2Deg);
                }
                Paint(disc,tx,ty,14,14,0xffde95,1,-2);
                for(int i=0;i<3;i++)Paint(disc,tx-19+19*i,ty+77,13,13,i<d.Strength?0xb11246u:0x624152u,i<d.Strength?1:.36f,-1);
            }
            if(d.Wave)
            {
                Paint(glow,(float)d.WaveX-30*d.WaveDir,36,178,53,0xe90c51,.82f,7);
                Paint(disc,(float)d.WaveX,36,32,32,0xce1649,1,8);
                Paint(disc,(float)d.WaveX,36,18,18,0xffebaf,1,9);
            }
            if(d.State==Move.Dash)
            {
                for(int i=1;i<=4;i++){
                    float px=Mathf.Lerp(x,(float)d.DashStart,i*.186f);
                    Paint(frames[31],px,(float)d.DisplayHeight(),58.5f*d.Face,58.5f,0xf52671,.42f-i*.061f,-2-i);
                }
            }
            // Media luna del tajo de espada.
            if(d.State==Move.Fist&&age>.04f&&age<.24f){
                float k=(age-.04f)/.2f,angle=(40-100*k)*d.Face;
                float a=Mathf.Sin(k*Mathf.PI);
                Paint(arc,x+70*d.Face,(float)d.DisplayHeight()+130,230*d.Face,150,0xe60c60,a,3,angle);
                Paint(arc,x+74*d.Face,(float)d.DisplayHeight()+133,220*d.Face,144,0xffe2db,a,4,angle);
            }
            for(int i=0;i<petals.Length;i++){
                Petal p=petals[i];if(p.life<=p.age)continue;
                Paint(leaf,p.x,p.y,p.size,p.size*(.15f+.5f*Mathf.Abs(Mathf.Sin(i+t*9))),i%3==0?0xffb3cdu:0xf03470u,Mathf.Min(1,(p.life-p.age)*3),6,i*31+p.spin*p.age);
            }
            for(int i=0;i<23;i++)
                Paint(leaf,((i*213.47f+31*t)%2083)-50,660-((i*167+42*t)%655),10+i%8,5,0xf74a7b,.61f,-10,t*76+i*53);
            for(int i=count;i<pool.Count;i++)pool[i].enabled=false;
        }
        public void Dispose()
        {
            Object.Destroy(parent);
            foreach(var s in new[]{disc,ring,leaf,glow,arc}){Object.Destroy(s.texture);Object.Destroy(s);}
        }
    }
}
