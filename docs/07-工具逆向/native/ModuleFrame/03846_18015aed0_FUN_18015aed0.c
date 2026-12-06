
void FUN_18015aed0(longlong param_1,longlong *param_2,int param_3)

{
  longlong *plVar1;
  undefined1 local_30 [24];
  undefined8 local_18;
  
  local_18 = 0;
  if (param_3 == 2) {
    FUN_1800f3f70(local_30);
    param_1 = param_1 + 0x80;
  }
  else {
    FUN_1800f3f70(local_30);
    param_1 = param_1 + 8;
  }
  FUN_1800fbd60(param_1,local_30);
  plVar1 = (longlong *)param_2[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_2);
    param_2[3] = 0;
  }
  plVar1 = (longlong *)param_2[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_2);
    param_2[3] = 0;
  }
  return;
}

