
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18012b820(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4,char *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_108 [32];
  longlong local_e8;
  longlong *local_e0;
  longlong local_d8;
  longlong *local_d0;
  undefined1 local_c8 [16];
  undefined8 local_b8;
  undefined8 local_b0;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  if ((param_3 == (char *)0x0) || (param_5 == (char *)0x0)) {
    uVar4 = 0xe0000001;
  }
  else {
    local_48 = 0xf;
    lVar6 = 0;
    local_50 = 0;
    local_60 = 0;
    lVar5 = lVar6;
    if (*param_3 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_3[lVar5] != '\0');
    }
    FUN_180006300(&local_60,param_3,lVar5);
    FUN_18012ce90();
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80 = 0;
    lVar5 = lVar6;
    if (*param_5 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_5[lVar5] != '\0');
    }
    FUN_180006300(&local_80,param_5,lVar5);
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    if (*param_3 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (param_3[lVar6] != '\0');
    }
    FUN_180006300(&local_a0,param_3,lVar6);
    if ((DAT_1802b3c00 & 1) == 0) {
      DAT_1802b3c00 = DAT_1802b3c00 | 1;
      FUN_1800b4c80();
      atexit(FUN_180202f30);
    }
    FUN_1800cb190(&DAT_1802b3c10,&local_e8,param_2);
    plVar3 = local_e0;
    if (local_e8 == 0) {
      if (local_e0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_e0)(local_e0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_e0 + 8))();
          }
        }
      }
      uVar4 = 0xe0000003;
    }
    else {
      FUN_1800f75f0(local_e8,&local_d8,&local_a0);
      if (local_d8 == 0) {
        if (local_d0 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_d0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_d0)(local_d0);
            LOCK();
            piVar2 = (int *)((longlong)local_d0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_d0 + 8))(local_d0);
            }
          }
        }
        uVar4 = 0xe0000003;
      }
      else {
        local_b0 = 0xf;
        local_b8 = 0;
        local_c8[0] = 0;
        FUN_180006470(local_c8,&local_80,0,0xffffffffffffffff);
        uVar4 = FUN_18000ffe0(local_d8,param_4,local_c8);
        if (local_d0 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_d0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_d0)(local_d0);
            LOCK();
            piVar2 = (int *)((longlong)local_d0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_d0 + 8))(local_d0);
            }
          }
        }
      }
      plVar3 = local_e0;
      if (local_e0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_e0)(local_e0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_e0 + 8))();
          }
        }
      }
    }
    if (0xf < local_88) {
      operator_delete((void *)CONCAT71(uStack_9f,local_a0));
    }
    local_88 = 0xf;
    local_90 = 0;
    local_a0 = 0;
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
    }
  }
  return uVar4;
}

