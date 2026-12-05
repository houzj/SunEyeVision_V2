
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1800bcc30(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                 undefined4 param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined4 local_80;
  undefined8 *local_78;
  undefined8 local_70;
  undefined8 *local_68;
  undefined8 local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  puVar4 = param_3;
  if (0xf < (ulonglong)param_3[3]) {
    puVar4 = (undefined8 *)*param_3;
  }
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  local_88 = param_5;
  iVar2 = FUN_180043110(&DAT_1802b22d0,param_2,puVar4,param_4);
  local_80 = param_2;
  local_70 = param_4;
  if (iVar2 == 0) {
    cVar1 = FUN_18001dbc0(1);
    if (cVar1 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18001db50();
      local_88 = 0x2c6;
      local_78 = param_3;
      FUN_180015b40(uVar3,1,"[%s@%d] Module[%d] set %s = %s",
                    "CModuleParamBindingHandler::SetModuleParam");
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      local_68 = (undefined8 *)FUN_18008f870(local_50,iVar2);
      if (0xf < (ulonglong)local_68[3]) {
        local_68 = (undefined8 *)*local_68;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar3 = FUN_18001db50();
      local_88 = 0x2c2;
      local_78 = param_3;
      FUN_180015b40(uVar3,4,"[%s@%d] Module[%d] set %s = %s failed, error code=%s",
                    "CModuleParamBindingHandler::SetModuleParam");
      if (0xf < local_38) {
        operator_delete(local_50[0]);
      }
    }
  }
  return iVar2;
}

