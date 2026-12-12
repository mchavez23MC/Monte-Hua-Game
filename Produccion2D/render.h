void finish(S *s,int width,int height){
 cairo_surface_flush(s);
 auto d=cairo_image_surface_get_data(s);
 int w=width/8,h=height/8;
 vector<float> a(w*h),b(w*h),l(w*h);
 for(int y=0;y<h*8;y+=2)for(int x=0;x<w*8;x+=2){
 auto p=d+(y*width+x)*4; a[(y/8)*w+x/8]+=max(0.f,p[2]*.82f+p[0]*.18f-142.f)*.0625f;}
 for(int k=0;k<7;k++){
 for(int i=0;i<w*h;i++)b[i]=(a[max(0,i-1)]+a[i]*2+a[min(w*h-1,i+1)])*.25;
 for(int i=0;i<w*h;i++)a[i]=(b[max(0,i-w)]+b[i]*2+b[min(w*h-1,i+w)])*.25;
 if(k==0)l=a;}
 double fade=smooth(frame,0,5)*smooth(frame,mode?469:364,mode?456:350);
 vector<unsigned char> scan(width*3);
 jpeg_compress_struct j;jpeg_error_mgr err;j.err=jpeg_std_error(&err);jpeg_create_compress(&j);
 char path[256];sprintf(path,"frames/%d_%04d.jpg",mode,frame);FILE *f=fopen(path,"wb");jpeg_stdio_dest(&j,f);
 j.image_width=width;j.image_height=height;j.input_components=3;j.in_color_space=JCS_RGB;jpeg_set_defaults(&j);jpeg_set_quality(&j,96,TRUE);jpeg_start_compress(&j,TRUE);
 for(int y=0;y<height;y++){
 double v=min(h-1.001,max(0.,y*.125-.5)),fy=v-int(v);
 for(int x=0;x<width;x++){
 double u=min(w-1.001,max(0.,x*.125-.5)),fx=u-int(u);
 int i=int(v)*w+int(u);auto interp=[&](int i){return (a[i]*.85+l[i]*.51);};
 double r=mix(mix(interp(i),interp(i+1),fx),mix(interp(i+w),interp(i+w+1),fx),fy);
 auto p=d+(y*width+x)*4;
 double gr=(rnd(97*(y*width+x)+frame*933452)-.5)*4.;
 scan[x*3]=clamp((p[2]+r+gr)*fade,0.,255.);scan[x*3+1]=clamp((p[1]+r*.32+gr)*fade,0.,255.);scan[x*3+2]=clamp((p[0]+r*.63+gr)*fade,0.,255.);}
 JSAMPROW row=scan.data();jpeg_write_scanlines(&j,&row,1);}
 jpeg_finish_compress(&j);jpeg_destroy_compress(&j);fclose(f);
}
int main(int argc,char**argv){
 mode=atoi(argv[1]);int width=atoi(argv[2]),height=width*9/16,step=atoi(argv[3]);
 for(int i=0;i<72;i++){char path[80];sprintf(path,"art/%d.png",i);spr[i]=cairo_image_surface_create_from_png(path);if(cairo_surface_status(spr[i]))return 1;}
 for(int i=atoi(argv[4]);i<atoi(argv[5]);i+=step){
 frame=i;double sec=i/48.;t=mode?sec+1.02+(sec>=1.90?.51:0)+(sec>=4.44?.68:0):sec+1.15+(sec>=1.27?.64:0)+(sec>=2.66?.52:0)+(sec>=5.18?.49:0);double clock=t;t=sec;auto out=cairo_image_surface_create(CAIRO_FORMAT_RGB24,width,height);c=cairo_create(out);cairo_scale(c,width/W,height/H);
 rect(0,0,W,H,0x010003);motes(false,0);
 t=clock;if(mode)vendaval();else empalizada();t=sec;
 motes(true,.32*t+ease(1.65,2.3)*2+ease(8.,9.7)*3);
 rect(0,0,W,H,0xffefef,hit*.75);
 cairo_destroy(c);finish(out,width,height);cairo_surface_destroy(out);
 }
}

