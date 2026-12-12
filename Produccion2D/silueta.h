struct P{
 double x,y;
 P operator+(P q)const{return {x+q.x,y+q.y};}
 P operator-(P q)const{return {x-q.x,y-q.y};}
 P operator*(double v)const{return {x*v,y*v};}
 P perp()const{return {y,-x};}
 double len()const{return hypot(x,y);}
 P unit()const{return *this*(1/max(.001,len()));}
};
void m(P p){M(p.x,p.y);}void l(P p){L(p.x,p.y);}
void curve(P a,P b,P d){C(a.x,a.y,b.x,b.y,d.x,d.y);}
void fillink(int color,double alpha=1){col(color,alpha);cairo_fill(c);}
void rim(int color,double w=1.55,int edge=0x17131c){
 cairo_close_path(c);col(color);cairo_fill_preserve(c);col(edge);cairo_set_line_width(c,w);cairo_stroke(c);
}
void shade(P from,P to,int a,int b,int d,double mid=.56){
 auto *pat=cairo_pattern_create_linear(from.x,from.y,to.x,to.y);
 auto add=[&](double pos,int color){cairo_pattern_add_color_stop_rgb(pat,pos,(color>>16)/255.,((color>>8)&255)/255.,(color&255)/255.);};
 add(0,a);add(mid,b);add(1,d);cairo_set_source(c,pat);cairo_fill_preserve(c);cairo_pattern_destroy(pat);
 col(0x18151c);cairo_set_line_width(c,1.6);cairo_stroke(c);
}
void tint(P p,P q,int a,int b,int d,double f=.52,double alpha=1,bool stroke=false){
 auto pat=cairo_pattern_create_linear(p.x,p.y,q.x,q.y);
 auto add=[&](double u,int k){cairo_pattern_add_color_stop_rgba(pat,u,(k>>16)/255.,((k>>8)&255)/255.,(k&255)/255.,alpha);};
 add(0,a);add(f,b);add(1,d);cairo_set_source(c,pat);
 if(stroke)cairo_fill_preserve(c);else cairo_fill(c);cairo_pattern_destroy(pat);
}
void stitch(double width,int tone,double a=1){
 col(tone,a);cairo_set_line_width(c,width);cairo_stroke(c);
}
void outline(P a,P b,int c1,int c2,int c3,double m=.5,double w=1.55){
 cairo_close_path(c);tint(a,b,c1,c2,c3,m,1,true);stitch(w,0x151317);
}
P along(P a,P b,double u){return a+(b-a)*u;}
struct Joint{P hip,knee,foot;double pitch,phase;};
void boot(Joint j,double turn){
 P k=j.knee,foot=j.foot,axis=(foot-k).unit(),side=axis.perp();
 auto b=[&](double u,double v){return along(k,foot,u)+side*v;};
 m(b(-.05,-15));curve(b(.27,-20),b(.38,-18),b(.74,-12));
 l(b(.88,-13));l(b(.92,-15));l(b(1.075,-11));l(b(1.09,12));l(b(.96,14));l(b(.89,12));
 curve(b(.66,11),b(.37,18),b(.23,18));l(b(-.07,15));
 outline(b(.5,-17),b(.5,17),0x252129,0x49454b,0x252127,.61);
 m(b(.15,-14));curve(b(.48,-12),b(.74,-8),b(.92,-7));l(b(.90,-11));l(b(.31,-16));fillink(0x18151b,.61);
 m(b(.11,-15));curve(b(.51,-7),b(.74,-8),b(.93,-6));l(b(.94,-5));l(b(.16,-9));fillink(0x574f56,.6);
 m(b(.25,2));l(b(.87,5));l(b(.71,6));l(b(.29,11));fillink(0x8d8187,.26);
 m(b(.18,-18));curve(b(.22,-1),b(.24,4),b(.18,18));l(b(.32,17));l(b(.48,-10));l(b(.43,-16));fillink(0x221e25,.53);
 m(b(.87,-12));curve(b(.92,-6),b(.93,5),b(.87,12));l(b(.97,15));curve(b(1.03,-2),b(.95,-8),b(.94,-15));rim(0x363139,1.18);
 m(b(.88,-10));curve(b(.92,-5),b(.94,9),b(.88,11));stitch(.97,0x998d94,.51);
 // Continuous leather around the ankle, low heel and slightly rounded toe.
 save(foot.x,foot.y,j.pitch);
 if(turn>0){
  // The trailing shoe turns from a frontal view into profile.
  double x=50-33*turn,r=12-13*turn;
  M(-12,-4);C(-15,4,-18,16,-18,23);
  C(-19,37,x-2,37,x,30);
  C(x+5,20,r+8,17,r+5,12);L(12,-2);C(7,1,1,2,-12,-4);
  outline({2,0},{6,35},0x201d23,0x4b4750,0x28242d,.58,1.42);
  M(-17,25);C(-8,29,x-4,30,x+1,26);L(x,31);C(x-6,36,-10,35,-17,30);fillink(0x1a161f);
  M(-16,26);C(0,30,x-4,29,x,27);stitch(1.1,0xbdb1b5,.57);
  M(-12,3);L(11,1);L(9,9);L(3,7);L(-7,10);fillink(0x231e26);
  M(3,15);C(r+2,22,x-5,18,x-3,24);L(r+1,21);fillink(0x847781,.67);
  pop();return;
 }
 M(-12,-4);C(-14,5,-18,7,-17,21);L(-16,33.1);L(-2,33.1);L(1,30);
 C(15,31,29,37,46,33);C(53,31,54,26.8,50,23);
 C(46,19,38,20,34,18.7);C(25,17,17,10,12,-2);
 C(7,1,1,2,-12,-4);
 outline({2,-3},{6,33},0x201d23,0x47434b,0x2c292f,.58,1.43);
 M(-16,24);C(-2,21,21,33,43,29);L(51,27);C(49,37,27,33,17,32);L(1,30);L(-2,33);L(-16,33);fillink(0x1f1b22);
 M(-13,22);C(-7,15,-2,7,5,5);L(-5,4);L(-9,0);L(-13,7);fillink(0x242028);
 M(-13,1);C(-8,5,-4,6,10,2);L(15,9);L(6,7);L(11,11);L(2,9);L(-5,11);fillink(0x19151c,.91);
 M(8,8);C(21,11,20,22,44,21);C(37,26,31,21,22,22);L(24,20);fillink(0x6b6068,.84);
 M(-12,24);C(3,21,31,36,51,27);stitch(.96,0xb0a1a7,.53);
 M(33,27);C(36,22,44,20,48,24);L(45,23);L(39,24);fillink(0xaea1a4,.66);
 M(32,20);C(35,22,31,23,30,28);stitch(.85,0x1c181f,.81);
 M(-6,7);L(-3,9);L(6,6);fillink(0x8a7f85,.44);
 pop();
}
void pants(Joint j,bool far,double sway){
 P h=j.hip,k=j.knee,r=(k-h).unit(),out=r.perp(),s=(j.foot-k).unit();
 double bend=(r-s).len(),fl=1.6*sway;
 auto g=[&](double a,double w){return along(h,k,a)+out*w;};
 P N=(r+s).unit(),Y=N.perp();
 auto e=[&](double a,double w){return k+N*a+Y*w;};
 // One silhouette from high hip down into the gathering. The lower folds
 // compress against the shin while the long crease follows the knee.
 m(g(-.08,-27));curve(g(.1,-35),g(.26,-34),g(.47,-31));
 curve(g(.58,-31+fl),g(.64,-34+fl),g(.70,-30));
 curve(g(.8,-26),e(-10,-32),e(0,-31));
 curve(e(9,-30),e(9,-22),e(15,-20));
 curve(e(19,-11),e(19,2),e(16,16));
 l(e(12,20));l(e(10,23));curve(e(1,29),e(-6,32),g(.82,30));
 curve(g(.63,31),g(.41,34),g(.19,33));l(g(-.05,30));cairo_close_path(c);
 auto cp=cairo_copy_path(c);
 outline(g(.5,-31),g(.5,32),0x2b262c,0x4a444b,0x363037,.54,1.62);
 save();cairo_append_path(c,cp);cairo_path_destroy(cp);cairo_clip(c);
 m(g(.1,-30));l(g(.23,21));curve(g(.39,8),g(.52,-6),g(.68,-26));l(g(.54,-18));l(g(.73,-29));
 tint(g(.28,3),g(.77,-19),0x15131b,0x262229,0x363039,.53,.78);
 double q=5.5*bend;
 m(g(.28,28));curve(g(.55,20),g(.83,1-q),e(-5,-24));l(e(-15,-20));
 curve(g(.70,-1-q),g(.51,4),g(.28,28));fillink(0x2c272f,.79);
 m(g(.48,-20));curve(g(.58,-22),g(.62,-26),g(.76,-27+fl));l(g(.66,-24));l(g(.54,-16));fillink(0x211d24,.71);
 m(g(.43,11));curve(g(.49,6),g(.55,-8),g(.72,-13));l(g(.62,-8));l(g(.58,-5));fillink(0x61545d,.46);
 m(g(.38,19));curve(g(.67,6),e(-24,-7),e(-6,-21));curve(e(-9,-8),g(.62,18),g(.38,19));fillink(0x272329,.72);
 m(g(.39,21));curve(g(.53,14),e(-23,8),e(-8,-6));curve(e(-18,11),g(.63,21),g(.39,21));fillink(0x615962,.44);
 m(g(.32,20));curve(g(.42,26),g(.59,31+fl),e(-6,20));l(g(.71,27));l(g(.48,30));fillink(0x746772,.33);
 m(g(.45,-10));curve(g(.57,-12),g(.61,-21),g(.68,-29));l(g(.65,-24));l(g(.52,-18));fillink(0x786c76,.35);
 m(e(-22,-25));curve(e(-11,-23),e(-8,-16),e(-10,-5));l(e(-1,-19));fillink(0x2d282f,.83);
 m(e(-7,-32));curve(e(3,-20),e(10,-9),e(-4,19));l(e(8,8));l(e(3,20));l(e(-7,31));
 l(e(24,24));l(e(26,-29));tint(e(0,2),e(19,5),0x332e35,0x211d24,0x141117,.8);
 m(e(4,-20));curve(e(16,-4),e(8,10),e(4,18));curve(e(14,11),e(15,-5),e(4,-20));fillink(0x151219,.93);
 m(e(14,-20));curve(e(18,-10),e(16,10),e(12,17));stitch(1,0x655860,.61);
 pop();
}
