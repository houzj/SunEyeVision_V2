
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_GetCurrentConfigOfSolution(longlong param_1,int param_2,undefined4 *param_3)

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
  
                    /* 0x145450  85  VM_M_GetCurrentConfigOfSolution */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (((param_1 == 0) || (param_2 < 1)) || (param_3 == (undefined4 *)0x0)) {
    uVar2 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_2);
      local_58 = 0x9a7;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_GetCurrentConfigOfSolution(nDataBuffLen=%d)",
                    "VM_M_GetCurrentConfigOfSolution");
    }
    uVar3 = FUN_18008e6b0();
    uVar2 = FUN_180067f00(uVar3,param_1,param_2,param_3);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_50 = (undefined8 *)CONCAT44(local_50._4_4_,*param_3);
      local_58 = 0x9ab;
      FUN_180015b40(uVar3,2,"[%s@%d] Real data len: %d","VM_M_GetCurrentConfigOfSolution");
    }
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_48,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x9ac;
      local_50 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetCurrentConfigOfSolution");
      if (0xf < local_30) {
        operator_delete(local_48[0]);
      }
    }
  }
  return uVar2;
}

