
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_SetModuleParamBinding(longlong param_1,int param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  char *pcVar6;
  longlong lVar7;
  int iVar8;
  longlong lVar9;
  undefined1 auStack_1c8 [32];
  undefined1 *local_1a8;
  undefined8 *local_1a0;
  undefined4 local_198;
  longlong local_190;
  undefined8 *local_188;
  undefined1 local_178;
  undefined7 uStack_177;
  undefined8 local_168;
  ulonglong local_160;
  undefined1 local_158 [272];
  ulonglong local_48;
  
                    /* 0x1457f0  217  VM_M_SetModuleParamBinding */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  if (DAT_1802b229e == '\0') {
    if (param_1 == 0) {
      iVar2 = -0x1fffffff;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_1a0 = (undefined8 *)CONCAT44(local_1a0._4_4_,param_2);
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x9cf);
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_SetModuleParamBinding(nArrySize=%d)",
                      "VM_M_SetModuleParamBinding");
      }
      iVar2 = 0;
      iVar8 = 0;
      lVar9 = 0;
      if (0 < param_2) {
        pcVar6 = (char *)(param_1 + 4);
        do {
          lVar5 = (longlong)iVar8 * 0x298 + param_1;
          lVar7 = lVar5 + 0x88;
          FUN_180144360(lVar7,local_158);
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            puVar4 = (undefined8 *)FUN_180107710(&local_178,*(undefined4 *)(pcVar6 + 0x80));
            if (0xf < (ulonglong)puVar4[3]) {
              puVar4 = (undefined8 *)*puVar4;
            }
            uVar3 = FUN_18001db50();
            local_198 = *(undefined4 *)(pcVar6 + -4);
            local_1a0 = (undefined8 *)CONCAT44(local_1a0._4_4_,iVar8);
            local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x9d8);
            local_190 = lVar5 + 4;
            local_188 = puVar4;
            FUN_180015b40(uVar3,2,"[%s@%d] [%d] --> moduleId=%d, paramName=%s, dstValueType=%s",
                          "VM_M_SetModuleParamBinding");
            if (0xf < local_160) {
              operator_delete((void *)CONCAT71(uStack_177,local_178));
            }
          }
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            puVar4 = (undefined8 *)FUN_180107500(&local_178,lVar7);
            if (0xf < (ulonglong)puVar4[3]) {
              puVar4 = (undefined8 *)*puVar4;
            }
            uVar3 = FUN_18001db50();
            local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x9d9);
            local_1a0 = puVar4;
            FUN_180015b40(uVar3,2,"[%s@%d] %s","VM_M_SetModuleParamBinding");
            if (0xf < local_160) {
              operator_delete((void *)CONCAT71(uStack_177,local_178));
            }
          }
          local_160 = 0xf;
          local_168 = 0;
          local_178 = 0;
          if (*pcVar6 == '\0') {
            lVar7 = 0;
          }
          else {
            lVar7 = -1;
            do {
              lVar7 = lVar7 + 1;
            } while (pcVar6[lVar7] != '\0');
          }
          FUN_180006300(&local_178,pcVar6,lVar7);
          if ((DAT_1802b40c4 & 1) == 0) {
            DAT_1802b40c4 = DAT_1802b40c4 | 1;
            FUN_1800bd270();
            atexit((_func_5014 *)&LAB_1802033c0);
          }
          local_1a8 = local_158;
          iVar2 = FUN_1800bd4a0(&DAT_1802b40d0,*(undefined4 *)(pcVar6 + -4),&local_178,
                                *(undefined4 *)(pcVar6 + 0x80));
          if (0xf < local_160) {
            operator_delete((void *)CONCAT71(uStack_177,local_178));
          }
          if (iVar2 != 0) break;
          lVar9 = lVar9 + 1;
          iVar8 = iVar8 + 1;
          pcVar6 = pcVar6 + 0x298;
        } while (lVar9 < param_2);
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18008f870(&local_178,iVar2);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x9e7);
        local_1a0 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_SetModuleParamBinding");
        if (0xf < local_160) {
          operator_delete((void *)CONCAT71(uStack_177,local_178));
        }
      }
    }
  }
  else {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x9c8);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_SetModuleParamBinding");
    }
    iVar2 = -0x1ffffff9;
  }
  return iVar2;
}

