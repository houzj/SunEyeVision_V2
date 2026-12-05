
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_AllocateAlgMemory64(longlong param_1,ulonglong param_2,undefined4 param_3,longlong param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined8 *local_70;
  ulonglong local_68;
  undefined4 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x133620  20  VM_M_AllocateAlgMemory64 */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if ((param_1 == 0) || (param_4 == 0)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,0x31e);
      local_70 = (undefined8 *)param_1;
      local_68 = param_2;
      local_60 = param_3;
      FUN_180015b40(uVar3,0,
                    "[%s@%d] VM_M_AllocateAlgMemory64(hModule=0x%x, nSize=%llu, nAlignment=%d)",
                    "VM_M_AllocateAlgMemory64");
    }
    if (param_2 < 100000000) {
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      local_78 = param_4;
      uVar2 = FUN_1801264d0();
    }
    else {
      if ((DAT_1802b3b28 & 1) == 0) {
        DAT_1802b3b28 = DAT_1802b3b28 | 1;
        atexit((_func_5014 *)&DAT_180202e90);
      }
      local_78 = param_4;
      uVar2 = FUN_180128f60();
    }
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_58,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_78 = CONCAT44(local_78._4_4_,0x32a);
      local_70 = puVar4;
      FUN_180015b40(uVar3,0,"[%s@%d] return code: %s","VM_M_AllocateAlgMemory64");
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
    }
  }
  return uVar2;
}

