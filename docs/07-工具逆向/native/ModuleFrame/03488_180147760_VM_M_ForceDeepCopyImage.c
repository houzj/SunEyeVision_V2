
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_ForceDeepCopyImage(char param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  char *pcVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  char *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x147760  79  VM_M_ForceDeepCopyImage */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    pcVar4 = "false";
    if (param_1 != '\0') {
      pcVar4 = "true";
    }
    uVar2 = FUN_18001db50();
    local_48 = 0xb0d;
    local_40 = pcVar4;
    FUN_180015b40(uVar2,2,"[%s@%d] VM_M_ForceDeepCopyImage(force=%s)","VM_M_ForceDeepCopyImage");
  }
  DAT_1802b229c = param_1;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar3 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)puVar3[3]) {
      puVar3 = (undefined8 *)*puVar3;
    }
    uVar2 = FUN_18001db50();
    local_48 = 0xb11;
    local_40 = (char *)puVar3;
    FUN_180015b40(uVar2,2,"[%s@%d] return code: %s","VM_M_ForceDeepCopyImage");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

