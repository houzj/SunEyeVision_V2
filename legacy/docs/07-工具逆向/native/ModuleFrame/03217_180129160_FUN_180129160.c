
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180129160(undefined8 param_1,int *param_2,longlong param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  int local_70;
  undefined8 *local_68;
  longlong local_60;
  longlong local_58;
  longlong *local_50;
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((param_2 == (int *)0x0) || (param_3 == 0)) {
    iVar6 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_78 = 0xbee;
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::ReleaseMemoryInPool");
      }
      iVar6 = -0x1ffffffa;
    }
    else {
      uVar7 = FUN_18008e6f0();
      FUN_18010aa90(uVar7,&local_58,iVar3);
      if (local_58 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          local_78 = 0xbf5;
          local_70 = iVar3;
          FUN_180015b40(uVar7,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::ReleaseMemoryInPool");
        }
        iVar6 = -0x1ffffcfe;
      }
      else {
        uVar7 = FUN_18008ed80();
        iVar6 = FUN_1800b00a0(uVar7,param_3);
        if ((iVar6 == 0) && (cVar5 = FUN_18001dbc0(0), cVar5 != '\0')) {
          local_68 = (undefined8 *)FUN_18001ec50(local_58,local_40);
          if (0xf < (ulonglong)local_68[3]) {
            local_68 = (undefined8 *)*local_68;
          }
          uVar7 = FUN_18001db50();
          local_78 = 0xbfc;
          local_70 = iVar3;
          local_60 = param_3;
          FUN_180015b40(uVar7,0,"[%s@%d] Release memory for module [%d, %s], addr=0x%x",
                        "CUserModuleDelegate::ReleaseMemoryInPool");
          if (0xf < local_28) {
            operator_delete(local_40[0]);
          }
        }
      }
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
  }
  return iVar6;
}

