using System.Collections.Generic;
using UnityEngine;

/// <summary>Paired scenery for the seven by seven birthday board. Movement and gates belong to the board controller.</summary>
public static class BirthdayTerrain
{
    private const int Cream = 0xFAE7C8, Gold = 0xE6A651, Rose = 0xCF655B, Mint = 0x78B4A2;
    private const int Teal = 0x387F7C, Wood = 0x985543, Cocoa = 0x643547, Berry = 0xB24975;
    private static readonly int[] Party = { Rose, Gold, Mint, 0x9F829D };

    public static void Build(Transform reality, Transform fantasy)
    {
        var kitchen = new Scenery();
        kitchen.Floor(false);
        kitchen.Kitchen();
        kitchen.Finish(reality, "Birthday kitchen");

        BuildGarden(fantasy);
    }

    public static void BuildGarden(Transform fantasy)
    {
        var kingdom = new Scenery();
        kingdom.Floor(true);
        kingdom.Kingdom();
        kingdom.Finish(fantasy, "Sugar gardens");
    }

    public static GameObject Gate(Transform parent, int x)
    {
        var gate = new Scenery();
        gate.Bank(x);
        return gate.Finish(parent, "Creek bank " + x);
    }

    // One static mesh per world. Each face samples one swatch of a tiny palette texture.
    private sealed class Scenery
    {
        private readonly List<Vector3> positions = new List<Vector3>();
        private readonly List<Vector2> colours = new List<Vector2>();
        private readonly List<int> indices = new List<int>();
        private readonly List<int> palette = new List<int>();
        private const int PaletteWidth = 128;

        public void Floor(bool fantasy)
        {
            if (!fantasy)
            {
                // Staggered oak boards. A woven runner marks the play space by the cake.
                int[] plank = { 0xAD7451, 0xB97E58, 0xB07955, 0xB67C54, 0xC6875B };
                Box(3,-.09f,3,9,.14f,9.25f,0x915B47);
                for (int row = 0; row < 30; row++)
                {
                    float z = -1.38f+row*.302f;
                    for (int j = -1; j < 4; j++)
                        Box(j*3.0f+(row%3),-.028f,z,2.994f,.056f,.298f,plank[(row*2+j+1)%5]);
                }
                Box(2.85f,.002f,2.12f,4.74f,.004f,2.86f,0xA44F44);
                Box(2.85f,.005f,2.12f,4.52f,.003f,2.64f,0xE7B879);
                Box(2.85f,.007f,2.12f,4.43f,.003f,2.55f,0xAF584A);
                Box(2.85f,.01f,2.12f,4.04f,.004f,2.16f,0x984844);
                for (int end = -1; end <= 1; end += 2)
                {
                    for (int i = 0; i < 47; i++)
                        Box(2.85f+end*2.41f,.002f,.77f+i*.058f,.118f,.003f,.027f,0xE9BE83);
                    for (int i = 0; i < 18; i++)
                    {
                        Vector3 p = new Vector3(.81f+i*.24f,.012f,2.12f+end*1.174f);
                        Face(p-Vector3.right*.092f,p+Vector3.forward*.06f,
                            p+Vector3.right*.092f,p-Vector3.forward*.06f,0xF2C184);
                    }
                }
            }
            for (int x = 0; x < 7; x++)
            {
                if (x == 3 || x == 5) continue;
                if (fantasy) Bank(x);
                else
                {
                    float h = x == 2 ? .33f : x == 4 ? .48f : .55f;
                    int wrap = Party[x%4];
                    Box(x,h/2,4, .79f,h,.69f, wrap);
                    Box(x,h,4, .85f,.058f,.75f, wrap);
                    Box(x,h/2+.016f,4,.095f,h+.035f,.76f,Cream);
                    Box(x,h/2+.017f,4,.86f,h+.037f,.098f,Cream);
                    for (int sign = -1; sign <= 1; sign += 2)
                        Oval(x+sign*.093f,h+.09f,4, .10f,.065f,.074f,Cream);
                }
            }
        }
        public void Kitchen()
        {
            // Enclosed room with the doorway and a bookcase behind Pip.
            Box(3,3.27f,3,9.3f,.14f,9.45f,0xFFE6BC);
            Box(3,1.5f,-1.51f,9.1f,3.5f,.17f,0xE8BC96);
            for (int i=0; i<5; i++) Box(3,3.14f,-1.28f+2.14f*i,9.1f,.17f,.14f,Wood);
            Box(3,1.22f,-1.38f,1.6f,2.5f,.16f,Wood);
            Box(3,1.16f,-1.27f,1.42f,2.34f,.12f,0xAB674A);
            for (int j = 0; j < 2; j++)
                Box(3,.59f+j*1.1f,-1.20f,1.1f,.89f,.045f,0x99583A);
            Oval(2.44f,1,-1.117f,.071f,.071f,.071f,Gold);
            Box(5.9f,1.13f,-1.28f,2.15f,2.29f,.27f,0x633C3A);
            for (int j = 0; j < 5; j++)
            {
                Box(5.9f,.1f+j*.55f,-1,2.26f,.07f,.54f,Wood);
                if (j==4) continue;
                for (int k = 0; k < 11; k++)
                {
                    float h = .24f+((k*3+j)%5)*.052f;
                    float x = 4.99f+k*.18f;
                    Box(x,.135f+h/2+j*.55f,-.98f,.171f,h,.32f,Party[(k+j*3)%4]);
                    Box(x,.20f+j*.55f,-.816f,.174f,.018f,.016f,Gold);
                }
            }
            // A low family bench with a crooked stack of cushions.
            Box(.38f,.22f,-1.02f,2.57f,.43f,.77f,Wood);
            Box(.38f,.5f,-1.02f,2.6f,.17f,.79f,0xD0A46B);
            for (int i = 0; i < 3; i++)
                Oval(-.4f+i*.77f,.71f,-1.17f,.41f,.33f,.21f,Party[i]);
            for (int side = -1; side <= 1; side += 2)
            {
                float wall = 3 + side*4.53f;
                Box(wall,1.37f,3, .18f,3.7f,9.55f, 0xF1CAA2);
                for (int board = 0; board < 19; board++)
                    Box(wall-side*.1f,.42f,-1.18f+board*.49f, .05f,.91f,.475f, 0x97AA93);
                Box(wall-side*.14f,.90f,3, .10f,.09f,9.4f,Cream);
                Box(wall-side*.14f,.06f,3, .10f,.17f,9.4f,Wood);
                PottedHerb(wall-side*.51f,0,.54f,1.9f);
                // Deep side bays, narrow muntins and a lake outside at sunset.
                float frame = wall-side*.18f;
                Box(frame,1.91f,3.85f,.11f,2.03f,3.34f,Wood);
                Box(frame-side*.06f,1.91f,3.85f,.046f,1.93f,3.2f,0xF5AE8B);
                Oval(frame-side*.09f,2.02f,4.4f,.025f,.265f,.265f,0xFFDA85);
                Oval(frame-side*.12f,1.35f,3.5f,.041f,.46f,1.18f,0x7B6A84);
                Oval(frame-side*.14f,1.24f,4.6f,.029f,.37f,.78f,0x454D64);
                Box(frame-side*.18f,1.18f,3.85f,.023f,.43f,3.14f,0x506779);
                for(int i=0;i<10;i++)
                    Box(frame-side*.21f,1.36f-.032f*i,4.4f+.06f*Mathf.Sin(i),.022f,.017f,Rand(.14f,.43f),0xE98F68);
                for(int i=-2;i<=2;i++)
                    Box(frame-side*.25f,1.91f,3.85f+i*.78f,.126f,1.98f,.078f,Wood);
                Box(frame-side*.25f,2.38f,3.85f,.125f,.055f,3.18f,Wood);
                Box(frame-side*.26f,.99f,3.85f,.37f,.086f,3.3f,Wood);

                // Folded silk panels taper where tied, then flare at their uneven hems.
                for(int k=0;k<10;k++)
                {
                    float u=k*.1f;
                    Vector3 Fold(float t,float y,float dx,float width) => new Vector3(
                        3+side*(dx+width*t),y,7.01f+.063f*Mathf.Cos(31.416f*t));
                    var a=Fold(u,3.07f,1.26f,.98f);
                    var b=Fold(u+.1f,3.07f,1.26f,.98f);
                    var c=Fold(u+.1f,1.79f,1.94f,.31f);
                    var d=Fold(u,1.79f,1.94f,.31f);
                    var e=Fold(u+.1f,1.18f+.07f*Mathf.Cos(9*u),1.76f,.62f);
                    var f=Fold(u,1.18f+.07f*Mathf.Cos(9*u-.9f),1.76f,.62f);
                    int cloth = k%2==0 ? 0xAD4D4C : 0xD77861;
                    if (side>0) { Face(a,b,c,d,cloth); Face(d,c,e,f,cloth); }
                    else { Face(b,a,d,c,cloth); Face(c,d,f,e,cloth); }
                    Stem(e,f,.012f,.012f,Gold);
                }
                Box(3+side*2.1f,1.79f,6.98f,.41f,.085f,.16f,Gold);
            }
            Box(-.375f,1.37f,7.7f,2.15f,3.7f,.23f,0xD8986F);
            Box(6.375f,1.37f,7.7f,2.15f,3.7f,.23f,0xD8986F);
            Box(3,3.19f,7.67f,4.7f,.28f,.25f,0xD8986F);
            Box(3,.50f,7.67f,4.7f,1.22f,.25f,0xD8986F);
            Box(3,2,18,36,16,.15f,0xFBAF89);
            Oval(-.52f,3.23f,16,.79f,.79f,.09f,0xFFEC87);
            Oval(-1,-1.46f,14,8,3.6f,2,0xA47A82);
            Oval(7,-1.37f,13,6,3.52f,2,0x696584);
            Box(3,0,10.5f,23,.2f,6,0x587276);
            for (int i=0;i<7;i++)
                Cypress(1.2f+i*.77f,11.5f,(i%3)*.42f+1.7f);
            for(int picket = -7; picket <= 7; picket++)
                Box(3+picket*.39f,.58f,8.68f,.3f,1.26f,.14f,Cream);
            Box(3,.92f,8.57f,6.4f,.13f,.09f,Cream);
            PottedHerb(1.89f,1.145f,7.16f,.85f);
            PottedHerb(4.13f,1.145f,7.16f,.63f);
            for (int x = -1; x <= 1; x++)
                Box(3+2.29f*x,2.03f,7.35f, .09f,2.14f,.14f, Cream);
            for (int i = 0; i < 3; i++)
                Box(3,1.11f+.98f*i,7.34f, 4.69f,.083f,.13f, Cream);
            Box(3,1.08f,7.22f, 4.92f,.115f,.47f, Wood);

            // Cupboards and a baking shelf on either side of the window.
            Box(3,.25f,7.12f, 8.76f,1.4f,.88f, Teal);
            Box(3,.945f,7.08f, 8.96f,.13f,1, Cream);
            for (int i = -1; i <= 7; i++)
            {
                if (i == 5) continue;
                Box(i,.42f,6.65f, .94f,.84f,.085f, 0x7C9581);
                Box(i,.39f,6.6f, .75f,.57f,.024f, 0x6B8473);
                Oval(i+.29f,.73f,6.55f, .055f,.055f,.055f, Gold);
            }
            // Enamel oven with a dark glass door and a dish towel on its rail.
            Box(5,.42f,6.635f,.98f,.90f,.115f,Cream);
            Box(5,.33f,6.56f,.81f,.49f,.06f,0x30495B);
            Box(5,.35f,6.526f,.70f,.35f,.016f,0x496579);
            for (int i = -1; i <= 1; i++)
                Oval(5+i*.28f,.76f,6.53f,.067f,.067f,.066f,Cocoa);
            Box(5,.594f,6.49f,.87f,.045f,.06f,Wood);
            Box(5.18f,.425f,6.447f,.285f,.38f,.038f,Rose);
            Box(5.18f,.30f,6.42f,.285f,.045f,.018f,Cream);

            // A little kitchen clock, ten past nine.
            Oval(6.93f,1.72f,7.47f,.418f,.418f,.086f,Wood);
            Oval(6.93f,1.72f,7.39f,.366f,.366f,.056f,Cream);
            for (int tick = 0; tick < 12; tick++)
            {
                float angle = tick*Mathf.PI/6;
                Oval(6.93f+.306f*Mathf.Sin(angle),1.72f+.306f*Mathf.Cos(angle),7.335f,
                    .018f,.018f,.015f,Cocoa);
            }
            Box(6.84f,1.72f,7.315f,.18f,.034f,.024f,Cocoa);
            Face(new Vector3(6.92f,1.735f,7.30f),new Vector3(7.14f,1.862f,7.30f),
                 new Vector3(7.16f,1.83f,7.30f),new Vector3(6.94f,1.703f,7.30f),Cocoa);
            Oval(6.93f,1.72f,7.29f,.044f,.044f,.02f,Rose);
            foreach (float x in new[] { .12f, 5.88f })
            {
                Box(x,1.92f,7.36f, 2.06f,.10f,.44f, Wood);
                for (int i = 0; i < 3; i++)
                {
                    float h = .32f+.074f*i;
                    float centre = x+.49f*(i-1);
                    Box(centre,1.97f+h/2,7.34f, .36f,h,.32f, Party[i]);
                    Box(centre,1.97f+h,7.34f, .38f,.068f,.35f, Cream);
                    Box(centre,2.14f,7.17f, .21f,.12f,.022f, Cream);
                }
            }
            Box(.51f,1.045f,6.99f, 1.32f,.065f,.59f, Wood);
            Oval(.48f,1.19f,7, .56f,.19f,.24f, 0xD47A36);
            for (int i = 0; i < 3; i++)
                Oval(.18f+.3f*i,1.33f,7, .052f,.045f,.14f, 0xF1B66A);
            Oval(5.47f,1.17f,7, .48f,.16f,.35f, Cream);
            for (int i = -1; i <= 1; i++)
                Oval(5.47f+.22f*i,1.34f,7-.12f*(i&1), .137f,.14f,.13f, i==0 ? Gold : Rose);

            // Balloons use the same anchors as the fantasy lollipops.
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 3+side*4;
                Box(x,-.16f,5.23f, .92f,.32f,1.33f, Wood);
                Box(x,.20f,5.23f, .6f,.4f,.6f, Teal);
                for (int i = -1; i <= 1; i++)
                {
                    float h = i == 0 ? 2.1f : 1.54f+.17f*i;
                    float bx = x+.25f*i;
                    Box(bx,h/2,5.23f,.018f,h,.018f,Cream);
                    Oval(bx,h,5.23f+.12f*i, .26f,.34f,.26f, Party[i+1]);
                }
            }
            Garland(6.8f, 3.10f);
        }

        private void PottedHerb(float x, float y, float z, float size)
        {
            Oval(x,y+.12f*size,z,.156f*size,.164f*size,.156f*size,0xC9724D);
            Box(x,y+.24f*size,z,.286f*size,.048f*size,.286f*size,0xEC9868);
            for (int i=0;i<8;i++)
            {
                float angle = i*2.4f;
                Oval(x+.11f*size*Mathf.Cos(angle),y+size*(.31f+.036f*(i%4)),
                    z+.11f*size*Mathf.Sin(angle),.075f*size,.16f*size,.078f*size,
                    i%2==0 ? 0x617D55 : 0x95B568);
            }
        }

        private readonly System.Random brush = new System.Random(1917);
        private float Rand(float a,float b) => a+(float)brush.NextDouble()*(b-a);

        // A taper running along an arbitrary axis makes leaning trunks, branches and rushes.
        private void Stem(Vector3 foot, Vector3 tip, float width, float end, int colour, int n = 5)
        {
            var direction = (tip-foot).normalized;
            var right = Vector3.Cross(direction,Vector3.forward).normalized;
            var forward = Vector3.Cross(right,direction);
            Vector3 last = forward;
            for (int i=1; i<=n; i++)
            {
                float a = 2*Mathf.PI*i/n;
                Vector3 next = forward*Mathf.Cos(a)+right*Mathf.Sin(a);
                Face(foot+width*last,foot+width*next,tip+end*next,tip+end*last,colour);
                last=next;
            }
        }

        private void Rushes(float x,float z,float size,int count)
        {
            for (int i = 0; i < count; i++)
            {
                float h = size*Rand(.38f,1);
                Vector3 start = new Vector3(x+Rand(-.24f,.24f)*size,-.02f,z+Rand(-.18f,.18f)*size);
                Vector3 point = start+new Vector3(Rand(-.52f,.52f)*h,h,Rand(-.32f,.32f)*h);
                Stem(start,point,.036f*size,0,i%3==0 ? 0x5FA28E : i%3==1 ? 0x387778 : 0x203E57,3);
                if (i%9 == 0 && size>.32f)
                    Stem(point,point+(point-start)*.22f,.022f,.013f,0xF2AD69);
            }
        }

        public void Bank(float x)
        {
            float h = x==3 ? .19f : .31f+.095f*Mathf.Sin(2+x*4);
            Oval(x,.03f,4,.54f,h,.45f,0x233752);
            Oval(x-.08f,h*.52f,4.01f,.4f,h*.65f,.39f,0x316063);
            Oval(x+.31f,.03f,3.73f,.17f,.13f,.16f,0x3F5767);
            Rushes(x+.26f,3.92f,h+.2f,18);
            Rushes(x-.26f,3.64f,.24f,11);
            for (int i=0;i<4;i++)
            {
                float px=x-.33f+i*.093f;
                float y=h*.89f+.03f*Mathf.Sin(3*px);
                Oval(px,y,3.84f,.039f,.061f,.038f,i==1?0xFFDA85:0xE58D66);
            }
        }

        private void Cypress(float x,float z,float h)
        {
            var p=new Vector3(x,0,z);
            float sway=Rand(-.075f,.075f);
            Stem(p,p+new Vector3(sway,.81f,0)*h,.04f*h,.009f*h,0x28223D);
            for(int i=0;i<3;i++)
            {
                float f=.18f+.16f*i;
                Vector3 bottom=p+new Vector3(sway*f,f,0)*h;
                Stem(bottom,p+new Vector3(sway,.69f+.15f*i,0)*h,
                    (.127f-.014f*i)*h,0,i==0?0x152D48:i==1?0x21435C:0x305066,7);
            }
        }

        private void Willow(float x,float z,float side)
        {
            Vector3 p = new Vector3(x,0,z);
            Vector3 fork = p+new Vector3(-side*.29f,1.56f,0);
            Stem(p-Vector3.up*.22f,fork,.36f,.17f,0x252039,8);
            for(int i=0;i<7;i++)
            {
                float u=(i-3)*.52f;
                var end=fork+new Vector3(u,1.09f+Rand(.1f,.8f),Rand(-.96f,.96f));
                Stem(fork-Vector3.up*.13f,end,.16f,.066f,0x27213C);
                Oval(end.x,end.y,end.z,1.17f,.62f,.96f,i%2==0 ? 0x213554:0x254E5E);
                for(int j=0;j<18;j++)
                {
                    var top=end+new Vector3(Rand(-.84f,.84f),.06f,Rand(-.83f,.2f));
                    var tip=top+new Vector3(.16f,-Rand(.91f,2.02f),.08f);
                    Stem(top,tip,Rand(.045f,.135f),0,j%3==0 ? 0x478C87 : j%3==1 ? 0x275768 : 0x21405A,4);
                }
            }
        }

        private void Ripple(float x,float y,float z,float w,float d,int colour)
        {
            var p=new Vector3(x,y,z);
            Face(p-Vector3.right*w,p+Vector3.forward*d,
                p+Vector3.right*w,p-Vector3.forward*d,colour);
        }

        public void Kingdom()
        {
            // The shallow mirror of the creek carries a splintered path of moonlight.
            Box(3,-.08f,3,60,.16f,60,0x164360);
            Oval(-2.9f,3.03f,13.4f,1.04f,1.04f,.18f,0xFFEC87);
            for(int i=0;i<550;i++)
            {
                float z=Rand(-3,14);
                float x=Rand(-6,12);
                Ripple(x,Rand(.002f,.009f),z,Rand(.08f,1.19f),Rand(.027f,.24f),
                    i%3==0?0x255E73:i%3==1?0x23385B:0x1D526C);
            }
            for(int i=0;i<330;i++)
            {
                float z=Rand(-1,12);
                float x=i%3==0 ? 3-.46f*(z-1)+Rand(-.65f,.65f) : Rand(-3,10);
                Ripple(x,Rand(.011f,.016f),z,Rand(.04f,.46f),Rand(.007f,.044f),
                    i%3==0 ? 0x8CCBC2 : i%3==1 ? 0x45898F : 0x34778F);
            }
            for(int i=0;i<30;i++)
            {
                float angle=i*2*Mathf.PI/30;
                float x=Mathf.Sin(angle),z=Mathf.Cos(angle);
                float h=2.3f+1.23f*Mathf.Sin(angle*3.1f)+Rand(0,1);
                Oval(3+x*18,-1,3+z*18,4.52f,h,4.21f,0x483D72);
                Oval(3+x*12,-1.2f,3+z*12,2.67f,1.78f+.27f*h,2.2f,0x293460);
                if (i==0 || i==29 || i==28) continue;
                Cypress(3+x*11,3+z*11,Rand(1.93f,4.26f));
                Cypress(3+x*11+.47f,3+z*11-.32f,Rand(1.2f,2.93f));
            }
            Willow(-2.04f,5.5f,-1);
            Willow(7.73f,6.23f,1);
            Willow(4.67f,-2.4f,1);
            for (int i=0;i<42;i++)
            {
                float a=i*2*Mathf.PI/42;
                float x=Mathf.Sin(a),z=Mathf.Cos(a);
                float r=4.24f/Mathf.Max(Mathf.Abs(x),Mathf.Abs(z));
                if(i==0 || i==41) continue;
                float bx=3+r*x, bz=3+r*z;
                Oval(bx,-.1f,bz,1.01f,Rand(.18f,.57f),.95f,0x1E3448);
                Rushes(bx-.46f*x,bz-.46f*z,Rand(.34f,.99f),18);
            }
            // Small leaves, warm flecks and reed islands frame the first-person foreground.
            for(int i=0;i<70;i++)
            {
                float x=Rand(-.72f,6.7f), z=Rand(-.5f,6.6f);
                if(Mathf.Abs(x-3)<.62f) continue;
                Oval(x,.019f,z,.105f,.009f,.084f,0x398779);
                Oval(x+.14f,.017f,z+.046f,.072f,.008f,.053f,0x457576);
                if(i%3==0) Rushes(x,z,Rand(.13f,.24f),6);
            }
            for(int i=0;i<150;i++)
            {
                float x=Rand(-2,8),z=Rand(2.5f,11);
                float y=Rand(.14f,2.54f);
                if(Mathf.Abs(x-3)<.81f) continue;
                float r=Rand(.008f,.027f);
                Oval(x,y,z,r,r*1.22f,r,i%4==0?0x83EAEE:0xFFDF72);
            }
        }

        private void Garland(float z, float height)
        {
            Vector3 last = new Vector3(-1,height,z);
            for (int i = 0; i < 16; i++)
            {
                float t = (i+1)/16f;
                Vector3 next = new Vector3(-1+8*t,height-1.9f*t*(1-t),z);
                Vector3 tip = (next+last)*.5f - .4f*Vector3.up;
                Vector3 cord = Vector3.back * .012f;
                Face(last+cord, next+cord, next+cord+Vector3.down*.035f, last+cord+Vector3.down*.035f, Wood);
                Face(Vector3.Lerp(last,next,.11f), Vector3.Lerp(last,next,.89f),
                     Vector3.Lerp(next,tip,.97f), Vector3.Lerp(last,tip,.97f), Party[i%4]);
                last = next;
            }
        }

        private void Box(float x,float y,float z,float width,float height,float depth,int colour)
        {
            var o = new Vector3(x,y,z);
            var r = Vector3.right * (.5f * width);
            var u = Vector3.up * (.5f * height);
            var f = Vector3.forward * (.5f * depth);
            Face(o-r-u+f, o+r-u+f, o+r+u+f, o-r+u+f, colour);
            Face(o+r-u-f, o-r-u-f, o-r+u-f, o+r+u-f, colour);
            Face(o+r-u+f, o+r-u-f, o+r+u-f, o+r+u+f, colour);
            Face(o-r-u-f, o-r-u+f, o-r+u+f, o-r+u-f, colour);
            Face(o-r+u+f, o+r+u+f, o+r+u-f, o-r+u-f, colour);
            Face(o-r-u-f, o+r-u-f, o+r-u+f, o-r-u+f, colour);
        }

        private void Oval(float x,float y,float z,float rx,float ry,float rz,int colour)
        {
            int sides = rx < .11f ? 5 : 10;
            int rings = rx < .11f ? 3 : 6;
            Vector3 Point(int i,int j)
            {
                if (j == 0) return new Vector3(x,y-ry,z);
                if (j == rings) return new Vector3(x,y+ry,z);
                float a = (i % sides) * (2 * Mathf.PI / sides);
                float b = Mathf.PI*(j/(float)rings-.5f);
                return new Vector3(x+rx*Mathf.Cos(b)*Mathf.Sin(a),
                    y+ry*Mathf.Sin(b),z+rz*Mathf.Cos(b)*Mathf.Cos(a));
            }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < sides; i++)
                    Face(Point(i,j),Point(i+1,j),Point(i+1,j+1),Point(i,j+1),colour);
        }

        private void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour)
        {
            int index = palette.IndexOf(colour);
            if (index < 0)
            {
                index = palette.Count;
                palette.Add(colour);
            }
            var uv = new Vector2((index+.5f)/PaletteWidth,.5f);
            int first = positions.Count;
            positions.Add(a);
            if (a != b) positions.Add(b);
            positions.Add(c);
            if (c != d) positions.Add(d);
            for (int j = first; j < positions.Count; j++) colours.Add(uv);
            for (int j = first+2; j < positions.Count; j++)
            {
                indices.Add(first);
                indices.Add(j-1);
                indices.Add(j);
            }
        }

        public GameObject Finish(Transform parent,string label)
        {
            var geometry = new Mesh { name = label };
            if (positions.Count > 65535) geometry.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            geometry.SetVertices(positions);
            geometry.SetUVs(0,colours);
            geometry.SetTriangles(indices,0);
            geometry.RecalculateNormals();
            geometry.UploadMeshData(true);

            var texture = new Texture2D(PaletteWidth,1,TextureFormat.RGBA32,false)
                { name = label + " palette", filterMode = FilterMode.Point };
            for (int i = 0; i < palette.Count; i++)
            {
                int c = palette[i];
                texture.SetPixel(i,0,new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255));
            }
            texture.Apply(false,true);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = label };
            material.SetTexture("_BaseMap",texture);
            material.SetFloat("_Smoothness",.08f);
            var root = new GameObject(label);
            root.transform.SetParent(parent,false);
            root.AddComponent<MeshFilter>().sharedMesh = geometry;
            var renderer = root.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            // An enclosed ceiling would otherwise shadow the entire kitchen.
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return root;
        }
    }
}


