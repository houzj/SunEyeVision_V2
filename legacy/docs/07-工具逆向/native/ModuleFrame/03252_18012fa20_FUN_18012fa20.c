
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18012fa20(undefined8 param_1,int *param_2,void *param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 uVar6;
  undefined1 *_Src;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  longlong local_48;
  longlong *local_40;
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  ulonglong local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_2 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_18001db50();
      local_58 = 0x1190;
      FUN_180015b40(uVar6,4,"[%s@%d] Param value is null","CUserModuleDelegate::VM_M_GetModuleGuid")
      ;
    }
    uVar6 = 0xe0000001;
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
        uVar6 = FUN_18001db50();
        local_58 = 0x1197;
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::VM_M_GetModuleGuid");
      }
      uVar6 = 0xe0000006;
    }
    else {
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      FUN_18010aa90(&DAT_1802b2890,&local_48,iVar3);
      if (local_48 == 0) {
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          uVar6 = FUN_18001db50();
          local_58 = 0x119e;
          FUN_180015b40(uVar6,4,"[%s@%d] Invalid module , can not find any module from it",
                        "CUserModuleDelegate::VM_M_GetModuleGuid");
        }
        uVar6 = 0xe0000006;
      }
      else {
        FUN_18001ecd0(local_48,&local_30);
        if ((ulonglong)(longlong)param_4 < local_20) {
          uVar6 = 0xe0000012;
        }
        else {
          _Src = &local_30;
          if (0xf < local_18) {
            _Src = (undefined1 *)CONCAT71(uStack_2f,local_30);
          }
          memcpy(param_3,_Src,local_20);
          uVar6 = 0;
        }
        if (0xf < local_18) {
          operator_delete((undefined1 *)CONCAT71(uStack_2f,local_30));
        }
        local_18 = 0xf;
        local_20 = 0;
        local_30 = 0;
      }
      plVar4 = local_40;
      if (local_40 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_40 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_40)(local_40);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_40 + 8))();
          }
        }
      }
    }
  }
  return uVar6;
}

