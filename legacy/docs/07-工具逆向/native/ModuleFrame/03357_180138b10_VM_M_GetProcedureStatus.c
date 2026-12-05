
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_GetProcedureStatus(undefined4 param_1,undefined4 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 *local_70;
  undefined4 local_68;
  longlong local_58;
  longlong *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x138b10  135  VM_M_GetProcedureStatus */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (param_2 == (undefined4 *)0x0) {
    uVar5 = 0xe0000001;
  }
  else {
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 != '\0') {
      uVar5 = FUN_18001db50();
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x148;
      FUN_180015b40(uVar5,2,"[%s@%d] VM_M_GetProcedureStatus(Id=%d)","VM_M_GetProcedureStatus");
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
    FUN_180108f30(&DAT_1802b2890,&local_58,param_1);
    plVar3 = local_50;
    if (local_58 == 0) {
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
      uVar5 = 0xe0000316;
    }
    else {
      *param_2 = *(undefined4 *)(local_58 + 0x110);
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
      uVar5 = 0;
    }
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_68 = *param_2;
      local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
      local_78 = 0x14c;
      FUN_180015b40(uVar6,2,"[%s@%d] Procedure %d status is: %d","VM_M_GetProcedureStatus");
    }
    cVar4 = FUN_18001dbc0(2);
    if (cVar4 != '\0') {
      puVar7 = (undefined8 *)FUN_18008f870(local_48,uVar5);
      if (0xf < (ulonglong)puVar7[3]) {
        puVar7 = (undefined8 *)*puVar7;
      }
      uVar6 = FUN_18001db50();
      local_78 = 0x14e;
      local_70 = puVar7;
      FUN_180015b40(uVar6,2,"[%s@%d] return code: %s","VM_M_GetProcedureStatus");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar5;
}

