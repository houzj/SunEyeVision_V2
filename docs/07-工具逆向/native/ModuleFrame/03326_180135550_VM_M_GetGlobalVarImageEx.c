
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_GetGlobalVarImageEx
              (longlong param_1,undefined4 param_2,longlong param_3,undefined4 param_4,
              longlong param_5,longlong param_6)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  longlong local_90;
  undefined8 *local_88;
  longlong local_80;
  undefined8 *local_78;
  undefined8 local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
                    /* 0x135550  97  VM_M_GetGlobalVarImageEx */
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (((param_1 == 0) || (param_3 == 0)) || (param_6 == 0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    local_68 = 0;
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_78 = (undefined8 *)(param_5 + 0xd);
    local_80 = param_6;
    local_88 = &local_68;
    local_90 = param_5;
    local_98 = param_4;
    iVar2 = FUN_180127ce0(&DAT_1802b3b2c,param_1,param_2,param_3);
    *(undefined4 *)(param_5 + 8) = (undefined4)local_68;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      puVar3 = (undefined8 *)FUN_18008f870(local_60,0);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      uVar4 = FUN_18001db50();
      local_80 = CONCAT44(local_80._4_4_,param_2);
      local_88 = (undefined8 *)CONCAT44(local_88._4_4_,param_4);
      local_98 = 0x4c4;
      local_90 = param_3;
      local_78 = puVar3;
      FUN_180015b40(uVar4,0,
                    "[%s@%d] VM_M_GetGlobalVarImageEx(szName=%s, nIndex=%d, nSrcModuleId=%d) return code: %s"
                    ,"VM_M_GetGlobalVarImageEx");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      puVar3 = (undefined8 *)FUN_18008f870(local_60,iVar2);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      uVar4 = FUN_18001db50();
      local_80 = CONCAT44(local_80._4_4_,param_2);
      local_88 = (undefined8 *)CONCAT44(local_88._4_4_,param_4);
      local_98 = 0x4c0;
      local_90 = param_3;
      local_78 = puVar3;
      FUN_180015b40(uVar4,4,
                    "[%s@%d] VM_M_GetGlobalVarImageEx(szName=%s, nIndex=%d, nSrcModuleId=%d) return code: %s"
                    ,"VM_M_GetGlobalVarImageEx");
    }
    if (0xf < local_48) {
      operator_delete(local_60[0]);
    }
  }
  return iVar2;
}

