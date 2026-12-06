
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18012bf40(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4,
             undefined8 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_b8 [32];
  longlong local_98;
  longlong *local_90;
  longlong local_88;
  longlong *local_80;
  undefined8 local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_78 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_3 == (char *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    local_58 = 0xf;
    lVar5 = 0;
    local_60 = 0;
    local_70 = 0;
    lVar6 = lVar5;
    if (*param_3 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (param_3[lVar6] != '\0');
    }
    FUN_180006300(&local_70,param_3,lVar6);
    FUN_18012ce90();
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    if (*param_3 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_3[lVar5] != '\0');
    }
    FUN_180006300(&local_50,param_3,lVar5);
    if ((DAT_1802b3c00 & 1) == 0) {
      DAT_1802b3c00 = DAT_1802b3c00 | 1;
      FUN_1800b4c80();
      atexit(FUN_180202f30);
    }
    FUN_1800cb190(&DAT_1802b3c10,&local_98,param_2);
    plVar3 = local_90;
    if (local_98 == 0) {
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))();
          }
        }
      }
      uVar4 = 0xe0000003;
    }
    else {
      FUN_1800f7b90(local_98,&local_88,&local_50);
      if (local_88 == 0) {
        if (local_80 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_80 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_80)(local_80);
            LOCK();
            piVar2 = (int *)((longlong)local_80 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_80 + 8))(local_80);
            }
          }
        }
        uVar4 = 0xe0000003;
      }
      else {
        uVar4 = FUN_1800f4470(local_88,param_4,param_5);
        if (local_80 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_80 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_80)(local_80);
            LOCK();
            piVar2 = (int *)((longlong)local_80 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_80 + 8))(local_80);
            }
          }
        }
      }
      plVar3 = local_90;
      if (local_90 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_90 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_90)(local_90);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_90 + 8))();
          }
        }
      }
    }
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  return uVar4;
}

