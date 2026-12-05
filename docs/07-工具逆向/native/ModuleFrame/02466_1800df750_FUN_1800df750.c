
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800df750(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong *plVar5;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined8 *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined4 local_88;
  undefined4 local_84;
  undefined4 *local_80;
  undefined8 local_78;
  undefined8 uStack_70;
  undefined8 local_68;
  undefined4 local_60;
  undefined8 local_5c;
  undefined8 local_54;
  undefined8 local_4c;
  undefined8 local_44;
  undefined4 local_3c;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_68 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_98,param_2);
  plVar5 = local_90;
  if (local_98 == 0) {
    cVar3 = FUN_18001dbc0(4);
    plVar5 = local_90;
    if (cVar3 != '\0') {
      uVar4 = FUN_18001db50();
      local_a0 = (undefined8 *)CONCAT44(local_a0._4_4_,param_2);
      local_a8 = 0x372;
      FUN_180015b40(uVar4,4,"[%s@%d] Module node does not exist, id=%d",
                    "CProcedure::ReportOneModuleState");
      plVar5 = local_90;
    }
  }
  else {
    local_60 = 0;
    local_5c = 0;
    local_54 = 0;
    local_4c = 0;
    local_44 = 0;
    local_3c = 0;
    local_88 = *(undefined4 *)(param_1 + 0x50);
    local_84 = 1;
    local_80 = &local_60;
    local_78 = 0;
    uStack_70 = 0;
    if (local_90 != (longlong *)0x0) {
      LOCK();
      *(int *)(local_90 + 1) = (int)local_90[1] + 1;
      UNLOCK();
    }
    FUN_180015c40(&local_78,local_98,local_90);
    FUN_1800dfdc0(param_1,&local_78,1,&local_60);
    if (PTR_FUN_1802a6258 != (undefined *)0x0) {
      (*(code *)PTR_FUN_1802a6258)(0xe,&local_88,DAT_1802b2180);
    }
    cVar3 = FUN_18001dbc0(0);
    if (cVar3 != '\0') {
      local_a0 = (undefined8 *)FUN_180108040(local_38,&local_88);
      if (0xf < (ulonglong)local_a0[3]) {
        local_a0 = (undefined8 *)*local_a0;
      }
      uVar4 = FUN_18001db50();
      local_a8 = 0x36e;
      FUN_180015b40(uVar4,0,"[%s@%d] Report module state, %s","CProcedure::ReportOneModuleState");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  plVar2 = local_90;
  if (plVar5 != (longlong *)0x0) {
    LOCK();
    plVar5 = plVar5 + 1;
    *(int *)plVar5 = (int)*plVar5 + -1;
    UNLOCK();
    if ((int)*plVar5 == 0) {
      (**(code **)*local_90)(local_90);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_90 + 8))();
      }
    }
  }
  return;
}

