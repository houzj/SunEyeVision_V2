
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800fd6e0(undefined8 param_1,undefined8 *param_2,undefined4 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined4 local_70;
  undefined8 *local_68;
  undefined8 *local_58;
  undefined8 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_58 = param_2;
  cVar4 = FUN_1800fc600(*param_2,param_3[1]);
  if (cVar4 == '\0') {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_70 = *param_3;
      local_78 = 0x7a;
      FUN_180015b40(uVar6,4,"[%s@%d] Adjust thread num for procedure[%d] failed",
                    "CProcedureThreadPoolImpl::AdjustThreadRunningPolicy");
    }
    iVar5 = -0x1fffffea;
  }
  else {
    iVar5 = FUN_1800fc6d0(*param_2,param_3 + 2);
    if (iVar5 != 0) {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        local_68 = (undefined8 *)FUN_18008f870(local_48,iVar5);
        if (0xf < (ulonglong)local_68[3]) {
          local_68 = (undefined8 *)*local_68;
        }
        uVar6 = FUN_18001db50();
        local_70 = *param_3;
        local_78 = 0x82;
        FUN_180015b40(uVar6,4,"[%s@%d] Set running policy for procedure[%d] failed, error code=%s",
                      "CProcedureThreadPoolImpl::AdjustThreadRunningPolicy");
        if (0xf < local_30) {
          operator_delete(local_48[0]);
        }
      }
    }
  }
  plVar3 = (longlong *)param_2[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  return iVar5;
}

