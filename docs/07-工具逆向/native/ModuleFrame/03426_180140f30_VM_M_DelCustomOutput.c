
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_DelCustomOutput(undefined4 param_1,char *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 *local_50;
  char *local_48;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x140f30  63  VM_M_DelCustomOutput */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if (DAT_1802b229e == '\0') {
    if (param_2 == (char *)0x0) {
      uVar2 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_50 = (undefined8 *)CONCAT44(local_50._4_4_,param_1);
        local_58 = 0x695;
        local_48 = param_2;
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_DelCustomOutput(nProcedureId=%d, outputName=%s)",
                      "VM_M_DelCustomOutput");
      }
      local_20 = 0xf;
      local_28 = 0;
      local_38 = 0;
      if (*param_2 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_2[lVar5] != '\0');
      }
      FUN_180006300(&local_38,param_2);
      if ((DAT_1802b3d60 & 1) == 0) {
        DAT_1802b3d60 = DAT_1802b3d60 | 1;
        FUN_18007cb00();
        atexit((_func_5014 *)&LAB_180203080);
      }
      uVar2 = FUN_18007d040(&DAT_1802b3d68,param_1,&local_38);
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
        local_58 = 0x699;
        local_50 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_DelCustomOutput");
        if (0xf < local_20) {
          operator_delete((void *)CONCAT71(uStack_37,local_38));
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_58 = 0x68e;
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_DelCustomOutput");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

