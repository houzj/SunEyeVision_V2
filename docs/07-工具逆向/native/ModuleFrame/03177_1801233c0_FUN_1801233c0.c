
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_1801233c0(undefined8 param_1,int *param_2,char *param_3,longlong param_4,undefined4 param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  longlong local_58;
  longlong *local_50;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_4 == 0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_68 = 0x68a;
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null","CUserModuleDelegate::BatchSetString");
    }
    uVar6 = 0xe0000001;
  }
  else {
    iVar3 = *param_2;
    uVar7 = *(undefined8 *)(param_2 + 2);
    if (iVar3 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_68 = 0x692;
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid output handle, can not find any module from it",
                      "CUserModuleDelegate::BatchSetString");
      }
      uVar6 = 0xe0000006;
    }
    else {
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      if (*param_3 != '\0') {
        lVar8 = -1;
        do {
          lVar8 = lVar8 + 1;
        } while (param_3[lVar8] != '\0');
      }
      FUN_180006300(&local_40,param_3);
      uVar7 = FUN_18008e7e0(uVar7);
      FUN_1800cb190(uVar7,&local_58,iVar3);
      plVar4 = local_50;
      if (local_58 == 0) {
        if (local_50 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_50 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_50)(local_50);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_50 + 8))();
            }
          }
        }
        uVar6 = 0xe0000003;
      }
      else {
        uVar6 = FUN_1800f4fa0(local_58,&local_40,param_4,param_5);
        plVar4 = local_50;
        if (local_50 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_50 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_50)(local_50);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_50 + 8))();
            }
          }
        }
      }
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
    }
  }
  return uVar6;
}

