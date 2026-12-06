
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int VM_M_BindGlobalVar(longlong param_1,int param_2)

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
  undefined1 local_178 [272];
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x141bb0  47  VM_M_BindGlobalVar */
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
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x74b);
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_BindGlobalVar(nArrySize=%d)","VM_M_BindGlobalVar");
      }
      iVar2 = 0;
      iVar8 = 0;
      lVar9 = 0;
      if (0 < param_2) {
        pcVar6 = (char *)(param_1 + 8);
        do {
          lVar5 = (longlong)iVar8 * 0x358 + param_1;
          lVar7 = lVar5 + 0x88;
          FUN_180144360(lVar7,local_178);
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            puVar4 = (undefined8 *)FUN_180107710(&local_68,*(undefined4 *)(pcVar6 + -4));
            if (0xf < (ulonglong)puVar4[3]) {
              puVar4 = (undefined8 *)*puVar4;
            }
            uVar3 = FUN_18001db50();
            local_198 = *(undefined4 *)(pcVar6 + -8);
            local_1a0 = (undefined8 *)CONCAT44(local_1a0._4_4_,iVar8);
            local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x754);
            local_190 = lVar5 + 8;
            local_188 = puVar4;
            FUN_180015b40(uVar3,2,"[%s@%d] [%d] --> moduleId=%d, varName=%s, type=%s",
                          "VM_M_BindGlobalVar");
            if (0xf < local_50) {
              operator_delete((void *)CONCAT71(uStack_67,local_68));
            }
          }
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            puVar4 = (undefined8 *)FUN_180107500(&local_68,lVar7);
            if (0xf < (ulonglong)puVar4[3]) {
              puVar4 = (undefined8 *)*puVar4;
            }
            uVar3 = FUN_18001db50();
            local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x755);
            local_1a0 = puVar4;
            FUN_180015b40(uVar3,2,"[%s@%d] %s","VM_M_BindGlobalVar");
            if (0xf < local_50) {
              operator_delete((void *)CONCAT71(uStack_67,local_68));
            }
          }
          local_50 = 0xf;
          local_58 = 0;
          local_68 = 0;
          if (*pcVar6 == '\0') {
            lVar7 = 0;
          }
          else {
            lVar7 = -1;
            do {
              lVar7 = lVar7 + 1;
            } while (pcVar6[lVar7] != '\0');
          }
          FUN_180006300(&local_68,pcVar6,lVar7);
          if ((DAT_1802b3ec0 & 1) == 0) {
            DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
            FUN_18009b460();
            atexit((_func_5014 *)&LAB_1802031f0);
          }
          local_1a8 = local_178;
          iVar2 = FUN_18009b680(&DAT_1802b3ed0,*(undefined4 *)(pcVar6 + -8),&local_68,
                                *(undefined4 *)(pcVar6 + -4));
          if (0xf < local_50) {
            operator_delete((void *)CONCAT71(uStack_67,local_68));
          }
          if (iVar2 != 0) break;
          lVar9 = lVar9 + 1;
          iVar8 = iVar8 + 1;
          pcVar6 = pcVar6 + 0x358;
        } while (lVar9 < param_2);
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar4 = (undefined8 *)FUN_18008f870(&local_68,iVar2);
        if (0xf < (ulonglong)puVar4[3]) {
          puVar4 = (undefined8 *)*puVar4;
        }
        uVar3 = FUN_18001db50();
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x75f);
        local_1a0 = puVar4;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_BindGlobalVar");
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
      local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x744);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_BindGlobalVar");
    }
    iVar2 = -0x1ffffff9;
  }
  return iVar2;
}

