
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_AddLoop(undefined4 param_1,undefined4 param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  undefined4 local_48;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13dbd0  14  VM_M_AddLoop */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
    local_58 = 0x4ac;
    local_48 = param_2;
    FUN_180015b40(uVar3,2,"[%s@%d] VM_M_AddLoop(procedureId=%d, loopId=%d)","VM_M_AddLoop");
  }
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  FUN_180006300(&local_38,&DAT_18021cf35,0);
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar2 = FUN_180110070(&DAT_1802b2890,param_1,param_2,&local_38);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(uStack_37,local_38));
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    puVar4 = (undefined8 *)FUN_18008f870(&local_38,uVar2);
    if (0xf < (ulonglong)puVar4[3]) {
      puVar4 = (undefined8 *)*puVar4;
    }
    uVar3 = FUN_18001db50();
    local_58 = 0x4b0;
    local_50 = puVar4;
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_AddLoop");
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
    }
  }
  return uVar2;
}

