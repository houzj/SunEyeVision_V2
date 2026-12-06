
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800a7360(longlong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined1 auStack_118 [32];
  longlong local_f8;
  longlong *local_f0;
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  longlong local_c8;
  longlong *local_c0;
  longlong local_b8;
  longlong *local_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_98 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  FUN_180006300(&local_90,"StartIndex",10);
  uVar4 = *(undefined4 *)(param_1 + 0x2c);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
  FUN_1800cb190(uVar5,&local_f8,uVar4);
  if (local_f8 != 0) {
    FUN_1800f7840(local_f8,&local_c8,&local_90);
    if (local_c8 != 0) {
      FUN_1800f4270(local_c8,0,param_2);
    }
    if (local_c0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_c0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_c0)(local_c0);
        LOCK();
        piVar2 = (int *)((longlong)local_c0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_c0 + 8))(local_c0);
        }
      }
    }
  }
  plVar1 = local_f0;
  if (local_f0 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_f0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*local_f0)(local_f0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_f0 + 8))();
      }
    }
  }
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  FUN_180006300(&local_70,"EndIndex",8);
  uVar4 = *(undefined4 *)(param_1 + 0x2c);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
  FUN_1800cb190(uVar5,&local_d8,uVar4);
  if (local_d8 != 0) {
    FUN_1800f7840(local_d8,&local_a8,&local_70);
    if (local_a8 != 0) {
      FUN_1800f4270(local_a8,0,param_3);
    }
    if (local_a0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_a0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_a0)(local_a0);
        LOCK();
        piVar2 = (int *)((longlong)local_a0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_a0 + 8))(local_a0);
        }
      }
    }
  }
  plVar1 = local_d0;
  if (local_d0 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_d0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*local_d0)(local_d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_d0 + 8))();
      }
    }
  }
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(uStack_6f,local_70));
  }
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  FUN_180006300(&local_50,"LoopIndex",9);
  uVar4 = *(undefined4 *)(param_1 + 0x2c);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
  FUN_1800cb190(uVar5,&local_e8,uVar4);
  if (local_e8 != 0) {
    FUN_1800f7840(local_e8,&local_b8,&local_50);
    if (local_b8 != 0) {
      FUN_1800f4270(local_b8,0,param_4);
    }
    if (local_b0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_b0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_b0)(local_b0);
        LOCK();
        piVar2 = (int *)((longlong)local_b0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_b0 + 8))(local_b0);
        }
      }
    }
  }
  plVar1 = local_e0;
  if (local_e0 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_e0 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*local_e0)(local_e0);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_e0 + 8))();
      }
    }
  }
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  return 0;
}

