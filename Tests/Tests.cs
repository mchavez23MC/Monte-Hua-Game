using System;
using MonteHua;
class Tests
{
 static Dojo d;
 static void Test(bool a,string message){
 if(!a)throw new Exception(message+" "+d.State+" "+d.X+" "+d.Y+" "+d.SpriteIndex());
 Console.WriteLine("OK: "+message);}
 static void Play(int ticks,Controls i=default){
  for(int j=0;j<ticks;j++){
   d.Tick(1.0/60,i); i.Jump=i.Dash=i.Punch=false;
   if(d.SpriteIndex()<0||d.SpriteIndex()>125||d.X<157||d.X>1826||d.Y<0||d.Y>311||d.CameraLeft<0||d.CameraLeft>575)throw new Exception("bounds");
  }
 }
 static void BreakCurrentSeal(){
  int before=d.Seals;
  int dir=Math.Sign(d.Target-d.X);
  for(int h=0;h<250 && (d.Target-d.X)*dir>150;h++)Play(1,new Controls{Axis=dir});
  for(int tries=0;d.Seals==before && !d.Finished() && tries<200;tries++){
   int face=Math.Sign(d.Target-d.X);
   if(Math.Abs(d.Target-d.X)>150)Play(1,new Controls{Axis=face});
   else Play(22,new Controls{Axis=face,Punch=true});
  }
 }
 static void Main(){
  d=new Dojo();
  Play(55);Test(d.State==Move.Idle && d.Y==0,"spawn");
  Play(3,new Controls{Axis=1});Test(d.SpriteIndex()>=36&&d.SpriteIndex()<96,"walk while speeding up");
  Play(30,new Controls{Axis=1});Test(d.SpriteIndex()>=96&&d.SpriteIndex()<=125,"run");
  Play(31,new Controls{Jump=true});Test(d.Y>215&&d.State==Move.Jump,"jump");
  double start=d.X;Play(17,new Controls{Dash=true,Axis=-1});Test(d.State==Move.Dash&&d.X<start-330,"air dash");
  Play(82);Test(d.Y==0&&d.State==Move.Idle,"land");
  d.Reset(false);Play(60);
  for(int k=0;k<Dojo.TotalSeals;k++){
    BreakCurrentSeal();
    Test(d.Seals==k+1,"seal "+k); Play(45);
    if(k==0)Test(d.Current is WaveSeal,"second seal is WaveSeal");
  }
  Test(d.State==Move.Win,"success");
  d.Reset(false);Play(60);Play(30,new Controls{Axis=1});Play(600);
  Test(d.Current is TrainingSeal&&!d.Current.Pulses&&!d.Wave&&d.Health==5,"training seal no waves");
  var twin=new TwinSeal();
  bool holdsFour=true;
  for(int i=0;i<4;i++){twin.RecibirDanio(1);if(twin.Broken)holdsFour=false;}
  twin.RecibirDanio(1);
  Test(holdsFour&&twin.Broken&&twin.Vida==0,"twin seal takes 5 hits");
  d.Reset(false,2);Test(d.Health==2,"reset with 2 health");
  d.Reset(false);Play(60);BreakCurrentSeal();Play(45);Play(1800);Test(d.State==Move.Lost,"loss");
  d.Reset(true);Play(60);Play(2000,new Controls{Axis=1});
  Test(d.Health==5&&d.X==1826&&!d.Wave,"practice and limits");
  d.Reset(false);Play(60);d.X=d.Target-120;Play(30,new Controls{Punch=true});
  Test(d.Strength==2&&d.State==Move.Idle,"one slash takes one point");
  d.X=d.Target+400;Play(30,new Controls{Punch=true});
  Test(d.Strength==2,"slash out of reach does nothing");
  d.Reset(false);Play(60);BreakCurrentSeal();Play(45);d.X=d.Target-220;d.NextPulse=.1;Play(60,new Controls{Jump=true});
  Test(d.Health==5,"avoid pulse via jump");
  d.Reset(false);Play(60);BreakCurrentSeal();Play(45);d.X=d.Target-220;d.NextPulse=.1;Play(60,new Controls{Dash=true});
  Test(d.Health==5,"avoid pulse via dash");
  var random=new Random(62);
  for(int i=0;i<20000;i++){
    if(d.Finished())d.Reset(false);
    Play(1,new Controls{Axis=random.Next(-1,2),Jump=random.Next(90)==0,Dash=random.Next(70)==0,Punch=random.Next(25)==0});
  }
  Test(true,"20000 random frames within bounds");
 }
}
