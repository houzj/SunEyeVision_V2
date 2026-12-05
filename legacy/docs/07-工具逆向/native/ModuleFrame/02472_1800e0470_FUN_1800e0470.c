
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800e0470(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  char *pcVar6;
  longlong lVar7;
  undefined1 auStack_148 [32];
  undefined4 local_128;
  longlong local_118;
  longlong *local_110;
  longlong local_108;
  longlong *local_100;
  longlong local_f8;
  longlong *local_f0;
  longlong local_e8;
  longlong *local_e0;
  undefined1 local_d8 [16];
  undefined8 local_c8;
  undefined8 local_c0;
  undefined8 local_b8;
  undefined1 local_b0;
  undefined7 uStack_af;
  undefined8 local_a0;
  ulonglong local_98;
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
  
  local_b8 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  local_78 = 0xf;
  lVar7 = 0;
  local_80 = 0;
  local_90 = 0;
  FUN_180006300(&local_90,"output",6);
  FUN_1800e07a0(param_1,param_1 + 0x160,&local_90);
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  pcVar6 = (char *)(param_1 + 0xa8);
  if (0xf < *(ulonglong *)(param_1 + 0xc0)) {
    pcVar6 = *(char **)pcVar6;
  }
  local_38 = 0xf;
  local_40 = 0;
  local_50 = 0;
  if (*pcVar6 != '\0') {
    lVar7 = -1;
    do {
      lVar7 = lVar7 + 1;
    } while (pcVar6[lVar7] != '\0');
  }
  FUN_180006300(&local_50,pcVar6,lVar7);
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  FUN_180006300(&local_b0,"##TriggerCmd##",0xe);
  uVar4 = *(undefined4 *)(param_1 + 0x50);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  FUN_1800cb190(uVar5,&local_118,uVar4);
  if (local_118 != 0) {
    FUN_1800f75f0(local_118,&local_f8,&local_b0);
    if (local_f8 != 0) {
      local_c0 = 0xf;
      local_c8 = 0;
      local_d8[0] = 0;
      FUN_180006470(local_d8,&local_50,0,0xffffffffffffffff);
      FUN_18000ffe0(local_f8,0,local_d8);
    }
    if (local_f0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_f0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_f0)(local_f0);
        LOCK();
        piVar2 = (int *)((longlong)local_f0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_f0 + 8))(local_f0);
        }
      }
    }
  }
  plVar1 = local_110;
  if (local_110 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_110 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*local_110)(local_110);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_110 + 8))();
      }
    }
  }
  if (0xf < local_98) {
    operator_delete((void *)CONCAT71(uStack_af,local_b0));
  }
  local_98 = 0xf;
  local_a0 = 0;
  local_b0 = 0;
  if (0xf < local_38) {
    operator_delete((void *)CONCAT71(uStack_4f,local_50));
  }
  local_58 = 0xf;
  local_60 = 0;
  local_70 = 0;
  FUN_180006300(&local_70,"ModuRunTime",0xb);
  uVar4 = *(undefined4 *)(param_1 + 0x50);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  FUN_1800cb190(uVar5,&local_108,uVar4);
  if (local_108 != 0) {
    FUN_1800f79e0(local_108,&local_e8,&local_70);
    if (local_e8 != 0) {
      FUN_1800f4370(local_e8,0,param_2);
    }
    if (local_e0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_e0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_e0)(local_e0);
        LOCK();
        piVar2 = (int *)((longlong)local_e0 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_e0 + 8))(local_e0);
        }
      }
    }
  }
  plVar1 = local_100;
  if (local_100 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_100 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)*plVar3 == 0) {
      (**(code **)*local_100)(local_100);
      LOCK();
      piVar2 = (int *)((longlong)plVar1 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_100 + 8))();
      }
    }
  }
  if (0xf < local_58) {
    operator_delete((void *)CONCAT71(uStack_6f,local_70));
  }
  uVar4 = *(undefined4 *)(param_1 + 0x50);
  uVar5 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0x198));
  local_128 = *(undefined4 *)(param_1 + 0xe0);
  FUN_1800cd350(uVar5,uVar4,uVar4);
  return 0;
}

