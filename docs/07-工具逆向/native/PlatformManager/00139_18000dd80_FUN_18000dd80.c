
ulonglong FUN_18000dd80(int *param_1,int *param_2,longlong param_3,longlong param_4)

{
  int iVar1;
  int *piVar2;
  int iVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  undefined4 uVar7;
  longlong lVar8;
  longlong lVar9;
  int iVar10;
  longlong lVar11;
  int aiStack_c8 [2];
  int iStack_c0;
  longlong lStack_b8;
  int iStack_b0;
  int iStack_ac;
  int aiStack_a8 [2];
  undefined4 uStack_a0;
  longlong lStack_98;
  undefined4 auStack_90 [4];
  undefined4 *puStack_80;
  int aiStack_78 [4];
  longlong lStack_68;
  longlong lStack_60;
  uint uStack_58;
  undefined4 auStack_50 [4];
  undefined4 *puStack_40;
  
  if (*param_2 == 0) {
    return 0xfffffffd;
  }
  iVar3 = func_0x00018000dc30();
  if (iVar3 == -1) {
    if (param_4 == 0) {
      uVar6 = 0;
    }
    else {
      uVar4 = FUN_18000dce4(param_1,param_4);
      uVar6 = (ulonglong)uVar4;
    }
    if (param_3 == 0) {
      return uVar6;
    }
    func_0x000180012004(param_3);
    return uVar6;
  }
  uVar6 = FUN_18000f260(aiStack_78,*param_1 + 2);
  if ((int)uVar6 != 0) {
    return uVar6;
  }
  aiStack_78[0] = *param_1 + 2;
  uVar4 = FUN_18000f16c(auStack_90);
  uVar6 = (ulonglong)uVar4;
  if (uVar4 != 0) goto code_r0x00018000e23c;
  uVar4 = FUN_18000f16c(auStack_50);
  uVar6 = (ulonglong)uVar4;
  if (uVar4 == 0) {
    uVar4 = FUN_18000f1b8(aiStack_c8,param_1);
    uVar6 = (ulonglong)uVar4;
    if (uVar4 == 0) {
      uVar4 = FUN_18000f1b8(aiStack_a8,param_2);
      uVar6 = (ulonglong)uVar4;
      if (uVar4 == 0) {
        uStack_a0 = 0;
        iStack_c0 = 0;
        uStack_58 = (uint)(param_1[2] != param_2[2]);
        iVar3 = func_0x00018000dd54(aiStack_a8);
        if (iVar3 % 0x1c < 0x1b) {
          iVar3 = 0x1b - iVar3 % 0x1c;
          iStack_ac = iVar3;
          uVar4 = FUN_180010288(aiStack_c8,iVar3,aiStack_c8);
          uVar6 = (ulonglong)uVar4;
          if (uVar4 == 0) {
            uVar4 = FUN_180010288(aiStack_a8,iVar3,aiStack_a8);
            uVar6 = (ulonglong)uVar4;
            if (uVar4 == 0) goto code_r0x00018000deef;
          }
        }
        else {
          iStack_ac = 0;
code_r0x00018000deef:
          iVar3 = aiStack_a8[0] + -1;
          iVar10 = aiStack_c8[0] + -1;
          uVar4 = FUN_18000fcd8(aiStack_a8,iVar10 - iVar3);
          uVar6 = (ulonglong)uVar4;
          if (uVar4 == 0) {
            lVar8 = (longlong)iVar3;
            lVar11 = (longlong)iVar10;
            lStack_60 = lVar8;
            iVar5 = func_0x00018000dbdc(aiStack_c8,aiStack_a8);
            lVar9 = lVar8;
            if (iVar5 != -1) {
              do {
                piVar2 = (int *)(lStack_68 + (lVar11 - lVar8) * 4);
                *piVar2 = *piVar2 + 1;
                uVar4 = FUN_180010fc4(aiStack_c8,aiStack_a8,aiStack_c8);
                uVar6 = (ulonglong)uVar4;
                if (uVar4 != 0) goto code_r0x00018000e218;
                iVar5 = func_0x00018000dbdc(aiStack_c8,aiStack_a8);
                lVar9 = lStack_60;
              } while (iVar5 != -1);
            }
            func_0x000180010e14(aiStack_a8,iVar10 - iVar3);
            iStack_b0 = aiStack_a8[0];
            iVar5 = aiStack_a8[0];
            if (aiStack_a8[0] <= iVar10) {
              do {
                if (iVar10 <= aiStack_c8[0]) {
                  uVar4 = *(uint *)(lStack_98 + lVar9 * 4);
                  if (*(uint *)(lStack_b8 + lVar11 * 4) == uVar4) {
                    lVar8 = (lVar11 - lVar9) * 4 + -4;
                    *(undefined4 *)(lVar8 + lStack_68) = 0xfffffff;
                  }
                  else {
                    uVar6 = ((ulonglong)*(uint *)(lStack_b8 + lVar11 * 4) << 0x1c |
                            (ulonglong)*(uint *)(lStack_b8 + -4 + lVar11 * 4)) / (ulonglong)uVar4;
                    if (0xfffffff < uVar6) {
                      uVar6 = 0xfffffff;
                    }
                    lVar8 = (lVar11 - lVar9) * 4 + -4;
                    *(uint *)(lVar8 + lStack_68) = (uint)uVar6 & 0xfffffff;
                  }
                  *(uint *)(lVar8 + lStack_68) = *(int *)(lVar8 + lStack_68) + 1U & 0xfffffff;
                  do {
                    *(uint *)(lVar8 + lStack_68) = *(int *)(lVar8 + lStack_68) - 1U & 0xfffffff;
                    func_0x000180012004();
                    if (aiStack_a8[0] + -2 < 0) {
                      uVar7 = 0;
                    }
                    else {
                      uVar7 = *(undefined4 *)(lStack_98 + -4 + lVar9 * 4);
                    }
                    *puStack_80 = uVar7;
                    puStack_80[1] = *(undefined4 *)(lStack_98 + lVar9 * 4);
                    auStack_90[0] = 2;
                    uVar4 = FUN_180010380(auStack_90,*(undefined4 *)(lVar8 + lStack_68),auStack_90);
                    uVar6 = (ulonglong)uVar4;
                    if (uVar4 != 0) goto code_r0x00018000e218;
                    if (iVar10 + -2 < 0) {
                      uVar7 = 0;
                    }
                    else {
                      uVar7 = *(undefined4 *)(lStack_b8 + -8 + lVar11 * 4);
                    }
                    *puStack_40 = uVar7;
                    if (iVar10 + -1 < 0) {
                      uVar7 = 0;
                    }
                    else {
                      uVar7 = *(undefined4 *)(lStack_b8 + -4 + lVar11 * 4);
                    }
                    puStack_40[1] = uVar7;
                    puStack_40[2] = *(undefined4 *)(lStack_b8 + lVar11 * 4);
                    auStack_50[0] = 3;
                    iVar5 = func_0x00018000dc30(auStack_90,auStack_50);
                    lVar9 = lStack_60;
                  } while (iVar5 == 1);
                  uVar4 = FUN_180010380(aiStack_a8,*(undefined4 *)(lVar8 + lStack_68),auStack_90);
                  uVar6 = (ulonglong)uVar4;
                  if (uVar4 != 0) goto code_r0x00018000e218;
                  iVar1 = (iVar10 - iVar3) + -1;
                  uVar4 = FUN_18000fcd8(auStack_90,iVar1);
                  uVar6 = (ulonglong)uVar4;
                  if (uVar4 != 0) goto code_r0x00018000e218;
                  uVar4 = FUN_180010fc4(aiStack_c8,auStack_90,aiStack_c8);
                  uVar6 = (ulonglong)uVar4;
                  if (uVar4 != 0) goto code_r0x00018000e218;
                  iVar5 = iStack_b0;
                  if (iStack_c0 == 1) {
                    uVar4 = FUN_18000dce4(aiStack_a8,auStack_90);
                    uVar6 = (ulonglong)uVar4;
                    if (uVar4 != 0) goto code_r0x00018000e218;
                    uVar4 = FUN_18000fcd8(auStack_90,iVar1);
                    uVar6 = (ulonglong)uVar4;
                    if (uVar4 != 0) goto code_r0x00018000e218;
                    uVar4 = FUN_18000d988(aiStack_c8,auStack_90,aiStack_c8);
                    uVar6 = (ulonglong)uVar4;
                    if (uVar4 != 0) goto code_r0x00018000e218;
                    *(uint *)(lVar8 + lStack_68) = *(int *)(lVar8 + lStack_68) - 1U & 0xfffffff;
                    iVar5 = iStack_b0;
                  }
                }
                iVar10 = iVar10 + -1;
                lVar11 = lVar11 + -1;
                lVar9 = lStack_60;
              } while (iVar5 <= iVar10);
            }
            if (aiStack_c8[0] == 0) {
              iStack_c0 = 0;
            }
            else {
              iStack_c0 = param_1[2];
            }
            if (param_3 != 0) {
              func_0x00018000db28(aiStack_78);
              func_0x00018000e82c(aiStack_78,param_3);
              *(uint *)(param_3 + 8) = uStack_58;
            }
            if (param_4 != 0) {
              FUN_18000e308(aiStack_c8,iStack_ac,aiStack_c8,0);
              func_0x00018000e82c(aiStack_c8,param_4);
            }
            uVar6 = 0;
          }
        }
code_r0x00018000e218:
        FUN_18000db54(aiStack_a8);
      }
      FUN_18000db54(aiStack_c8);
    }
    FUN_18000db54(auStack_50);
  }
  FUN_18000db54(auStack_90);
code_r0x00018000e23c:
  FUN_18000db54(aiStack_78);
  return uVar6;
}

