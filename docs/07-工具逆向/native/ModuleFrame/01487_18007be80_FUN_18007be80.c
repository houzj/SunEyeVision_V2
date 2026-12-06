
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_18007be80(longlong param_1,undefined8 param_2,undefined4 param_3,char *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 auStack_d8 [32];
  undefined4 local_b8;
  longlong local_a8;
  longlong *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined1 local_88 [16];
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_d8;
  if (param_4 == (char *)0x0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_b8 = 0x330;
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CCustomOutputHandler::SetString");
    }
    uVar5 = 0xe0000001;
  }
  else {
    local_48 = 0xf;
    local_50 = 0;
    local_60 = 0;
    if (*param_4 == '\0') {
      lVar7 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_4[lVar7] != '\0');
    }
    FUN_180006300(&local_60,param_4,lVar7);
    uVar5 = *(undefined4 *)(param_1 + 4);
    uVar6 = FUN_18008e7e0(*(undefined8 *)(param_1 + 8));
    FUN_1800cb190(uVar6,&local_a8,uVar5);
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
      FUN_1800f75f0(local_a8,&local_98,param_2);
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
        local_70 = 0xf;
        local_78 = 0;
        local_88[0] = 0;
        FUN_180006470(local_88,&local_60,0,0xffffffffffffffff);
        uVar5 = FUN_18000ffe0(local_98,param_3,local_88);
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

