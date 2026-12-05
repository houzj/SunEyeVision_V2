
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18012c4c0(undefined8 param_1,undefined4 param_2,char *param_3,undefined4 param_4,
             longlong param_5,undefined4 param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined8 local_90;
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
  if ((param_3 == (char *)0x0) || (param_5 == 0)) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18001db50();
      local_98 = 0xe4e;
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CUserModuleDelegate::SetInputPointset");
    }
    uVar5 = 0xe0000001;
  }
  else {
    local_58 = 0xf;
    local_60 = 0;
    local_70 = 0;
    if (*param_3 == '\0') {
      lVar7 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_3[lVar7] != '\0');
    }
    FUN_180006300(&local_70,param_3,lVar7);
    FUN_18012ce90();
    if (0xf < local_58) {
      operator_delete((void *)CONCAT71(uStack_6f,local_70));
    }
    local_38 = 0xf;
    local_40 = 0;
    local_50 = 0;
    if (*param_3 == '\0') {
      lVar7 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (param_3[lVar7] != '\0');
    }
    FUN_180006300(&local_50,param_3,lVar7);
    if ((DAT_1802b3c00 & 1) == 0) {
      DAT_1802b3c00 = DAT_1802b3c00 | 1;
      FUN_1800b4c80();
      atexit(FUN_180202f30);
    }
    FUN_1800cb190(&DAT_1802b3c10,&local_88,param_2);
    plVar3 = local_80;
    if (local_88 == 0) {
      if (local_80 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_80 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_80)(local_80);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_80 + 8))();
          }
        }
      }
      uVar5 = 0xe0000003;
    }
    else {
      local_90 = 0;
      local_98 = param_6;
      uVar5 = FUN_1800f5210(local_88,&local_50,param_4,param_5);
      plVar3 = local_80;
      if (local_80 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_80 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_80)(local_80);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_80 + 8))();
          }
        }
      }
    }
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
  }
  return uVar5;
}

