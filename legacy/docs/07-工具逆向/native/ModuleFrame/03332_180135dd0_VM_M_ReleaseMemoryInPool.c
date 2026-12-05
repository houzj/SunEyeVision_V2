
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_ReleaseMemoryInPool(longlong param_1,longlong param_2)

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
  
                    /* 0x135dd0  163  VM_M_ReleaseMemoryInPool */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((param_1 == 0) || (param_2 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_58 = 0x534;
      local_50 = (undefined8 *)param_1;
      local_48 = param_2;
      FUN_180015b40(uVar3,0,"[%s@%d] VM_M_ReleaseMemoryInPool(hModule=0x%x, baseAddr=0x%x)",
                    "VM_M_ReleaseMemoryInPool");
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    uVar2 = FUN_180129160();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x538;
      local_50 = puVar4;
      FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_ReleaseMemoryInPool");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  return uVar2;
}

