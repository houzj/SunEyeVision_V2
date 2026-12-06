
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong VM_M_UnBindGlobalVar(longlong param_1,int param_2)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  int iVar7;
  ulonglong uVar8;
  char *pcVar9;
  ulonglong uVar10;
  ulonglong uVar11;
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
  
                    /* 0x141f50  237  VM_M_UnBindGlobalVar */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1c8;
  if (DAT_1802b229e == '\0') {
    if (param_1 == 0) {
      uVar4 = 0xe0000001;
    }
    else {
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        uVar3 = FUN_18001db50();
        local_1a0 = (undefined8 *)CONCAT44(local_1a0._4_4_,param_2);
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x76e);
        FUN_180015b40(uVar3,2,"[%s@%d] VM_M_UnBindGlobalVar(nArrySize=%d)","VM_M_UnBindGlobalVar");
      }
      uVar10 = 0;
      uVar4 = uVar10;
      if (0 < param_2) {
        pcVar9 = (char *)(param_1 + 8);
        uVar8 = uVar10;
        uVar11 = uVar10;
        do {
          iVar7 = (int)uVar8;
          lVar6 = (longlong)iVar7 * 0x358 + param_1;
          FUN_180144360(lVar6 + 0x88,local_178);
          cVar1 = FUN_18001dbc0(2);
          if (cVar1 != '\0') {
            puVar5 = (undefined8 *)FUN_180107710(&local_68,*(undefined4 *)(pcVar9 + -4));
            if (0xf < (ulonglong)puVar5[3]) {
              puVar5 = (undefined8 *)*puVar5;
            }
            uVar3 = FUN_18001db50();
            local_198 = *(undefined4 *)(pcVar9 + -8);
            local_1a0 = (undefined8 *)CONCAT44(local_1a0._4_4_,iVar7);
            local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x777);
            local_190 = lVar6 + 8;
            local_188 = puVar5;
            FUN_180015b40(uVar3,2,"[%s@%d] [%d] --> moduleId=%d, varName=%s, type=%s",
                          "VM_M_UnBindGlobalVar");
            if (0xf < local_50) {
              operator_delete((void *)CONCAT71(uStack_67,local_68));
            }
          }
          local_50 = 0xf;
          local_58 = 0;
          local_68 = 0;
          uVar4 = uVar10;
          if (*pcVar9 != '\0') {
            uVar4 = 0xffffffffffffffff;
            do {
              uVar4 = uVar4 + 1;
            } while (pcVar9[uVar4] != '\0');
          }
          FUN_180006300(&local_68,pcVar9,uVar4);
          if ((DAT_1802b3ec0 & 1) == 0) {
            DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
            FUN_18009b460();
            atexit((_func_5014 *)&LAB_1802031f0);
          }
          local_1a8 = local_178;
          uVar2 = FUN_18009bde0(&DAT_1802b3ed0,*(undefined4 *)(pcVar9 + -8));
          uVar4 = (ulonglong)uVar2;
          if (0xf < local_50) {
            operator_delete((void *)CONCAT71(uStack_67,local_68));
          }
          if (uVar2 != 0) {
            cVar1 = FUN_18001dbc0(4);
            if (cVar1 != '\0') {
              uVar3 = FUN_18001db50();
              local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x780);
              local_1a0 = (undefined8 *)(param_1 + 8 + (longlong)iVar7 * 0x358);
              FUN_180015b40(uVar3,4,"[%s@%d] Unbind failed, var name=%s","VM_M_UnBindGlobalVar");
            }
            break;
          }
          uVar11 = uVar11 + 1;
          uVar8 = (ulonglong)(iVar7 + 1);
          pcVar9 = pcVar9 + 0x358;
        } while ((longlong)uVar11 < (longlong)param_2);
      }
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        puVar5 = (undefined8 *)FUN_18008f870(&local_68,uVar4);
        if (0xf < (ulonglong)puVar5[3]) {
          puVar5 = (undefined8 *)*puVar5;
        }
        uVar3 = FUN_18001db50();
        local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x785);
        local_1a0 = puVar5;
        FUN_180015b40(uVar3,2,"[%s@%d] return code: %s","VM_M_UnBindGlobalVar");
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
      local_1a8 = (undefined1 *)CONCAT44(local_1a8._4_4_,0x767);
      FUN_180015b40(uVar3,4,"[%s@%d] Do not support this operation in reentrant mode.",
                    "VM_M_UnBindGlobalVar");
    }
    uVar4 = 0xe0000007;
  }
  return uVar4;
}

