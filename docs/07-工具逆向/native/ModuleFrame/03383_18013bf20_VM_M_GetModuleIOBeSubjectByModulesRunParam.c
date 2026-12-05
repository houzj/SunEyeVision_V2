
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetModuleIOBeSubjectByModulesRunParam(undefined4 param_1,longlong param_2,undefined8 param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined8 *local_60;
  longlong local_58;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x13bf20  112  VM_M_GetModuleIOBeSubjectByModulesRunParam */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (param_2 == 0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_60 = (undefined8 *)CONCAT44(local_60._4_4_,param_1);
      local_68 = 0x33b;
      local_58 = param_2;
      FUN_180015b40(uVar3,2,
                    "[%s@%d] VM_M_GetModuleIOBeSubjectByModulesRunParam(moduleId=%d, pszVarParamName=%s)"
                    ,"VM_M_GetModuleIOBeSubjectByModulesRunParam");
    }
    if ((DAT_1802b40c4 & 1) == 0) {
      DAT_1802b40c4 = DAT_1802b40c4 | 1;
      FUN_1800bd270();
      atexit((_func_5014 *)&LAB_1802033c0);
    }
    uVar2 = FUN_1800c0730(&DAT_1802b40d0,param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_68 = 0x33e;
      local_60 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetModuleIOBeSubjectByModulesRunParam");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

