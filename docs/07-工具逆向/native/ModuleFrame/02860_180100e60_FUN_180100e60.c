
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180100e60(undefined8 param_1,undefined8 *param_2,char param_3,longlong *param_4)

{
  int *piVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined1 auStack_148 [32];
  longlong *local_128;
  undefined8 *local_118;
  undefined8 uStack_110;
  longlong *local_108;
  undefined8 local_100;
  longlong local_f8 [3];
  undefined8 local_e0;
  undefined8 local_d8;
  undefined8 local_d0 [3];
  undefined8 local_b8;
  undefined8 *local_b0;
  longlong *local_a8;
  undefined8 local_a0 [5];
  undefined1 local_78 [8];
  undefined1 local_70 [56];
  ulonglong local_38;
  
  local_d8 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  uVar2 = 0;
  local_b0 = param_2;
  local_a8 = param_4;
  if (param_3 == '\0') {
    local_108 = local_f8;
    local_e0 = 0;
    plVar4 = (longlong *)param_4[3];
    if (plVar4 == (longlong *)0x0) {
      local_e0 = 0;
    }
    else {
      if (plVar4 == param_4) {
        plVar5 = local_f8;
      }
      else {
        plVar5 = (longlong *)0x0;
      }
      local_e0 = (**(code **)*plVar4)(plVar4,plVar5);
    }
    local_118 = (undefined8 *)0x0;
    uStack_110 = 0;
    uVar3 = *param_2;
    if (param_2[1] != 0) {
      LOCK();
      piVar1 = (int *)(param_2[1] + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(&local_118,uVar3);
    uVar2 = FUN_180101190(param_1,&local_118,local_f8);
  }
  else {
    local_118 = local_a0;
    local_128 = param_4;
    local_100 = param_1;
    uVar3 = FUN_1801016d0(local_78,param_2,&local_100,param_2);
    plVar4 = (longlong *)FUN_180101790(local_a0,uVar3);
    local_108 = plVar4;
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    local_118 = local_d0;
    local_b8 = 0;
    FUN_1800f3f70(local_d0,plVar4);
    FUN_1800fbd60(&DAT_1802b3a10,local_d0);
    plVar5 = (longlong *)plVar4[3];
    if (plVar5 != (longlong *)0x0) {
      (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != plVar4);
      plVar4[3] = 0;
    }
    plVar5 = (longlong *)plVar4[3];
    if (plVar5 != (longlong *)0x0) {
      (**(code **)(*plVar5 + 0x20))(plVar5,plVar5 != plVar4);
      plVar4[3] = 0;
    }
    FUN_180101080(local_70);
  }
  plVar4 = (longlong *)param_2[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar4 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  plVar4 = (longlong *)param_4[3];
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != param_4);
    param_4[3] = 0;
  }
  plVar4 = (longlong *)param_4[3];
  if (plVar4 != (longlong *)0x0) {
    (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != param_4);
    param_4[3] = 0;
  }
  return uVar2;
}

