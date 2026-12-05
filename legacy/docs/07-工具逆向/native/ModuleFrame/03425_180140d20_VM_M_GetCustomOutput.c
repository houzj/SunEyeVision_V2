
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
VM_M_GetCustomOutput(undefined4 param_1,undefined4 param_2,longlong param_3,undefined4 *param_4)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_98 [32];
  undefined4 *local_78;
  undefined8 *local_70;
  undefined4 local_68;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x140d20  86  VM_M_GetCustomOutput */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  if (DAT_1802b229e == '\0') {
    if ((param_3 == 0) || (param_4 == (undefined4 *)0x0)) {
      uVar2 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
        local_78 = (undefined4 *)CONCAT44(local_78._4_4_,0x67e);
        local_68 = param_2;
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_GetCustomOutput(nProcedureId=%d, index=%d)",
                      "VM_M_GetCustomOutput");
      }
      uVar3 = FUN_18008eb00();
      local_78 = param_4;
      uVar2 = FUN_18007d200(uVar3,param_1,param_2,param_3);
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_180107820(local_58,param_3);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_78 = (undefined4 *)CONCAT44(local_78._4_4_,0x682);
        local_70 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] %s","VM_M_GetCustomOutput");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_68 = *param_4;
        local_70 = (undefined8 *)CONCAT44(local_70._4_4_,param_1);
        local_78 = (undefined4 *)CONCAT44(local_78._4_4_,0x684);
        FUN_180015b40(uVar3,2,"[%s@%d] Procedure %d contains %d custom output field(s)",
                      "VM_M_GetCustomOutput");
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18008f870(local_58,uVar2);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_78 = (undefined4 *)CONCAT44(local_78._4_4_,0x686);
        local_70 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetCustomOutput");
        if (0xf < local_40) {
          operator_delete(local_58[0]);
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_78 = (undefined4 *)CONCAT44(local_78._4_4_,0x677);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_GetCustomOutput");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

