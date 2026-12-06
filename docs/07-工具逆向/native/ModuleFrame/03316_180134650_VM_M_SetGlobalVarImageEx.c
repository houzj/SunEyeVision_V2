
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_SetGlobalVarImageEx
              (longlong param_1,longlong param_2,undefined4 param_3,undefined8 *param_4,
              undefined8 param_5,undefined1 param_6)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 auStack_a8 [32];
  undefined8 local_88;
  ulonglong local_80;
  undefined4 local_78;
  undefined8 *local_70;
  undefined1 local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x134650  194  VM_M_SetGlobalVarImageEx */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_1 == 0) || (param_2 == 0)) || (param_4 == (undefined8 *)0x0)) {
    iVar2 = -0x1fffffff;
  }
  else {
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_80 = (ulonglong)*(uint *)(param_4 + 1);
    local_68 = param_6;
    local_88 = *param_4;
    local_70 = (undefined8 *)param_5;
    iVar2 = FUN_180126f00(local_80,param_1,param_2,param_3);
    local_78 = param_3;
    if (iVar2 == 0) {
      cVar1 = FUN_18001dbc0(0);
      if (cVar1 == '\0') {
        return 0;
      }
      puVar3 = (undefined8 *)FUN_18008f870(local_58,0);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      uVar4 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x3e5);
      local_80 = param_2;
      local_70 = puVar3;
      FUN_180015b40(uVar4,0,"[%s@%d] VM_M_SetGlobalVarImageEx(szName=%s, nIndex=%d) return code: %s"
                    ,"VM_M_SetGlobalVarImageEx");
    }
    else {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 == '\0') {
        return iVar2;
      }
      puVar3 = (undefined8 *)FUN_18008f870(local_58,iVar2);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      uVar4 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x3e1);
      local_80 = param_2;
      local_70 = puVar3;
      FUN_180015b40(uVar4,4,"[%s@%d] VM_M_SetGlobalVarImageEx(szName=%s, nIndex=%d) return code: %s"
                    ,"VM_M_SetGlobalVarImageEx");
    }
    if (0xf < local_40) {
      operator_delete(local_58[0]);
    }
  }
  return iVar2;
}

