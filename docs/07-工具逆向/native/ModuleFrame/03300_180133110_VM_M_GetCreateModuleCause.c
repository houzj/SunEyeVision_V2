
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_GetCreateModuleCause(longlong param_1,undefined4 *param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x133110  83  VM_M_GetCreateModuleCause */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  cVar1 = FUN_18001dbc0(0);
  uVar4 = 0;
  if (cVar1 != '\0') {
    puVar2 = (undefined8 *)FUN_18008f870(local_48,param_2);
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    local_80 = (undefined8 *)FUN_18008f870(&local_68,param_1);
    if (0xf < (ulonglong)local_80[3]) {
      local_80 = (undefined8 *)*local_80;
    }
    uVar3 = FUN_18001db50();
    local_88 = 0x2da;
    local_78 = puVar2;
    FUN_180015b40(uVar3,0,"[%s@%d] VM_M_GetCreateModuleCause(hModule=%s, pCreateCause=%s)",
                  "VM_M_GetCreateModuleCause");
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  if ((param_1 == 0) || (param_2 == (undefined4 *)0x0)) {
    uVar4 = 0xe0000001;
  }
  else {
    *param_2 = *(undefined4 *)(param_1 + 8);
  }
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    puVar2 = (undefined8 *)FUN_18008f870(local_48,uVar4);
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    uVar3 = FUN_18001db50();
    local_88 = 0x2de;
    local_80 = puVar2;
    FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_GetCreateModuleCause");
    if (0xf < local_30) {
      operator_delete(local_48[0]);
    }
  }
  return uVar4;
}

