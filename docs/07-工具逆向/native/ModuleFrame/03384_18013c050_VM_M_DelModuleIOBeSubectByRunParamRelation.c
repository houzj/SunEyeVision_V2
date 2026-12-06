
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_DelModuleIOBeSubectByRunParamRelation(undefined4 param_1,longlong param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  longlong local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13c050  65  VM_M_DelModuleIOBeSubectByRunParamRelation */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_2 == 0) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
      local_58 = 0x34a;
      local_48 = param_2;
      FUN_180015b40(uVar3,2,
                    "[%s@%d] VM_M_DelModuleIOBeSubectByRunParamRelation(moduleId=%d, pszVarParamName=%s)"
                    ,"VM_M_DelModuleIOBeSubectByRunParamRelation");
    }
    if ((DAT_1802b40c4 & 1) == 0) {
      DAT_1802b40c4 = DAT_1802b40c4 | 1;
      FUN_1800bd270();
      atexit((_func_5014 *)&LAB_1802033c0);
    }
    uVar2 = FUN_1800c0c50(&DAT_1802b40d0,param_1,param_2);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x34e;
      local_50 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_DelModuleIOBeSubectByRunParamRelation");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  return uVar2;
}

