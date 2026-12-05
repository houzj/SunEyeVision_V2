
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_KeepLastResultUnchange(undefined4 param_1,char param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  char *pcVar8;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  char *local_58;
  longlong local_48;
  longlong *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x147430  146  VM_M_KeepLastResultUnchange */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    pcVar8 = "false";
    if (param_2 != '\0') {
      pcVar8 = "true";
    }
    uVar5 = FUN_18001db50();
    local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_1);
    local_68 = 0xaf4;
    local_58 = pcVar8;
    FUN_180015b40(uVar5,2,"[%s@%d] VM_M_KeepLastResultUnchange(nodeId=%d, keep=%s)",
                  "VM_M_KeepLastResultUnchange");
  }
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
  FUN_18010ab20(&DAT_1802b2890,&local_48,param_1);
  plVar3 = local_40;
  if (local_48 == 0) {
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_40 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_40 + 8))();
        }
      }
    }
    uVar5 = 0xe0000302;
  }
  else {
    *(char *)(local_48 + 0x120) = param_2;
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_40 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_40 + 8))();
        }
      }
    }
    uVar5 = 0;
  }
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    puVar6 = (undefined8 *)FUN_18008f870(local_38,uVar5);
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    uVar7 = FUN_18001db50();
    local_68 = 0xaf8;
    local_60 = puVar6;
    FUN_180015b40(uVar7,2,"[%s@%d] return code: %s","VM_M_KeepLastResultUnchange");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar5;
}

