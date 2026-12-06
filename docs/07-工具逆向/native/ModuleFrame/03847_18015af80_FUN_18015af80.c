
void FUN_18015af80(longlong param_1,undefined4 param_2,longlong *param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined1 *puVar2;
  undefined1 local_40 [24];
  undefined8 local_28;
  
  local_28 = 0;
  if (*(int *)(param_1 + 0x120) == 2) {
    plVar1 = (longlong *)param_3[3];
    if (plVar1 == (longlong *)0x0) {
      local_28 = 0;
    }
    else {
      if (plVar1 == param_3) {
        puVar2 = local_40;
      }
      else {
        puVar2 = (undefined1 *)0x0;
      }
      local_28 = (**(code **)*plVar1)(plVar1,puVar2,param_3,param_4,0xfffffffffffffffe);
    }
    FUN_1800fcd70(param_1 + 0xf8,param_2,local_40);
  }
  else {
    plVar1 = (longlong *)param_3[3];
    if (plVar1 == (longlong *)0x0) {
      local_28 = 0;
    }
    else {
      if (plVar1 == param_3) {
        puVar2 = local_40;
      }
      else {
        puVar2 = (undefined1 *)0x0;
      }
      local_28 = (**(code **)*plVar1)(plVar1,puVar2);
    }
    FUN_1800fbd60(param_1 + 0x80,local_40);
  }
  plVar1 = (longlong *)param_3[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_3);
    param_3[3] = 0;
  }
  plVar1 = (longlong *)param_3[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_3);
    param_3[3] = 0;
  }
  return;
}

