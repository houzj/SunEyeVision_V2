
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong VM_M_DelModuleParamBinding(longlong param_1,int param_2)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  int iVar6;
  ulonglong uVar7;
  char *pcVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  undefined4 local_78;
  longlong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x145b70  66  VM_M_DelModuleParamBinding */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (DAT_1802b229e == '\0') {
    if (param_1 == 0) {
      uVar4 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_80 = (undefined8 *)CONCAT44(local_80._4_4_,param_2);
        local_88 = 0x9f6;
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_DelModuleParamBinding(nArrySize=%d)",
                      "VM_M_DelModuleParamBinding");
      }
      uVar9 = 0;
      uVar4 = uVar9;
      if (0 < param_2) {
        pcVar8 = (char *)(param_1 + 4);
        uVar7 = uVar9;
        uVar10 = uVar9;
        do {
          cVar1 = FUN_18001dbc0(2);
          iVar6 = (int)uVar7;
          if (cVar1 != '\0') {
            uVar3 = FUN_18001db50();
            local_78 = *(undefined4 *)(pcVar8 + -4);
            local_80 = (undefined8 *)CONCAT44(local_80._4_4_,iVar6);
            local_88 = 0x9fc;
            local_70 = param_1 + 4 + (longlong)iVar6 * 0x298;
            FUN_180015b40(uVar3,2,"[%s@%d] [%d] --> moduleId=%d, varName=%s",
                          "VM_M_DelModuleParamBinding");
          }
          local_50 = 0xf;
          local_58 = 0;
          local_68 = 0;
          uVar4 = uVar9;
          if (*pcVar8 != '\0') {
            uVar4 = 0xffffffffffffffff;
            do {
              uVar4 = uVar4 + 1;
            } while (pcVar8[uVar4] != '\0');
          }
          FUN_180006300(&local_68,pcVar8,uVar4);
          if ((DAT_1802b40c4 & 1) == 0) {
            DAT_1802b40c4 = DAT_1802b40c4 | 1;
            FUN_1800bd270();
            atexit((_func_5014 *)&LAB_1802033c0);
          }
          uVar2 = FUN_1800bdb50(&DAT_1802b40d0,*(undefined4 *)(pcVar8 + -4));
          uVar4 = (ulonglong)uVar2;
          if (0xf < local_50) {
            operator_delete((void *)CONCAT71(uStack_67,local_68));
          }
          if (uVar2 != 0) {
            cVar1 = FUN_18001dbc0(4);
            if (cVar1 != '\0') {
              uVar3 = FUN_18001db50();
              local_88 = 0xa02;
              local_80 = (undefined8 *)(param_1 + 4 + (longlong)iVar6 * 0x298);
              FUN_180015b40(uVar3,4,"[%s@%d] Delete module param binding failed, param name=%s",
                            "VM_M_DelModuleParamBinding");
            }
            break;
          }
          uVar10 = uVar10 + 1;
          uVar7 = (ulonglong)(iVar6 + 1);
          pcVar8 = pcVar8 + 0x298;
        } while ((longlong)uVar10 < (longlong)param_2);
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar5 = (undefined8 *)FUN_18008f870(&local_68,uVar4);
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        uVar3 = FUN_18001db50();
        local_88 = 0xa07;
        local_80 = puVar5;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_DelModuleParamBinding");
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_88 = 0x9ef;
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_DelModuleParamBinding");
    }
    uVar4 = 0xe0000007;
  }
  return uVar4;
}

