
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_GetProcessorInfo(uint *param_1)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x141a70  136  VM_M_GetProcessorInfo */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (param_1 == (uint *)0x0) {
    return 0xe0000001;
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_48 = 0x734;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_GetProcessorInfo()","VM_M_GetProcessorInfo");
  }
  memset(param_1,0,0x208);
  uVar2 = Concurrency::details::_GetConcurrency();
  *param_1 = uVar2;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_40 = (undefined8 *)CONCAT44(local_40._4_4_,*param_1);
    local_48 = 0x73b;
    FUN_180015b40(uVar3,2,"[%s@%d] Logical processor number is %d","VM_M_GetProcessorInfo");
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,0);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_48 = 0x73c;
    local_40 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_GetProcessorInfo");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return 0;
}

