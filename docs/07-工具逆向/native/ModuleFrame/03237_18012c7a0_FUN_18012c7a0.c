
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18012c7a0(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4,
             longlong param_5,int param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  longlong local_a8;
  longlong *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if ((param_3 == (char *)0x0) || (param_5 == 0)) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_b8 = 0xe82;
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CUserModuleDelegate::SetInputBytes");
    }
    uVar5 = 0xe0000001;
  }
  else {
    local_68 = 0xf;
    lVar7 = 0;
    local_70 = 0;
    local_80 = 0;
    lVar8 = lVar7;
    if (*param_3 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (param_3[lVar8] != '\0');
    }
    FUN_180006300(&local_80,param_3,lVar8);
    FUN_18012ce90();
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
    }
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    if (*param_3 != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_3[lVar7] != '\0');
    }
    FUN_180006300(&local_60,param_3,lVar7);
    if ((DAT_1802b3c00 & 1) == 0) {
      DAT_1802b3c00 = DAT_1802b3c00 | 1;
      FUN_1800b4c80();
      atexit(FUN_180202f30);
    }
    FUN_1800cb190(&DAT_1802b3c10,&local_a8,param_2);
    plVar3 = local_a0;
    if (local_a8 == 0) {
      if (local_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a0)(local_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a0 + 8))();
          }
        }
      }
      uVar5 = 0xe0000003;
    }
    else {
      FUN_1800f80a0(local_a8,&local_98,&local_60);
      if (local_98 == 0) {
        if (local_90 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_90 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_90)(local_90);
            LOCK();
            piVar2 = (int *)((longlong)local_90 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_90 + 8))(local_90);
            }
          }
        }
        uVar5 = 0xe0000003;
      }
      else {
        uVar5 = FUN_1800f46d0(local_98,param_4,param_5,(longlong)param_6);
        if (local_90 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_90 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_90)(local_90);
            LOCK();
            piVar2 = (int *)((longlong)local_90 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_90 + 8))(local_90);
            }
          }
        }
      }
      plVar3 = local_a0;
      if (local_a0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_a0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_a0)(local_a0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_a0 + 8))();
          }
        }
      }
    }
    if (0xf < local_48) {
      operator_delete((void *)CONCAT71(uStack_5f,local_60));
    }
  }
  return uVar5;
}

