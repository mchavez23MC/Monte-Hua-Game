#include "base.h"
#include <jpeglib.h>
#include <cstdint>
const double TA=2*PI;
double mix(double a,double b,double f){return a+(b-a)*f;}
double hit,quake,ink;
int frame,mode;
int rose=0xff226a,ice=0x4bafff;
double height[]={482,458,385,455,488,345,355,383,401,356,381,402,475,373,428,458,425,330,460,460,460,460,460,460,406,429,390,422,382,470,348,269,333,424,397,363, 454,309,442,330,450,418, 466,362,418,377,318,139, 357,333,305,349,395,452,398,397,390,427,309,468, 436,330,319,426,383,354,345,427,310,280,323,451};
struct K{double time;int n;double x,y=0,z=1,r=0;};
#include "animar.h"
void scene(double zoom=1,double x=704,double y=396,double rot=0,bool floor=true){
 save(704,396,rot*PI/180,zoom,zoom);cairo_translate(c,-x,-y);
 if(floor){
 glow(704,660,950,152,0x8e1649,.19);
 for(int j=1;j<93;j++){
 double X=1600*rnd(j*53)-102,Y=651+pow(rnd(j*97),2)*113;
 line(X,Y,X+100*rnd(j+12),Y,.2+rnd(j),0xfa6791,.07+.11*rnd(j+8));
 if(j%2==0)petal(X,Y,6+8*rnd(j+15),.3*sin(j),1.2,colors[j%6],.41);
 }}}
void motes(bool front,double gust=0){
 for(int i=front?85:0;i<(front?100:85);i++){
 double q=i*38.4,z=rnd(i*123+9),v=(front?1.77:.65)+z*.6;
 double X=fmod(4500+rnd(q+3)*1700+(t*60+gust*111)*v+31*sin(t*2+q),1700.)-140;
 double Y=fmod(5000+rnd(q+7)*1000+t*61*v+31*sin(t*2.12+q),1000.)-100;
 double l=(front?16+39*pow(z,3):2+10*z);
 petal(X,Y,l,q+t*v*1.8,t*3.8+q,colors[i%6],front?.76:.32+.46*z);
 }}
void speed(double intensity,double angle=0,bool radial=false,double x=704,double y=396){
 if(intensity<=0)return;
 save(x,y,angle);for(int j=1;j<=145;j++){
 int seed=77*j+int(frame/3)*232;double u=rnd(seed),v=rnd(seed+5);
 double a=radial?TA*u:0;
 save(0,0,a);double X=radial?310+v*640:-1130+2060*u,Y=radial?0:-840+1650*v;
 double l=(radial?440:735)*rnd(seed+1),h=.18+2.7*pow(rnd(seed+11),3);
 M(X,Y);L(X+l*.83,Y-h);L(X+l,Y);col(j%4?0xf8659d:0xffdfef,intensity*(.11+.64*rnd(seed+2)));cairo_fill(c);pop();
 }pop();
}
void slash(double when,double dur,double x,double y,double X,double Y,double bend,double width=15,int hue=0xff226a){
 double p=(t-when)/dur;if(p<=0||p>=1)return;
 double end=sat(p*3.6),start=pow(sat((p-.29)/.71),1.5),life=1-smooth(p,.36,1.);
 double len=hypot(X-x,Y-y);
 save(x,y,atan2(Y-y,X-x));
 for(int j=0;j<20;j++){
 double a=j<3?start:mix(start,end,rnd(j*101+11)*.69),b=j<3?end:mix(a,end,.32+.68*rnd(77*j));
 double offset=j<3?0:width*(rnd(j*71)-.5)*3.7;
 double wid=width*(j==0?1.27:j==1?.58:j==2?.24:.013+.078*rnd(79*j));
 for(int side:{1,-1})for(int i=0;i<=42;i++){
 double f=side==1?i/42.:1-i/42.,q=mix(a,b,f),w=sin(f*PI);
 double yy=4*bend*q*(1-q)+offset*(.38+.62*w)+side*wid*w*(.84+.16*rnd(j*31+i+frame/2));
 if(!i&&side==1)M(q*len,yy);else L(q*len,yy);}
 col(j==2?0xfff3fe:j==1?0xffbcde:j>3&&j%2?0xffd3e0:hue,life*(j==0?.49:j<3?1:.67));cairo_fill(c);}
 pop();
}
void arc(double when,double dur,double x,double y,double rx,double ry,double tilt,double from,double sweep,double width=11,int hue=0xff287b){
 double p=(t-when)/dur;if(p<=0||p>=1)return;
 save(x,y,tilt);double a=pow(sat((p-.2)/.8),1.26),b=sat(p*1.84),life=smooth(p,1,.67);
 for(int j=0;j<13;j++){
 double o=j<3?0:(rnd(j*53)-.5)*width*4,w=j==0?1.32:j==1?.62:j==2?.23:rnd(953*j)*.1;
 for(int side:{1,-1})for(int i=0;i<=84;i++){
 double f=side>0?i/84.:1-i/84.,k=from+sweep*mix(a,b,f),d=o+width*side*w*pow(sin(f*PI),.7);
 double X=cos(k)*(rx+d),Y=sin(k)*(ry+d);
 if(i==0&&side==1)M(X,Y);else L(X,Y);}
 col(j==2?0xffffff:j==1?0xffc1df:j%2?0xff7baa:hue,life*(j==0?.58:j<3?1:.68));cairo_fill(c);}
 pop();
}
void blow(double when,double x,double y,double power=1,int hue=0xff457e){
 double d=t-when;if(d<0||d>1.4)return;
 double l=exp(-d*11)*power;
 glow(x,y,370,336,hue,l*.99);glow(x,y,535,20,0xffb5de,l);star(x,y,278*l,.18,l);
 for(int i=1;i<=128;i++){
 int n=i*47;double a=TA*rnd(n),p=rnd(n+4),q=(1-exp(-d*(3.6+p)))*power;
 double r=q*(82+420*rnd(n+8)),X=x+r*cos(a)+33*d*sin(n+d*3),Y=y+r*sin(a)-119*d+239*d*d;
 if(i<=67){
 double h=smooth(d,.39,.07);if(h<.01)continue;
 double len=(.17+p)*87*h;
 line(X,Y,X+len*cos(a),Y+len*sin(a),.58+2.7*p,i%3?hue:0xffecfb,h);
 }else petal(X,Y,(6+p*17)*power,a+d*(4+p*6),a*3+d*8,colors[i%6],smooth(d,1.28,.43));
 }}
void impact(initializer_list<double> times){
 hit=quake=ink=0;
 for(auto u:times)if(t>=u&&t<u+.32){double p=t-u;
 quake+=10*exp(-p*12);hit+=.48*exp(-p*34);ink+=.72*exp(-p*32);}
 save(quake*sin(frame*42.),quake*cos(frame*13.7));}

double span(double a,double b){return ramp(t,a,b);}
double ease(double a,double b){return smooth(t,a,b);}
void rise(double t0,double dur){
 double v=span(t0,t0+dur);if(v<=0||v>=1)return;
 for(int i=0;i<126;i++){
 int n=i*61; double p=fmod(1+v+rnd(n),1.),x=1408*rnd(n+3),y=980*p-83;
 line(x,y,x+6,y+65*rnd(n+12),.2+1.8*rnd(n+1),0xff77bb,.34*sin(PI*v));}
}
void empalizada(){
 impact({2.25,3.39,3.91,4.31,6.58,8.14,9.23,9.65});
 if(t<2.42){
 double f=ease(1.1,2.4);speed(ease(1.5,2.19),-.05);
 scene(.94+.46*pow(f,3),704,412-42*f,-4*f);
 act({{1,42,1150},{1.38,44,1144},{1.64,62,1130},{1.82,43,1100,427},{1.98,60,978},{2.13,61,899},{2.24,44,867},{2.38,44,901}},ease(1.65,2)*ease(2.36,2.18));
 act({{1,0,220},{1.22,1,225},{1.37,51,212},{1.46,48,204},{1.55,30,202},{1.61,49,253},{1.68,6,304},{1.74,7,357},{1.8,8,406},{1.87,9,447},{1.94,50,503},{2,5,534},{2.09,51,551},{2.16,33,563},{2.23,1,554},{2.34,1,569}},ease(1.5,1.85)*ease(2.31,2.08));
 blow(1.56,235,641,.57);
 slash(2.07,.44,1170,143,618,475,113,13,ice);
 slash(2.16,.34,371,620,812,206,91);
 blow(2.24,703,365,.85,0xffac70);pop();
 }else if(t<4.45){
 speed(1-.54*ease(3.06,3.3),-.1);
 scene(1.4-.44*ease(3.06,4.22),704+123*ease(3.44,4.4),370+55*ease(3.06,3.44)-72*ease(4.22,4.45),-4+7*ease(3.06,3.41)-7*ease(3.9,4.35));
 act({{3.06,44,901},{3.19,60,943},{3.31,61,904},{3.39,65,888},{3.51,45,926,408},{3.68,71,1009},{3.8,60,1006},{3.91,63,982},{4.06,64,1048,429},{4.26,65,1052},{4.32,64,1095,396},{4.45,64,1145,211,1,0}});
 act({{3.06,1,569},{3.13,51,501},{3.21,25,513},{3.3,27,575},{3.37,28,652},{3.46,28,680},{3.56,24,694},{3.63,49,733,453},{3.73,54,735,406},{3.82,37,739,394},{3.895,39,751,413},{3.96,39,787,413},{4.04,37,758,455},{4.11,2,738},{4.17,51,792},{4.24,52,821},{4.30,34,875},{4.44,15,901,329}},.27);
 slash(3.28,.24,505,496,937,430,-16,9);blow(3.38,859,461,.7);
 arc(3.74,.43,765,437,289,81,-.23,2.1,3.9,11);blow(3.904,969,392,.91);
 slash(4.21,.43,544,628,1172,63,224,28);blow(4.309,1028,404,1.03);pop();
 }else if(t<7.49){
 double f=ease(4.97,5.88);rise(4.96,1.23);
 scene(.84+.12*ease(5.38,4.97)+.32*ease(5.6,6.53)-.24*ease(6.62,7.13),827-149*ease(4.97,5.49)+70*ease(5.63,6.6)+118*ease(6.6,7.41),353+20*f,-4+8*f,false);
 act({{4.96,64,1145,211,1,0},{5.08,66,1120,194,1,5},{5.26,46,977,188,1,12},{5.47,66,915,210,1,22},{5.74,64,931,244,1,14},{6.02,68,958,286,1,-14},{6.25,68,971,347,1,-5},{6.51,71,964,410,1,12},{6.58,65,971,433},{6.69,45,995,425},{6.85,64,1083,402},{7.08,66,1138,425,1,13},{7.28,46,1116,462,1,12},{7.5,46,1086,476,1,8}},.17);
 act({{4.96,15,901,323},{5.06,3,858,344},{5.19,4,680,393},{5.32,36,549,378},{5.45,54,499,312},{5.56,37,536,276,1,16},{5.68,37,567,240,1,59},{5.78,38,584,226,1,-49},{5.93,38,603,238,1,6},{6.09,38,617,262,1,64},{6.205,37,651,307,1,-63},{6.33,54,669,352,1,-23},{6.47,37,691,382,1,0},{6.56,39,709,422},{6.636,39,731,423},{6.74,54,728,397},{6.83,55,749,345},{6.94,56,756,313},{7.06,3,781,295},{7.21,57,812,303},{7.36,57,794,316,1,-9},{7.5,57,779,328,1,-4}},.4);
 slash(5.02,.76,1133,711,543,236,-102,16);
 arc(5.48,.96,600,278,292,240,.21,2.6,6.3,15);
 arc(5.56,.82,600,278,319,259,.21,2.7,5.6,4);
 slash(6.465,.37,624,347,1044,434,62,11);blow(6.569,951,422,1.2);
 arc(6.73,.67,811,323,356,116,.1,3.3,6.15,16);pop();
 }else if(t<10.57){
 double f=ease(7.98,8.36);speed(.56*ease(8.66,8.14),1.04);scene(.92+.23*ease(8.4,9.22)-.26*ease(9.23,9.68),866-84*f,373+18*f,4-4*f,t>=8.59);
 act({{7.98,46,1086,476,1,8},{8.14,68,1044,465},{8.28,45,1052,476},{8.5,66,1075,525,1,12},{8.69,64,1098,503},{8.89,65,1122},{9.05,70,1111},{9.23,64,1103,469},{9.35,66,1156,376,1,16},{9.52,46,1192,452,1,22},{9.64,47,1160},{9.72,47,1172,547,1,-5},{9.84,47,1179},{10.5,47,1187}});
 act({{7.98,57,779,328,1,-4},{8.046,40,797,341},{8.14,40,860,375},{8.23,14,856,484},{8.32,58,822},{8.47,32,771},{8.61,48,651},{8.78,51,585},{8.91,12,528},{9.08,33,516},{9.178,34,559},{9.23,35,618},{9.36,35,644},{9.51,14,608},{9.69,2,561},{9.88,51,532},{10.02,1,495},{10.21,59,516},{10.4,59,526}},.22);
 slash(7.99,.41,569,28,1196,624,38,29);blow(8.13,964,477,1.17);blow(8.31,810,650,.6);
 for(int i=0;i<9;i++){
 double x=754+i*66;
 slash(8.48+i*.058,.81,x,731,x+(i==0?0:i%2?256:-266),-119,-11,8+(i%3)*3);}
 for(int j=-3;j<=3;j++)slash(9.16+.021*abs(j),.6,714+j*33,716,1098+j*193,-115,j*17,21);
 blow(9.22,1106,422,1.47);blow(9.64,1223,636,.91);
 pop();
 
 }
 pop();
}

#include "vent.h"
#include "render.h"
