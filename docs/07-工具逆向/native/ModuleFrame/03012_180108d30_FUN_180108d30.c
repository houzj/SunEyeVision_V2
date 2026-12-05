
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_180108d30(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined1 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_88 [32];
  longlong local_68;
  longlong *local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  undefined1 *local_38;
  undefined8 local_30;
  undefined8 *local_28;
  ulonglong local_20;
  
  local_30 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  local_28 = param_3;
  FUN_180108f30(param_1,&local_68,param_2);
  plVar3 = local_60;
  if (local_68 == 0) {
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
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    uVar4 = 0xe0000316;
  }
  else {
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    FUN_180006470(&local_58,param_3,0,0xffffffffffffffff);
    local_38 = &local_58;
    if ((undefined1 *)(local_68 + 0x58) != &local_58) {
      FUN_180006470((undefined1 *)(local_68 + 0x58),&local_58,0,0xffffffffffffffff);
    }
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
    plVar3 = local_60;
    *(undefined1 *)(local_68 + 0xe8) = param_4;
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
    if (0xf < (ulonglong)param_3[3]) {
      operator_delete((void *)*param_3);
    }
    uVar4 = 0;
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return uVar4;
}

