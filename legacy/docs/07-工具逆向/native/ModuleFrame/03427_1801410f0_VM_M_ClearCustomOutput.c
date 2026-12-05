
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_ClearCustomOutput(undefined4 param_1)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x1410f0  54  VM_M_ClearCustomOutput */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (DAT_1802b229e != '\0') {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_48 = 0x6a0;
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_ClearCustomOutput");
    }
    return 0xe0000007;
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_40 = (undefined8 *)CONCAT44(local_40._4_4_,param_1);
    local_48 = 0x6a2;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_ClearCustomOutput(nProcedureId=%d)","VM_M_ClearCustomOutput"
                 );
  }
  if ((DAT_1802b3d60 & 1) == 0) {
    DAT_1802b3d60 = DAT_1802b3d60 | 1;
    FUN_18007cb00();
    atexit((_func_5014 *)&LAB_180203080);
  }
  uVar2 = FUN_18007d650(&DAT_1802b3d68,param_1);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0x6a6;
    local_40 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_ClearCustomOutput");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

