#include <cairo.h>
#include <cmath>
#include <algorithm>
#include <vector>
#include <cstdio>
#include <cstdlib>
#include <string>
#include <glob.h>
using namespace std;
using S=cairo_surface_t;
const double PI=M_PI,W=1408,H=792,G=650;
int vid;double t;
cairo_t *c;S *bg,*spr[80];
double sat(double x){return clamp(x,0.,1.);}
double ramp(double x,double a,double b){return sat((x-a)/(b-a));}
double ss(double x){x=sat(x);return x*x*(3-2*x);}
double smooth(double x,double a,double b){return ss((x-a)/(b-a));}
double rnd(unsigned n){n=n*2654435761u;n=(n^(n>>16))*2246822519u;n=(n^(n>>13))*3266489917u;return (n^(n>>16))/4294967296.;}
void col(int h,double a=1){cairo_set_source_rgba(c,(h>>16)/255.,((h>>8)&255)/255.,(h&255)/255.,sat(a));}
void rect(double x,double y,double w,double h,int color,double a=1){col(color,a);cairo_rectangle(c,x,y,w,h);cairo_fill(c);}
void M(double x,double y){cairo_move_to(c,x,y);}
void L(double x,double y){cairo_line_to(c,x,y);}
void C(double a,double b,double d,double e,double f,double g){cairo_curve_to(c,a,b,d,e,f,g);}
void line(double x,double y,double u,double v,double size,int color,double a){col(color,a);M(x,y);L(u,v);cairo_set_line_width(c,size);cairo_stroke(c);}
void save(double x=0,double y=0,double r=0,double sx=1,double sy=1){cairo_save(c);cairo_translate(c,x,y);cairo_rotate(c,r);cairo_scale(c,sx,sy);}
void pop(){cairo_restore(c);}
void oval(double x,double y,double w,double h,int color,double a){if(w<=0||h<=0)return;save(x,y,0,w,h);col(color,a);cairo_arc(c,0,0,1,0,2*PI);cairo_fill(c);pop();}
void glow(double x,double y,double w,double h,int color,double a){if(w<=0||h<=0||a<.001)return;save(x,y,0,w,h);auto p=cairo_pattern_create_radial(0,0,0,0,0,1);for(double k:{0.,.3,.65,1.})cairo_pattern_add_color_stop_rgba(p,k,(color>>16)/255.,((color>>8)&255)/255.,(color&255)/255.,a*(1-k)*(1-k));cairo_set_source(c,p);cairo_rectangle(c,-1,-1,2,2);cairo_fill(c);cairo_pattern_destroy(p);pop();}
void petal(double x,double y,double len,double rot,double roll,int color,double a){
if(a<.01||x<-90||x>1500||y>850||y<-90||len<.2)return;
save(x,y,rot,len,len*(.1+.9*abs(cos(roll))));M(-.68,.03);C(-.34,-.43,.42,-.53,.56,-.12);L(.42,0);L(.58,.09);C(.39,.49,-.21,.42,-.68,.03);col(color,a);cairo_fill(c);
M(-.65,.03);C(-.2,-.12,.29,.12,.54,-.1);C(.36,-.44,-.24,-.45,-.65,.03);col(0xffe7de,.44*a);cairo_fill(c);pop();}
int colors[]={0xfd4377,0xff86b1,0xffb8d0,0xffe6ee,0xe91e63,0xff649c};
void flower(double x,double y,double r,double a,double rot=0){save(x,y,rot);for(int i=0;i<5;i++){cairo_rotate(c,PI*.4);petal(r*.55,0,r*.87,0,0,0xff4077,a);line(0,0,.44*r,0,.026*r,0xffedb7,a);oval(.4*r,0,.05*r,.05*r,0xfff4c4,a);}oval(0,0,.13*r,.13*r,0xffedb7,a);pop();}
void star(double x,double y,double r,double rot,double a){if(a<=0||r<=0)return;save(x,y,rot);M(-r,0);L(-.07*r,-.06*r);L(0,-r*.7);L(.07*r,-.06*r);L(r,0);L(.07*r,.06*r);L(0,r*.7);L(-.07*r,.06*r);col(0xfff8db,a);cairo_fill(c);pop();}
