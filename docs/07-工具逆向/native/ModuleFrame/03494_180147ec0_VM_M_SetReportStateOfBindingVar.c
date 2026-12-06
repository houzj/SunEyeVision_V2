
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetReportStateOfBindingVar(undefined4 param_1,byte param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  uint local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x147ec0  227  VM_M_SetReportStateOfBindingVar */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = (uint)param_2;
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
    local_58 = 0xb57;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetReportStateOfBindingVar(nModuleId=%d, state=%d)",
                  "VM_M_SetReportStateOfBindingVar");
  }
  if ((DAT_1802b3f70 & 1) == 0) {
    DAT_1802b3f70 = DAT_1802b3f70 | 1;
    FUN_180093940();
    atexit(FUN_1802032e0);
  }
  uVar2 = FUN_18009a120(&DAT_1802b3f80,param_1,param_2);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0xb5b;
    local_50 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetReportStateOfBindingVar");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

