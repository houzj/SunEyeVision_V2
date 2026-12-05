
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_AllocateMemoryInPool(longlong param_1,undefined4 *param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_88 [32];
  longlong local_68;
  undefined8 *local_60;
  undefined4 local_58;
  undefined4 local_50;
  void *local_48 [3];
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x135c90  21  VM_M_AllocateMemoryInPool */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
  if (((param_1 == 0) || (param_2 == (undefined4 *)0x0)) || (param_3 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_50 = param_2[1];
      local_58 = *param_2;
      local_68 = CONCAT44(local_68._4_4_,0x522);
      local_60 = (undefined8 *)param_1;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_AllocateMemoryInPool(hModule=0x%x, nSize=%u, nAlignment=%d)",
                    "VM_M_AllocateMemoryInPool");
    }
    if ((DAT_1802b3b28 & 1) == 0) {
      DAT_1802b3b28 = DAT_1802b3b28 | 1;
      atexit((_func_5014 *)&DAT_180202e90);
    }
    local_68 = param_3;
    uVar2 = FUN_180128f60();
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_68 = CONCAT44(local_68._4_4_,0x526);
      local_60 = puVar4;
      FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_AllocateMemoryInPool");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

