using UnityEngine;
using static UnityEngine.Mathf;
public partial class PressureStudio {
 static readonly Color blue=Hex("315DCC"),violet=Hex("735BB3"),faint=Hex("E2E8EF");
 string[] pages={"手动交互","体型调节","动作实验"};
 string[] tools={"球压","玻璃板","抓取","无工具"};
 string[] plots={"接触范围","两侧位移","局部体积偏差"};
 string[] shapes={"轻盈","自然","饱满"};
 void Fill(float x,float y,float w,float h,Color c,float r=0){
  GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,r);
 }
 void Text(float x,float y,float w,string s,int pt,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft){
  label.fontSize=pt;label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.alignment=align;label.normal.textColor=color;
  GUI.Label(new Rect(x,y,w,30),s,label);
 }
 void End(float x,float y,float w,string s,Color c,int pt=14){Text(x,y,w,s,pt,c,true,TextAnchor.MiddleRight);}
 bool Btn(float x,float y,float w,string name,bool selected=false,float h=36){
  Rect r=new Rect(x,y,w,h);
  Fill(x,y,w,h,selected?teal:r.Contains(Event.current.mousePosition)?Hex("D9E5ED"):pale,6);
  Text(x,y+(h-30)*.5f,w,name,14,selected?Color.white:ink,true,TextAnchor.MiddleCenter);
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 float Range(float x,float y,string title,float v,float lo,float hi,string unit,string help){
  Text(x,y,195,title,15,ink,true);End(x+188,y,132,v.ToString("0")+unit,teal,15);
  var e=Event.current;int id=GUIUtility.GetControlID(FocusType.Passive);
  if(e.type==EventType.MouseDown&&new Rect(x-5,y+27,329,23).Contains(e.mousePosition)){GUIUtility.hotControl=id;e.Use();}
  if(GUIUtility.hotControl==id&&(e.isMouse||e.type==EventType.Used)){
   v=Lerp(lo,hi,(e.mousePosition.x-x)/319);paused=false;
   if(e.type==EventType.MouseUp)GUIUtility.hotControl=0;
   if(e.isMouse)e.Use();
  }
  float f=InverseLerp(lo,hi,v)*319;
  Fill(x,y+36,320,4,faint,2);Fill(x,y+36,f,4,teal,2);
  Fill(x+f-7,y+31,14,14,teal,7);Fill(x+f-3,y+35,6,6,Color.white,3);
  Text(x,y+44,323,help,13,muted);
  return v;
 }
 void Heading(float x,float y,string t){Text(x,y,320,t,16,ink,true);}
 void Rule(float x,float y){Fill(x,y,320,1,faint);}
 void Manual(float x){
  Heading(x,114,"接触工具");
  for(int i=0;i<4;i++)if(Btn(x+82*i,150,74,tools[i],mode==i))SelectTool(i);
  Text(x,190,322,mode==1?"左拖推进或撤回，中键拖动转板":mode==0?"按住胸部表面拖动，球会沿表面移动":mode==2?"按住拖动局部网格，松手看回弹":"右键转动，松手观察两侧惯性",13,muted);
  if(mode==0||mode==2){
   if(Btn(x,230,154,pin?"✓  松手保持":"松手保持",pin)){pin=!pin;if(!pin&&pinned){pinned=false;MeasureRelease();}}
   if(Btn(x+162,230,158,"释放并测余震")){MotionClear();MeasureRelease();}
   if(mode==0){
    depth=.001f*Range(x,276,"目标压入深度",depth*1000,5,58," mm","从球刚接触表面算起，深处会自动限位");
    radius=.001f*Range(x,355,"球体半径",radius*1000,28,105," mm","球越大，压力分布越宽");
    if(Btn(x,442,154,"球与板并用",dual)){dual=!dual;horizontal=false;yawPlate=30;plateTravel=.009f;}
    if(Btn(x+162,442,158,auto?"停止实验":"按压再释放",auto)){if(auto)MotionClear();else {loop=false;StartDemo(0);}}
    Text(x,483,322,dual?"Shift + 左拖推进板，中键转板":"阴影随接触移动，右键可绕到侧面观察",13,muted);
   }else{
    Heading(x,290,"抓取距离");
    End(x,290,320,(delta.magnitude*1000).ToString("0.0")+" mm",teal);
    Text(x,325,315,"限制在 55 mm 内，减少大幅拉扯产生的折叠",13,muted);
   }
  }else if(mode==1){
   for(int j=0;j<3;j++)if(Btn(x+j*109,229,102,new[]{"正面","侧面","水平"}[j],horizontal?j==2:j==0?Abs(yawPlate)<1:j==1&&Abs(yawPlate)>89)){
    horizontal=j==2;yawPlate=j==1?90:0;auto=false;demo=-1;paused=false;
   }
   float val=Range(x,278,"玻璃板推进",plateTravel*1000,-50,horizontal?36:Abs(yawPlate)>60?32:72," mm","负值表示撤离，零点为当前方向的初次接触")*.001f;
   if(Abs(val-plateTravel)>.00001f){auto=false;demo=-1;plateTravel=val;}
   float ang=Range(x,359,"板面偏转",yawPlate,-90,90,"°","左右转板，观察单侧受压与向外扩张");
   if(Abs(yawPlate-ang)>.001f){horizontal=false;yawPlate=ang;auto=false;demo=-1;}
   if(Btn(x,448,154,"撤板并测余震")){plateTravel=-.05f;auto=false;demo=-1;MeasureRelease();}
   if(Btn(x+162,448,158,"循环板压",auto)){if(auto)MotionClear();else {loop=true;StartDemo(4);}}
  }else{
   if(Btn(x,235,320,running?"停止跑步":"跑步动态",running)){bool go=!running;SelectTool(3);running=go;}
  }
  Rule(x,517);
  if(mode==0||mode==1){
   Heading(x,534,"接触反馈");
   Text(x,570,158,"接触区宽 × 高",14,muted);
   End(x+142,570,178,contactArea>.1f?$"{patchW:F0} × {patchH:F0} mm":"—",teal);
   Text(x,602,174,"接触区外隆起",14,muted);
   End(x+142,602,178,contactArea>.1f?$"{bulge:F1} mm":"—",teal);
   Text(x,642,322,"右键转动观察轮廓，松手后可见回弹",13,muted);
   return;
  }
  Heading(x,534,"转动与回弹");
  Text(x,570,320,"右键拖动旋转，快速转向后松手看余摆",14,muted);
  Text(x,602,320,"慢转看轮廓，暂停可固定当前形变",14,muted);
  Text(x,642,140,"转动速度",14,muted);
  End(x+142,642,178,(turnSpeed.magnitude*Rad2Deg).ToString("F0")+" °/s",teal);
 }
 void BodyPanel(float x){
  Heading(x,114,"Siroino  /  原生形态组合");
  bool changed=false;
  for(int i=0;i<3;i++)if(Btn(x+109*i,151,102,shapes[i])){
   size=i==0?65:i==1?90:107;drop=i==0?-3:i==1?0:4;spacing=i==0?-8:i==1?0:12;fullness=i==0?1:i==1?0:6;changed=true;
  }
  float a=Range(x,204,"胸部大小",size,60,116," %","改变轮廓和惯性，百分比不代表实测容量");
  float b=Range(x,294,"下垂量",drop,-20,15," mm","负值向上提，正值让重心下移");
  float c=Range(x,384,"内收程度",spacing,-30,45," %","改变左右间距，不改变躯干宽度");
  float d=Range(x,474,"上缘饱满度",fullness,-10,12,"","向右增加上缘弧度，向左突出下缘");
  if(a!=size||b!=drop||c!=spacing||d!=fullness||changed){
   size=a;drop=b;spacing=c;fullness=d;ResizeBody();peak=highest=0;measuring=recorded=false;
   System.Array.Clear(history,0,history.Length);
  }
  Rule(x,570);
  if(Btn(x,592,154,"侧面看轮廓")){yaw=78;pitch=3;}
  if(Btn(x+162,592,158,"恢复体型")){size=90;drop=spacing=fullness=0;ResizeBody();}
  Text(x,634,320,"体型越丰满，惯性越明显，回正稍慢",13,muted);
 }
 void Experiments(float x){
  Heading(x,114,"接触与回弹");
  for(int i=0;i<12;i++){
   if(i==6)Heading(x,302,"姿势与惯性");
   int k=i%6;
   if(Btn(x+(k%2)*163,(i<6?151:339)+k/2*46,156,demos[i],demo==i&&!settledPose))StartDemo(i);
  }
  if(Btn(x,485,100,"重复",loop))loop=!loop;
  if(Btn(x+109,485,100,"慢放",slow))slow=!slow;
  if(Btn(x+218,485,102,"停止")){MotionClear();mode=0;MeasureRelease();}
  if(Btn(x,528,156,"仰卧静置",demo==8&&settledPose,34)){StartDemo(8);settledPose=true;loop=true;}
  if(Btn(x+164,528,156,"俯卧承托",demo==6&&settledPose,34)){StartDemo(6);settledPose=true;loop=true;}
  Rule(x,572);Heading(x,583,"本轮反馈");
  if(demo==6||demo==7||demo==8){
   Text(x,620,160,"前端回落  /  相对站姿",14,muted);
   End(x+143,620,177,sinkMM.ToString("+0.0;-0.0;0")+" mm",teal);
   Text(x,651,200,"左右前端间距变化",14,muted);
   End(x+143,651,177,widthMM.ToString("+0.0;-0.0;0")+" mm",teal);
   return;
  }
  Text(x,620,160,"位移峰值",14,muted);End(x+143,620,177,highest.ToString("F1")+" mm",teal);
  Text(x,651,200,"释放 0.5 秒后位移",14,muted);End(x+143,651,177,Residual(),teal);
 }
 string Residual(){return measuring?"测量中":recorded?returnMM.ToString("F2")+" mm":"—";}
 void Line(Vector2 a,Vector2 b,Color c,float width){
  var m=GUI.matrix;var v=b-a;GUI.matrix=m*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(v.y,v.x)*Rad2Deg),Vector3.one);Fill(0,0,v.magnitude+1,width,c);GUI.matrix=m;
 }
 void Graph(int id,float x,float y,float w,float h,float cap,Color color){
  if(Event.current.type!=EventType.Repaint)return;
  for(int k=1;k<160;k++){
   float dx=w/159;
   Line(new Vector2(x+(k-1)*dx,y+h*(1-Clamp01(history[id,(cursor+k-1)%160]/cap))),new Vector2(x+k*dx,y+h*(1-Clamp01(history[id,(cursor+k)%160]/cap))),color,1.7f);
  }
 }
 void OnGUI(){
  Layout();GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
  label??=new GUIStyle(GUI.skin.label){font=font,padding=new RectOffset(),wordWrap=false};

  Fill(0,0,wide,top,Color.white);Fill(view,top,368,high-top,Color.white);
  Fill(0,high-bottom,view,bottom,Hex("F8FAFC"));
  Text(22,13,300,"FORM    /    软体交互台",21,ink,true);
  End(view-250,13,228,paused?"Ⅱ   暂停":demo>=0?"●    "+(settledPose?(demo==6?"俯卧承托":"仰卧静置"):demos[demo]):running?"●    跑步动态":"●    "+tools[mode],teal,15);
  float x=view+24;
  Text(x,13,250,"Siroino    /    上身素体",17,ink,true);
  End(x+220,13,100,"实时预览",muted,13);
  Rule(x,57);
  for(int j=0;j<3;j++)if(Btn(x+j*109,69,102,pages[j],tab==j))tab=j;
  if(tab==0)Manual(x);else if(tab==1)BodyPanel(x);else Experiments(x);
  Rule(x,high-124);
  if(Btn(x,high-110,156,running?"停跑":"跑步",running)){bool go=!running;SelectTool(3);running=go;}
  if(Btn(x+164,high-110,156,paused?"继续":"暂停",paused))paused=!paused;
  if(Btn(x,high-63,100,"正面")){yaw=0;pitch=4;zoom=.31f;}
  if(Btn(x+109,high-63,100,"侧面")){yaw=78;pitch=4;}
  if(Btn(x+218,high-63,102,"复位  R"))ResetAll();
  float v=top+20;
  Fill(18,v,200,178,new Color(.045f,.088f,.135f,.74f),10);
  Text(34,v+8,164,"实时反馈",15,Color.white,true);
  string[] titles={"实际推进","周边外扩","最大位移","释放后 0.5 s"};
  string[] values={(sphereOn||planeOn)?(actualDepth*1000).ToString("F1")+" mm":"—",bulge.ToString("F1")+" mm",peak.ToString("F1")+" mm",Residual()};
  for(int j=0;j<4;j++){Text(34,v+41+j*31,104,titles[j],13,Hex("D3E3EF"));End(110,v+41+j*31,93,values[j],Color.white);}
  Text(23,v+183,230,contactArea>.01?supportOn?"●  已接触下方支撑面":"●  工具接触中":"○  工具未接触",14,Color.white);
  if(sphereOn&&actualDepth+.002f<Max(0,travel))Text(23,v+212,220,"已按当前曲面限制压入",13,Hex("FFE3AD"));
  float y=high-bottom;
  Fill(view/2-236,y-48,472,34,new Color(.05f,.09f,.16f,.72f),8);
  Text(view/2-236,y-46,472,mode==1?"左拖  推板     /     中键  转板     /     右键  旋转视角":"左键  施力     /     右键  旋转视角     /     滚轮  缩放",14,Color.white,false,TextAnchor.MiddleCenter);
  for(int j=0;j<3;j++){
   float w=view/3,xx=w*j+20;
   Text(xx,y+8,140,plots[j],14,ink,true);
   if(j==1){
    End(xx,y+8,w-115,"左 "+left.ToString("F1"),teal,13);
    End(xx,y+8,w-40,"右 "+right.ToString("F1"),violet,13);
   }else End(xx,y+8,w-40,j==0?contactArea.ToString("F1")+" cm²":loss.ToString("F2")+" mL",j==0?orange:blue);
   float cap=j==0?10:j==1?40:.5f;int id=j==2?3:j;
   for(int i=0;i<160;i++){cap=Max(cap,history[id,i]*1.1f);if(j==1)cap=Max(cap,history[2,i]*1.1f);}
   for(int k=0;k<4;k++)Fill(xx,y+48+22*k,w-40,1,faint);
   Graph(id,xx,y+48,w-40,66,cap,j==0?orange:j==1?teal:blue);
   if(j==1)Graph(2,xx,y+48,w-40,66,cap,violet);
   Text(xx,y+115,w-40,j==0?"近接触网格面积估计":j==1?"左右峰值  /  mm":"两侧有向体积差绝对值之和",12,muted);
  }
 }
}
