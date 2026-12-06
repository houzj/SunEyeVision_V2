
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_SetProcedureIO(undefined4 param_1,longlong param_2,int param_3,longlong param_4,int param_5)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  int local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x1455a0  223  VM_M_SetProcedureIO */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_3 < 1) || (param_2 != 0)) && ((param_5 < 1 || (param_4 != 0)))) {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_70 = param_5;
      local_78 = (undefined8 *)CONCAT44(local_78._4_4_,param_3);
      local_80 = (undefined8 *)CONCAT44(local_80._4_4_,param_1);
      local_88 = CONCAT44(local_88._4_4_,0x9ba);
      FUN_180015b40(uVar3,2,
                    "[%s@%d] VM_M_SetProcedureIO(nProcedureId=%d, nInputSize=%d, nOutputSize=%d)",
                    "VM_M_SetProcedureIO");
    }
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_180107e40(local_68,param_2,param_3);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_80 = (undefined8 *)&DAT_180229030;
      local_88 = CONCAT44(local_88._4_4_,0x9bb);
      local_78 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] Input-->%s%s","VM_M_SetProcedureIO");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_180107e40(local_68,param_4,param_5);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_80 = (undefined8 *)&DAT_180229030;
      local_88 = CONCAT44(local_88._4_4_,0x9bc);
      local_78 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] Output-->%s%s","VM_M_SetProcedureIO");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_80 = (undefined8 *)CONCAT44(local_80._4_4_,param_5);
    local_88 = param_4;
    uVar2 = FUN_180069f20();
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      puVar4 = (undefined8 *)FUN_18008f870(local_68,uVar2);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      uVar3 = FUN_18001db50();
      local_88 = CONCAT44(local_88._4_4_,0x9c0);
      local_80 = puVar4;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetProcedureIO");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
  }
  else {
    uVar2 = 0xe0000001;
  }
  return uVar2;
}

