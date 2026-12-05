
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetDefaultConfigByFile(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x1332c0  87  VM_M_GetDefaultConfigByFile */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_58 = 0x2e6;
    local_50 = (undefined8 *)param_2;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetDefaultConfigByFile(szAlgXmlFile=%s)",
                  "VM_M_GetDefaultConfigByFile");
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar2 = FUN_180125510();
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0x2ea;
    local_50 = puVar4;
    FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_GetDefaultConfigByFile");
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  return uVar2;
}

