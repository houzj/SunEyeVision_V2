
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180128f60(undefined8 param_1,int *param_2,undefined8 param_3,undefined4 param_4,
                 undefined8 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  int local_90;
  undefined8 *local_88;
  undefined8 local_80;
  undefined8 local_78;
  longlong local_68;
  longlong *local_60;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if ((param_2 == (int *)0x0) || (param_5 == (undefined8 *)0x0)) {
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
        local_98 = 0xbcf;
        FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::AllocateMemoryInPool");
      }
      iVar6 = -0x1ffffffa;
    }
    else {
      uVar7 = FUN_18008e6f0();
      FUN_18010aa90(uVar7,&local_68,iVar3);
      if (local_68 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          local_98 = 0xbd6;
          local_90 = iVar3;
          FUN_180015b40(uVar7,4,"[%s@%d] Can not find any module from the module Id %d",
                        "CUserModuleDelegate::AllocateMemoryInPool");
        }
        iVar6 = -0x1ffffcfe;
      }
      else {
        uVar7 = FUN_18008ed80();
        iVar6 = FUN_1800afa80(uVar7,param_3,param_4,param_5);
        if ((iVar6 == 0) && (cVar5 = FUN_18001dbc0(0), cVar5 != '\0')) {
          local_88 = (undefined8 *)FUN_18001ec50(local_68,local_50);
          if (0xf < (ulonglong)local_88[3]) {
            local_88 = (undefined8 *)*local_88;
          }
          uVar7 = FUN_18001db50();
          local_80 = *param_5;
          local_98 = 0xbdd;
          local_90 = iVar3;
          local_78 = param_3;
          FUN_180015b40(uVar7,0,"[%s@%d] Allocate memory for module [%d, %s], addr=0x%x, size=%llu",
                        "CUserModuleDelegate::AllocateMemoryInPool");
          if (0xf < local_38) {
            operator_delete(local_50[0]);
          }
        }
      }
      plVar4 = local_60;
      if (local_60 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_60 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_60)(local_60);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_60 + 8))();
          }
        }
      }
    }
  }
  return iVar6;
}

