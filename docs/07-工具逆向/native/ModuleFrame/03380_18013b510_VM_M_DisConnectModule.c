
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_DisConnectModule(undefined4 param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined8 *local_a0;
  undefined4 local_98;
  longlong local_88;
  longlong *local_80;
  longlong local_78;
  longlong *local_70;
  longlong local_68;
  longlong *local_60;
  longlong local_58;
  longlong *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13b510  71  VM_M_DisConnectModule */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18001db50();
    local_a0 = (undefined8 *)CONCAT44(local_a0._4_4_,param_1);
    local_a8 = 0x2e9;
    local_98 = param_2;
    FUN_180015b40(uVar6,2,"[%s@%d] VM_M_DisConnectModule(srcId=%d, dstId=%d)",
                  "VM_M_DisConnectModule");
  }
  uVar5 = 0;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_68,param_1);
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_18010ab20(&DAT_1802b2890,&local_88,param_2);
  if ((local_68 == 0) || (local_88 == 0)) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_58,param_1);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_78,param_2);
    if ((local_58 != 0) && (local_78 != 0)) {
      if ((DAT_1802b4120 & 1) == 0) {
        DAT_1802b4120 = DAT_1802b4120 | 1;
        FUN_1800e39c0();
        atexit(thunk_FUN_1800e3ac0);
      }
      uVar5 = FUN_1800e4160(&DAT_1802b4128,param_1,param_2);
    }
    plVar3 = local_70;
    if (local_70 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_70 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_70)(local_70);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_70 + 8))();
        }
      }
    }
    plVar3 = local_50;
    if (local_50 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_50 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_50)(local_50);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_50 + 8))();
        }
      }
    }
  }
  else {
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar5 = FUN_18010b150(&DAT_1802b2890,param_1,param_2);
  }
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    puVar7 = (undefined8 *)FUN_18008f870(local_48,uVar5);
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    uVar6 = FUN_18001db50();
    local_a8 = 0x2fd;
    local_a0 = puVar7;
    FUN_180015b40(uVar6,2,"[%s@%d] return code: %s","VM_M_DisConnectModule");
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  plVar3 = local_80;
  if (local_80 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_80 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_80)(local_80);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_80 + 8))();
      }
    }
  }
  plVar3 = local_60;
  if (local_60 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_60 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_60)(local_60);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_60 + 8))();
      }
    }
  }
  return 0;
}

