
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetImageBufferNodeNum(undefined4 param_1,undefined4 param_2)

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
  
                    /* 0x147610  202  VM_M_SetImageBufferNodeNum */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
    local_58 = 0xb00;
    local_48 = param_2;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetImageBufferNodeNum(nodeId=%d, num=%d)",
                  "VM_M_SetImageBufferNodeNum");
  }
  if ((DAT_1802b4358 & 1) == 0) {
    DAT_1802b4358 = DAT_1802b4358 | 1;
    FUN_18008f1a0();
    atexit(thunk_FUN_18008f260);
  }
  FUN_1800f0090(&DAT_1802b4360,param_1,param_2);
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  uVar2 = FUN_18006cc70();
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0xb05;
    local_50 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetImageBufferNodeNum");
    if (0xf < local_20) {
      operator_delete(local_38[0]);
    }
  }
  return uVar2;
}

