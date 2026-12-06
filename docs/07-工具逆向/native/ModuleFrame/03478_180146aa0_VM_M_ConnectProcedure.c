
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_ConnectProcedure(undefined4 param_1,undefined4 param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  undefined4 local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x146aa0  59  VM_M_ConnectProcedure */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (DAT_1802b229e == '\0') {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
      local_58 = 0xa8b;
      local_48 = param_2;
      FUN_180015b40(uVar3,2,"[%s@%d] VM_M_ConnectProcedure(srcProcedureId=%d, dstProcedureId=%d)",
                    "VM_M_ConnectProcedure");
    }
    if ((DAT_1802b4120 & 1) == 0) {
      DAT_1802b4120 = DAT_1802b4120 | 1;
      FUN_1800e39c0();
      atexit(thunk_FUN_1800e3ac0);
    }
    uVar2 = FUN_1800e3c30(&DAT_1802b4128,param_1,param_2);
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0xa8f;
      local_50 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_ConnectProcedure");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
    uVar3 = 0;
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_58 = 0xa89;
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_ConnectProcedure");
    }
    uVar3 = 0xe0000007;
  }
  return uVar3;
}

