
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_SetCustomOutput(undefined4 param_1,undefined4 *param_2)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  undefined1 auStack_198 [32];
  undefined1 *local_178;
  undefined8 *local_170;
  undefined4 *local_168;
  undefined8 *local_160;
  undefined1 local_158 [272];
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x140a10  185  VM_M_SetCustomOutput */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  if (DAT_1802b229e == '\0') {
    if (param_2 == (undefined4 *)0x0) {
      uVar2 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_1);
        local_178 = (undefined1 *)CONCAT44(local_178._4_4_,0x665);
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetCustomOutput(nProcedureId=%d)","VM_M_SetCustomOutput"
                     );
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        local_160 = (undefined8 *)FUN_180107710(&local_48,*param_2);
        if (0xf < (ulonglong)local_160[3]) {
          local_160 = (undefined8 *)*local_160;
        }
        uVar3 = FUN_18001db50();
        local_170 = (undefined8 *)CONCAT44(local_170._4_4_,param_1);
        local_178 = (undefined1 *)CONCAT44(local_178._4_4_,0x667);
        local_168 = param_2 + 1;
        FUN_180015b40(uVar3,2,"[%s@%d] ProcedureId=%d, outputName=%s, type=%s",
                      "VM_M_SetCustomOutput");
        if (0xf < local_30) {
          operator_delete((void *)CONCAT71(uStack_47,local_48));
        }
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_180107500(&local_48,param_2 + 0x21);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_178 = (undefined1 *)CONCAT44(local_178._4_4_,0x668);
        local_170 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] %s","VM_M_SetCustomOutput");
        if (0xf < local_30) {
          operator_delete((void *)CONCAT71(uStack_47,local_48));
        }
      }
      FUN_180144360(param_2 + 0x21,local_158);
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      if (*(char *)(param_2 + 1) != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (*(char *)((longlong)(param_2 + 1) + lVar5) != '\0');
      }
      FUN_180006300(&local_48);
      if ((DAT_1802b3d60 & 1) == 0) {
        DAT_1802b3d60 = DAT_1802b3d60 | 1;
        FUN_18007cb00();
        atexit((_func_5014 *)&LAB_180203080);
      }
      local_178 = local_158;
      uVar2 = FUN_18007ccb0(&DAT_1802b3d68,param_1,&local_48,*param_2);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18008f870(&local_48,uVar2);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_178 = (undefined1 *)CONCAT44(local_178._4_4_,0x66f);
        local_170 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetCustomOutput");
        if (0xf < local_30) {
          operator_delete((void *)CONCAT71(uStack_47,local_48));
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_178 = (undefined1 *)CONCAT44(local_178._4_4_,0x65e);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_SetCustomOutput");
    }
    uVar2 = 0xe0000007;
  }
  return uVar2;
}

