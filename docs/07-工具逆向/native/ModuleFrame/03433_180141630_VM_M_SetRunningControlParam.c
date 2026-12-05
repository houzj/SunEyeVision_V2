
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_SetRunningControlParam(char *param_1)

{
  char cVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  int local_48;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x141630  229  VM_M_SetRunningControlParam */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (param_1 != (char *)0x0) {
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      cVar2 = param_1[1];
      cVar1 = *param_1;
      uVar3 = FUN_18001db50();
      local_50 = (undefined8 *)CONCAT44(local_50._4_4_,(int)cVar1);
      local_58 = 0x6fc;
      local_48 = (int)cVar2;
      FUN_180015b40(uVar3,2,
                    "[%s@%d] VM_M_SetRunningControlParam(enableUploadRst=%d, enableBranch=%d)",
                    "VM_M_SetRunningControlParam");
    }
    lVar4 = FUN_18008ec00();
    *(bool *)(lVar4 + 1) = param_1[1] != '\0';
    *(bool *)lVar4 = *param_1 != '\0';
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(local_38,0);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar3 = FUN_18001db50();
      local_58 = 0x700;
      local_50 = puVar5;
      FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetRunningControlParam");
      if (0xf < local_20) {
        operator_delete(local_38[0]);
      }
    }
  }
  return 0;
}

