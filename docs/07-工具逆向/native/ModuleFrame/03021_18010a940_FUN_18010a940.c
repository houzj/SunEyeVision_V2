
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18010a940(undefined8 param_1,undefined4 param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  longlong local_58;
  longlong *local_50;
  longlong local_48;
  longlong *local_40;
  undefined8 local_38;
  undefined8 *local_30;
  ulonglong local_28;
  
  local_38 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  uVar4 = 0;
  local_30 = param_3;
  FUN_18010aa90(param_1,&local_58,param_2);
  if (local_58 == 0) {
    FUN_1801115d0(param_1,&local_48,param_2);
    if (local_48 == 0) {
      uVar4 = 0xe0000302;
    }
    else if ((undefined8 *)(local_48 + 0xa8) != param_3) {
      FUN_180006470((undefined8 *)(local_48 + 0xa8),param_3,0,0xffffffffffffffff);
    }
    plVar3 = local_40;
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
  }
  else if ((undefined8 *)(local_58 + 0xa8) != param_3) {
    FUN_180006470((undefined8 *)(local_58 + 0xa8),param_3,0,0xffffffffffffffff);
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
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return uVar4;
}

