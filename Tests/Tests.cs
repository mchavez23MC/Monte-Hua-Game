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
   d.Tick(1.0/60,i); i.Jump=i.Dash=i.Punch=i.Special=false;
   if(d.SpriteIndex()<0||d.SpriteIndex()>125||d.X<157||d.X>1826||d.Y<0||d.Y>311||d.CameraLeft<0||d.CameraLeft>575)throw new Exception("bounds");
  }
 }
 static void Main(){
  d=new Dojo();
  Play(55);Test(d.State==Move.Idle && d.Y==0,"spawn");
  Play(65,new Controls{Axis=1});Test(d.SpriteIndex()>=36&&d.SpriteIndex()<96,"walk");
  Play(20,new Controls{Axis=1,Sprint=true});Test(d.SpriteIndex()>=96&&d.SpriteIndex()<=125,"run");
  Play(31,new Controls{Jump=true});Test(d.Y>215&&d.State==Move.Jump,"jump");
  double start=d.X;Play(17,new Controls{Dash=true,Axis=-1});Test(d.State==Move.Dash&&d.X<start-330,"air dash");
  Play(82);Test(d.Y==0&&d.State==Move.Idle,"land");
  d.Reset(false);Play(60);
  for(int k=0;k<3;k++){
    int dir=Math.Sign(d.Target-d.X);
    for(int h=0;h<250 && (d.Target-d.X)*dir>150;h++)Play(1,new Controls{Axis=dir,Sprint=true});
    Play(45,new Controls{Special=true});Play(18,new Controls{Punch=true});
    Test(d.Seals==k+1,"seal "+k); Play(104);
  }
  Test(d.State==Move.Win,"success");
  d.Reset(false);Play(60); Play(30,new Controls{Axis=1});Play(1800);Test(d.State==Move.Lost,"loss");
  d.Reset(true);Play(60);Play(2000,new Controls{Axis=1,Sprint=true});
  Test(d.Health==5&&d.X==1826&&!d.Wave,"practice and limits");
  d.ResetSolo();Test(d.State==Move.Idle&&d.Y==0,"solo starts on the floor");
  d.X=d.Target-50;
  Play(60,new Controls{Special=true});Play(45,new Controls{Punch=true});
  Test(d.Strength==3&&d.Seals==0,"solo attacks have no invisible target");
  Play(30,new Controls{Jump=true});Test(d.Y>210,"solo jump");
  Play(600);Test(d.State==Move.Idle&&d.Health==5&&!d.Wave,"solo lands without hazards");
  d.Reset(false);Play(60);d.X=730;d.NextPulse=.1;Play(60,new Controls{Jump=true});
  Test(d.Health==5,"avoid pulse via jump");
  d.Reset(false);Play(60);d.X=730;d.NextPulse=.1;Play(60,new Controls{Dash=true});
  Test(d.Health==5,"avoid pulse via dash");
  var random=new Random(62);
  for(int i=0;i<20000;i++){
    if(d.Finished())d.Reset(false);
    Play(1,new Controls{Axis=random.Next(-1,2),Jump=random.Next(90)==0,Dash=random.Next(70)==0,Sprint=true,Punch=random.Next(25)==0,Special=random.Next(63)==0});
  }
  Test(true,"20000 random frames within bounds");
 }
}
