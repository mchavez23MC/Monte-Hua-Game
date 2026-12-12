#include "silueta.h"
const double D=PI/180.;
P dir(double degrees){return {cos(degrees*D),sin(degrees*D)};}
P rotateP(P v,double angle){return {v.x*cos(angle*D)-v.y*sin(angle*D),v.x*sin(angle*D)+v.y*cos(angle*D)};}
void rib(P a,P b,P d,P e,double w,int clr,double al=1){
 P n=(d-a).unit().perp()*w,o=(e-b).unit().perp()*w;
 m(a);curve(b+n,d+o*.68,e);curve(d-o*.46,b-n*.82,a);fillink(clr,al);
}
struct Pose{
 double waist,lean,nearX,nearY,farX,farY,arm,reach,shine,freeA,freeR;
};
// Footfall, body line, and the two hand paths for each cel in the previous edit.
Pose pose(int n){
 switch(n){
 case 0:case 19:case 20:case 21:case 22:case 59:return {261,2,-51,0,55,0,76,135,125,82,134};
 case 1:return {215,14,-135,0,131,0,12,142,-48,17,81};
 case 2:case 41:case 48:return {129,53,-168,0,106,0,136,157,153,72,149};
 case 3:case 15:case 36:return {226,17,-104,182,109,36,n==15?-48.:148.,156,n==15?-55.:132.,-34,139};
 case 4:case 54:return {181,37,-155,108,76,42,147,161,146,-17,160};
 case 5:case 31:case 50:return {151,68,-201,81,-79,127,164,167,166,29,108};
 case 9:return {187,47,144,0,-155,81,154,168,165,-17,113};
 case 6:case 49:return {194,47,-160,87,137,0,144,163,159,-32,122};
 case 7:case 10:return {201,44,-124,43,66,0,136,142,148,-12,92};
 case 8:case 11:return {221,41,83,41,-62,0,141,158,132,-14,134};
 case 12:return {217,5,-138,0,135,0,-81,136,-161,10,98};
 case 14:return {162,55,-182,0,122,0,45,132,33,161,136};
 case 24:case 25:return {197,20,-151,0,145,0,81,101,145,-17,80};
 case 27:return {187,27,-159,0,141,0,122,134,167,-35,121};
 case 28:return {172,39,-184,0,124,0,153,157,161,-8,167};
 case 30:return {123,52,-169,0,104,0,142,148,172,73,149};
 case 32:case 58:return {130,54,-201,0,127,0,11,152,3,76,142};
 case 33:return {197,26,-165,0,125,0,-112,109,-143,-16,146};
 case 34:return {204,22,-163,0,145,0,-34,155,-28,119,137};
 case 35:case 13:return {181,35,-168,0,138,0,-4,167,1,156,147};
 case 37:case 38:return {173,43,-93,89,68,53,153,139,148,49,105};
 case 39:return {185,-21,-60,118,218,-56,127,162,133,6,135};
 case 40:return {194,59,-175,117,-93,156,32,165,40,149,154};
 case 51:return {167,42,-165,0,131,0,122,158,137,-13,118};
 case 52:return {219,14,-142,0,94,0,151,145,162,-27,121};
 case 55:return {193,19,-127,145,53,108,-37,141,-3,94,145};
 case 56:return {180,25,-137,114,86,92,6,168,-13,139,133};
 case 57:return {180,25,-89,155,99,58,-77,151,-142,-64,132};
 case 42:return {256,6,-77,0,63,0,13,153,1,109,147};
 case 43:return {189,46,-152,107,104,86,2,155,4,154,159};
 case 44:return {179,27,-169,0,132,0,-11,121,-64,-19,111};
 case 45:return {145,58,-124,118,77,77,71,102,53,57,83};
 case 46:return {221,-58,-61,197,112,154,122,163,99,70,150};
 case 47:return {49,11,-42,201,-28,217,108,103,71,96,130};
 case 60:return {200,9,-153,0,127,0,-74,131,-138,-62,127};
 case 61:return {175,38,-179,0,145,0,-4,166,-5,4,136};
 case 62:return {153,46,-178,0,106,0,23,132,3,9,118};
 case 63:return {217,-18,-139,0,131,0,96,151,72,34,136};
 case 64:return {203,-32,-89,153,135,122,125,157,64,22,127};
 case 65:return {187,51,-121,0,157,0,72,85,68,103,102};
 case 66:return {206,-31,0,193,161,125,133,145,68,48,110};
 case 67:return {196,12,-104,163,105,124,147,131,58,67,155};
 case 68:return {164,38,-73,103,58,54,9,102,68,-7,83};
 case 70:return {134,48,-154,0,126,0,60,147,63,31,89};
 default:return {226,23,-100,0,92,0,92,148,59,27,110};
 }}
struct Body{double x,y,r,lean,lx,ly,rx,ry,arm,reach,shine,freeA,freeR,blade;};
Body shape(K k){
 int n=abs(k.n); Pose p=pose(n);
 double x=k.x,y=k.y?k.y+28:G-p.waist,r=k.r;
 if(n==47){r=-90;y=k.y?k.y+14:G-68;p.lean=8;}
 if(n==46)r-=14;
 if(n==66)r-=17;
 if(n==40)r+=31;
 if(n==67)r-=174;
 if(n==65&&k.y==0)y-=11;
 if(n==19||n==20||n==21||n==22){p.nearX=-44+(n-19)*25;p.farX=53-(n-19)*25;p.waist-=4*sin(n);}
 if(n==39)x+=12;
 if(n==47&&k.y)y=G-87;
 double z=p.waist-33;
 bool enemy=n>=60||(n>=42&&n<=47);
 return {x,y,r,p.lean,p.nearX,p.nearY?p.nearY:z,p.farX,p.farY?p.farY:z,p.arm,p.reach,p.shine,p.freeA,p.freeR,enemy?double(n==42||n==43||n==44||n==60||n==61||n==62):1.};
}
double unwrap(double a,double b){return a+remainder(b-a,360.);}
double cg(double a,double b,double d,double e,double f,double s0,double s1,double s2){
 double da=(b-a)/s0,db=(d-b)/s1,dc=(e-d)/s2;
 auto vel=[](double u,double v){return u*v<=0?0.:2*u*v/(u+v);};
 return b+(d-b)*f*f*(3-2*f)+s1*f*(1-f)*((1-f)*vel(da,db)-f*vel(db,dc));}
Body tween(initializer_list<K> ks,double now,int &facing){
 auto k=ks.begin();int n=ks.size(),i=0;
 while(i<n-2&&k[i+1].time<=now)i++;
 int a=max(0,i-1),b=i,d=i+1,e=min(n-1,d+1);
 double u=ramp(now,k[b].time,k[d].time);
 facing=k[u<.5?b:d].n<0?-1:1;
 Body A=shape(k[a]),B=shape(k[b]),F=shape(k[d]),E=shape(k[e]);
 auto p=[&](double z,double x,double y,double w,bool ang=false){
 if(ang){z=unwrap(x,z);y=unwrap(x,y);w=unwrap(y,w);}
 return cg(z,x,y,w,u,max(.01,k[b].time-k[a].time),k[d].time-k[b].time,max(.01,k[e].time-k[d].time));};
 #define LERP(m) p(A.m,B.m,F.m,E.m)
 #define ANG(m) p(A.m,B.m,F.m,E.m,true)
 Body q{LERP(x),LERP(y),ANG(r),LERP(lean),LERP(lx),LERP(ly),LERP(rx),LERP(ry),ANG(arm),LERP(reach),ANG(shine),ANG(freeA),LERP(freeR),LERP(blade)};
 #undef ANG
 #undef LERP
 return q;
}
struct Style{
 bool blue;int light,mid,dark,deep,glint,trim,edge;
 Style(bool b):blue(b){
 light=b?0xe5e8ff:0x5c4e60;mid=b?0xabbbe8:0x382f40;dark=b?0x596595:0x201b2c;deep=b?0x303b74:0x110e1a;glint=b?0xe6f6ff:0xd397ad;trim=b?0x2c4bb9:0xbc234b;edge=b?0x80b4ff:0xff7da7;}
};
P solve(P from,P to,double len,double sign){
 P v=to-from;double dist=v.len();
 return (from+to)*.5+v.unit().perp()*(sign*sqrt(max(6.,len*len-dist*dist*.25)));
}
Joint limb(P hip,P foot,double bend,double pitch){
 P dv=foot-hip;if(dv.len()>233)foot=hip+dv.unit()*233;
 P knee=solve(hip,foot,117,bend);
 return {hip,knee,foot,pitch,0};
}
void strand(P a,P b,P d,P e,double w,int base,int light){
 rib(a,b,d,e,w,0x090712);
 rib(a,b,d,e,w*.89,base);
 rib(a,b+(b-a).unit().perp()*(w*.4),d,e,w*.18,light,.68);
}
void locks(Style s,P at,double tilt,double force,double tm,double rot){
 int base=s.blue?0x171632:0x1b1423,lit=s.blue?0x5563a2:0x675267;
 double w=sin(tm*9),tail=tm*7+1;
 double length=168+62*force;
 double k=sin(tm*4.4+rot*D)*.28+force*.77;
 for(int i=0;i<12;i++){
 double d=i/11.-.5,l=length*(.97+.15*sin(i*8.12)),a=tm*7.7+i*.45;
 P b=at+P{-61.,-72+77*d+11*cos(a)};
 P h=at+P{-l*(.5+.22*sin(a*.81)),68-126*k+152*d+38*sin(a+.31)};
 P e=at+P{-l*(.63+force*.44+.14*sin(a*.7)),122-158*k+104*d+41*sin(a-2.6)};
 strand(at,b,h,e,19+13*cos(i*7.7),base,lit);
 if(i%3==1)rib(at,b+P{0,-13},h,e+P{-20,14},2.2,s.edge,.78);
 }
 if(s.blue)for(int i:{-1,1}){
 P e=at+P{-208-35*k,46-113*k+35*i+w*42};
 strand(at,at+P{-64.,-42.+i*37},e+P{67,72*sin(tail+i)},e,11,0x1c3b97,0x8bbdff);}
}
void faceArt(Style s,P origin,double phi,double force,double clock,double rot){
 P at=origin+rotateP(s.blue?P{-15,-26}:P{-27,-24},phi);
 locks(s,at,phi,force,clock,rot);
}
void head(Style s,P center,double phi){
 save(center.x,center.y,phi*D);
 if(!s.blue){
 cairo_translate(c,-164,-60);
 M(130,19);L(155,13);L(191,15);L(209,34);L(205,78);L(186,94);L(171,93);L(152,83);L(130,78);L(121,45);cairo_close_path(c);cairo_clip(c);
 cairo_set_source_surface(c,spr[0],0,0);
 }else{
 cairo_scale(c,-1,1);cairo_translate(c,-259,-48);
 M(213,-2);L(291,-2);L(303,28);L(285,58);L(267,69);L(252,79);L(218,72);cairo_close_path(c);cairo_clip(c);
 cairo_set_source_surface(c,spr[42],0,0);}
 cairo_paint(c);pop();
 save(center.x,center.y,phi*D);
 for(int i=0;i<4;i++)rib({-7.,-32.},{-36.,-44.+i*6},{-57.,-13.+i*6},{-76.-10*sin(i+t*5),-34.+13*i+9*sin(t*8+i)},3.4,0x201a2b);
 rib({-9,-31},{-18,-39},{-30,-31},{-41,-18},2.2,s.edge,.91);pop();
}

void tunic(Style s,double lean,double force,double wave,double lift){
 double k=lean*D;
 P left={-39,-10},right={37,1}; double drift=force*69+wave*13;
 P lft={-83-drift,(s.blue?151.:94.)-53*force+wave*11},rgt={83-drift*.33,74.-lift*48+wave*5};
 P low={12-drift,112+wave*9};
 m(left);curve({-55,24},lft+P{20.,-34.},lft);curve(lft+P{102.,20.},low+P{-21,9},low);l({30.-drift,81.-38*lift});curve({41.,66.},rgt+P{-17,-2},rgt);curve({62.,44.-46*lift},{41.,21},right);l(left);
 outline(lft,rgt,s.deep,s.mid,s.dark);
 for(int i=1;i<7;i++){
 double u=i/8.; P a=along(left,right,u),end=along(lft,low,u);
 rib(a,a+P{-17,47},end+P{11,-26},end,9+3*sin(i),i%2?s.dark:s.light,.58);
 }
 rib({34,-5},{30,27},rgt+P{-38,-21},rgt,16,s.dark);
 rib(lft,lft+P{34,-6},low+P{-32,8},low,3,s.glint,.64);
 for(int j:{0,1}){
 P end={-102-96*force-32*j,99-108*force+32*j+26*sin(t*10+j)};
 P b={-48.,-25.+38*j},d=end+P{76.,47*sin(t*9+j*3)};
 strand({-16,-14},b,d,end,18-j*6,s.blue?0x243085:0x201729,s.glint);
 }
 save(0,0,k);
 M(-35,3);C(-50,-29,-64,-64,-57,-88);C(-47,-113,-12,-127,16,-114);C(72,-105,54,-67,48,-50);L(35,0);
 outline({-54,-63},{55,-60},s.dark,s.mid,s.light);
 M(-53,-81);C(-39,-56,-47,-45,32,-26);C(3,-27,-8,-26,-27,-38);L(20,-9);L(-40,-7);fillink(s.deep,.74);
 rib({-32,-18},{-5,-45},{28,-24},{46,-61},15,s.dark,.77);
 rib({-34,-13},{-1,-19},{29,-19},{40,-44},7,s.light,.57);
 rib({-47,-102},{-30,-122},{28,-116},{43,-101},3,s.edge);
 M(-18,-106);L(-12,-145);L(14,-135);L(16,-92);L(2,-75);rim(0xc78482);
 M(-9,-130);L(17,-135);L(12,-103);L(-10,-111);fillink(0x794659,.71);
 M(-20,-119);L(18,-78);L(11,-62);L(-33,-109);rim(s.trim);
 M(17,-116);C(22,-105,-1,-65,-29,-9);L(-4,-8);C(28,-71,42,-90,24,-109);rim(s.trim);
 rib({21,-111},{26,-93},{-7,-43},{-24,-13},4,s.edge,.84);
 rib({32,-98},{37,-74},{9,-49},{-2,-11},7,s.deep,.54);
 if(!s.blue)flower(39,-70,10.6,1,.22);
 else{M(35,-84);L(44,-72);L(36,-62);L(29,-73);rim(0x5364a3,1,0xf2f0e8);}
 pop();
 save(0,-7,k*.49);M(-45,-15);C(-10,-10,10,-8,42,-14);L(45,8);C(8,15,-14,10,-44,7);
 outline({0,-14},{0,10},s.blue?0x4257b3:0x342935,s.blue?0x253890:0x201927,s.deep);
 for(int i=0;i<3;i++)rib({-43.,-9.+6*i},{-8.,-4.+i*4},{10.,-8.+i*6},{42.,-10.+6*i},2,s.light,.8);
 oval(-2,1,14,10,s.deep,1);rib({-13,-5},{-2,-13},{2,7},{10,8},6,s.light,.69);pop();
}
void hand(P a,double p,bool open){
 save(a.x,a.y,p*D);
 M(-12,-11);L(3,-14);L(16,-7);L(16,9);L(3,14);L(-12,10);rim(0xf3c2ad);
 for(int i=0;i<4;i++){
 double y=i*6-9,r=open?28+8*sin(i):13+3*sin(i);
 M(4,y);L(r-4,y+(open?i*2-4:0));L(r,y+2+(open?i*2-4:0));L(r-2,y+5+(open?i*2-4:0));L(4,y+5);rim(i==3?0xd7978c:0xf9cebe,.89,0x743c4a);}
 M(-8,-9);L(4,-15);L(11,-8);L(7,-4);L(-4,-2);rim(0xf5c3b1,1,0x793d48);
 pop();
}
void metal(P a,double angle,double opacity){
 if(opacity<.02)return;
 save(a.x,a.y,angle*D);
 M(22,-7);L(202,-4);L(231,0);L(201,4);L(22,7);shade({44,-7},{44,6},0xffffff,0x8d80ab,0xfff4ff);
 line(27,-6,213,-3,1.8,0xffddee,1);line(26,2,220,1,1,0xfceaff,.84);
 rect(-39,-5,64,10,0x120f20);for(int j=-36;j<=19;j+=6)line(j,-4,j+3,4,2,0xa8634e,.68);
 for(int z:{-1,1}){oval(21,z*14,6,14,0x713d22,1);oval(20,z*15,4,11,0xe69742,1);oval(18,z*14,1.6,9,0xffe3a7,1);}
 oval(21,0,9,12,0xe1ac57,1);oval(-40,0,5,7,0xe5a45d,1);
 star(202,0,10+6*sin(t*29),.04,.83);pop();
}
void sleeve(Style s,P a,P b,P d,bool far,double wind){
 P axis=(b-a).unit(),v=axis.perp(),g=(d-b).unit(),e=g.perp(),u=(axis+g).unit(),h=u.perp();
 auto q=[&](double x,double y){return along(a,b,x)+v*y;};
 auto f=[&](double x,double y){return along(b,d,x)+e*y;};
 auto r=[&](double x,double y){return b+u*x+h*y;};
 // A continuous contour encloses the shoulder, elbow and draped cuff.
 m(q(-.11,-24));curve(q(.12,-35),q(.48,-32),r(-12,-37+3*wind));
 curve(r(7,-42),r(22,-36),f(.44,-25));l(f(.5,-17));
 curve(f(.65,-15),f(.92,-12),f(.98,-11));l(f(.98,10));l(f(.48,17));l(f(.46,23));
 curve(f(.39,30),r(11,33),r(-6,29));curve(q(.44,28),q(.22,28),q(-.1,22));
 curve(q(-.35,16),q(-.38,-13),q(-.11,-24));
 outline(q(.39,-27),q(.39,25),s.dark,s.mid,s.light,.69,1.6);
 rib(q(-.05,-26),q(.56,-10),r(-6,-13),r(14,-27),17,s.deep,.55);
 rib(q(.08,21),q(.39,20),q(.41,1),r(5,-17),12,s.dark,.84);
 rib(q(.16,25),q(.44,26),q(.48,21),q(.81,17),3.2,s.glint,.79);
 rib(r(-30,-31),r(-10,-37),r(1,-12),r(3,17),11,s.deep,.67);
 rib(r(-32,4),r(-14,25),r(-5,23),f(.34,13),6,s.light,.64);
 rib(r(5,-36),r(17,-7),r(-1,5),f(.43,16),7,s.glint,.57);
 m(f(.38,-19));l(f(1,-10));l(f(1,11));l(f(.37,20));shade(f(.55,-15),f(.55,18),0x15101e,s.blue?0x243978:0x473a4c,0x151221);
 for(int i=0;i<6;i++){double x=.39+i*.1,w=17-i;rib(f(x,-w),f(x+.07,-6),f(x+.09,5),f(x+.03,w),2.7,0x090417,.79);
 rib(f(x+.02,0),f(x+.04,6),f(x+.04,9),f(x+.02,w),1.3,0xd5b9bf,.54);}
}

void act(initializer_list<K> ks,double ghost=0,double alpha=1){
 if(alpha<=.003)return;
 int id=abs(ks.begin()->n);
 bool foe=(id>=42&&id<=47)||id>=60; Style s(foe);int side,temp;
 Body q=tween(ks,t,side),before=tween(ks,t-.077,temp),after=tween(ks,t+.046,temp);
 side=foe?-side:side;
 double tm=frame/48.;
 double v=(after.x-before.x)*side;
 double rush=sat(abs(v)/143.+.36*abs(q.lean)/45.);
 double beat=sin(6*tm+foe*2),breeze=sin(9*tm+foe*3);
 double turn=0;
 if(!foe){
 if(mode==0&&t>5.4&&t<6.48)turn=360*smooth(t,5.49,6.36)-q.r;
 if(mode==1&&t>7.13&&t<7.81)turn=360*smooth(t,7.14,7.79)-q.r;
 }else if(mode==1&&t>=7.13&&t<8.12){
 turn=-360*smooth(t,7.15,8.06)-q.r;
 }
 double rotation=q.r+turn;
 if(!foe&&t>5.39&&t<6.47&&!mode)rotation=360*smooth(t,5.49,6.36);
 double lean=q.lean+1.4*beat;
 double turnDist=9;
 for(auto it=ks.begin()+1;it<ks.end();++it)
  if(((it-1)->n<0)!=(it->n<0)) turnDist=min(turnDist,abs(t-((it-1)->time+it->time)*.5));
 double pivot=smooth(turnDist,.115,0);
 lean*=1-.89*pivot;
 q.arm=mix(q.arm,unwrap(q.arm,91),pivot);q.shine=mix(q.shine,unwrap(q.shine,91),pivot);
 q.freeA=mix(q.freeA,unwrap(q.freeA,82),pivot);
 q.lx=mix(q.lx,-100,pivot);q.rx=mix(q.rx,100,pivot);
 q.ly=mix(q.ly,(q.ly+q.ry)*.5,pivot);q.ry=mix(q.ry,q.ly,pivot);
 double up=sin(tm*12)*1.55;
 q.y+=up;q.ly-=up;q.ry-=up;
 P axis=dir(lean-90),cross=dir(lean);
 P neck=axis*111,headPos=axis*144+cross*5;
 double headPhi=.43*lean+beat*3-2;
 P shoulder=axis*83-cross*22,farSh=axis*88+cross*22;
 P hand1=shoulder+dir(q.arm+beat*2)*q.reach,hand2=farSh+dir(q.freeA+3*breeze)*q.freeR;
 P elbow=solve(shoulder,hand1,85,-1),e2=solve(farSh,hand2,84,-1);
 double bottom=G-q.y-33; if(q.y>469 && abs(rotation)<14){q.ly=min(q.ly,bottom);q.ry=min(q.ry,bottom);}
 double tiltA=clamp((bottom-q.ly)/2.,0.,54.);
 double tiltB=clamp((bottom-q.ry)/2.,0.,48.);
 if(foe && !mode && t>9.45){tiltA=19;tiltB=16;}
 if(abs(rotation)>60&&abs(rotation)<310){tiltA=35;tiltB=23;}
 Joint a=limb({-17.,7},{q.lx,q.ly},1,tiltA*D),b=limb({17.,7},{q.rx,q.ry},1,tiltB*D);
 if(!foe&&q.ry<0)b.pitch=-.14;
 if(foe&&mode==0&&t>9.47){
 double f=smooth(t,9.47,9.66);
 a.knee.x=mix(a.knee.x,-27,f);a.knee.y=mix(a.knee.y,99,f);
 b.knee.x=mix(b.knee.x,8,f);b.knee.y=mix(b.knee.y,98,f);
 }
 glow(q.x,q.y-52,306,337,s.blue?0x2a4c91:0xb82458,.33*alpha);
 if(q.y>350)glow(q.x,G,286,21,s.edge,.29*alpha);
 if(ghost>.12&&abs(v)>71)for(int i=0;i<9;i++){
 double y=q.y-178+295*rnd(i*71+13);
 line(q.x-v*.34,y,q.x-v*(.65+.71*rnd(i*31+4)),y+(before.y-after.y)*.85,.5+2*rnd(i*241),s.edge,ghost*.39);
 }
 save(q.x,q.y,0,side,1);cairo_rotate(c,D*rotation);cairo_set_line_join(c,CAIRO_LINE_JOIN_ROUND);
 cairo_rectangle(c,-521,-517,1042,1034);cairo_clip(c);
 cairo_push_group(c);
 faceArt(s,headPos,headPhi,mix(rush,-.19,pivot),tm,rotation);
 sleeve(s,farSh,e2,hand2,true,breeze);hand(hand2,q.freeA,!foe);
 boot(a,0);pants(a,true,breeze);boot(b,0);pants(b,false,-breeze);
 tunic(s,lean,rush,breeze,sat((146-q.ry)/102));
 head(s,headPos,headPhi);
 sleeve(s,shoulder,elbow,hand1,false,breeze);
 if(q.blade>.5)metal(hand1,q.shine+2*sin(tm*7),1);
 hand(hand1,q.arm,false);
 if(pivot>.13){
  cairo_set_operator(c,CAIRO_OPERATOR_ATOP);rect(-471,-482,968,940,s.blue?0x4f87e9:0xe12865,pivot*.27);cairo_set_operator(c,CAIRO_OPERATOR_OVER);
 }
 if(ink>.01){cairo_set_operator(c,CAIRO_OPERATOR_ATOP);rect(-471,-482,968,940,0x140a1c,ink*.79);cairo_set_operator(c,CAIRO_OPERATOR_OVER);}
 auto group=cairo_pop_group(c);
 save(1.35,-1.2);col(s.edge,alpha*.84);cairo_mask(c,group);pop();
 cairo_set_source(c,group);cairo_paint_with_alpha(c,alpha);cairo_pattern_destroy(group);pop();
}

