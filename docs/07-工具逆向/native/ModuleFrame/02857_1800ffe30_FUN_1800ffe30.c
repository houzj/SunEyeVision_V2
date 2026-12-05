
void FUN_1800ffe30(undefined8 param_1,longlong *param_2,undefined4 param_3)

{
  int *piVar1;
  undefined4 uVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *local_f0;
  undefined8 uStack_e8;
  undefined1 local_e0 [24];
  undefined8 local_c8;
  undefined8 local_c0;
  undefined1 local_b8 [32];
  undefined1 local_98 [32];
  undefined1 local_78 [24];
  longlong *local_60;
  undefined1 local_50 [24];
  longlong *local_38;
  
  local_c0 = 0xfffffffffffffffe;
  cVar5 = FUN_1800e2250(*(undefined4 *)(*param_2 + 0x28));
  if (cVar5 == '\0') {
    if (*(int *)(*param_2 + 0x30) == 5) {
      uVar6 = FUN_1801015d0(local_78);
      plVar7 = (longlong *)FUN_180101630(local_98,uVar6);
      local_f0 = plVar7;
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      local_c8 = 0;
      FUN_1800f3f70(local_e0,plVar7);
      FUN_1800fbd60(&DAT_1802b3998,local_e0);
      plVar4 = (longlong *)plVar7[3];
      if (plVar4 != (longlong *)0x0) {
        (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar7);
        plVar7[3] = 0;
      }
      plVar4 = (longlong *)plVar7[3];
      local_38 = local_60;
      if (plVar4 != (longlong *)0x0) {
        (**(code **)(*plVar4 + 0x20))(plVar4,plVar4 != plVar7);
        plVar7[3] = 0;
        local_38 = local_60;
      }
    }
    else {
      uVar6 = FUN_1801015d0(local_50);
      uVar6 = FUN_180101630(local_b8,uVar6);
      uVar2 = *(undefined4 *)(*param_2 + 0x28);
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      FUN_18015af80(&DAT_1802b3990,uVar2,uVar6);
    }
    if (local_38 != (longlong *)0x0) {
      LOCK();
      plVar7 = local_38 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*local_38)(local_38);
        LOCK();
        piVar1 = (int *)((longlong)local_38 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_38 + 8))(local_38);
        }
      }
    }
  }
  else {
    local_f0 = (longlong *)0x0;
    uStack_e8 = 0;
    lVar3 = *param_2;
    if (param_2[1] != 0) {
      LOCK();
      piVar1 = (int *)(param_2[1] + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(&local_f0,lVar3);
    FUN_180100090(param_1,&local_f0,param_3);
  }
  plVar7 = (longlong *)param_2[1];
  if (plVar7 != (longlong *)0x0) {
    LOCK();
    plVar4 = plVar7 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*plVar7)(plVar7);
      LOCK();
      piVar1 = (int *)((longlong)plVar7 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar7 + 8))(plVar7);
      }
    }
  }
  return;
}

