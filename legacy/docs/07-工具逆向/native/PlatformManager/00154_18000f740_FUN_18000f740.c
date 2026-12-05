
uint FUN_18000f740(int *param_1,int *param_2,undefined8 param_3)

{
  undefined4 uVar1;
  int iVar2;
  int iVar3;
  ulonglong uVar4;
  uint uVar5;
  uint uVar6;
  undefined4 *puVar7;
  undefined4 *puVar8;
  uint uVar9;
  uint auStack_c8 [4];
  undefined4 *puStack_b8;
  undefined1 auStack_b0 [24];
  uint auStack_98 [4];
  undefined4 *puStack_88;
  undefined1 auStack_80 [24];
  int aiStack_68 [4];
  undefined4 *puStack_58;
  int aiStack_50 [4];
  undefined4 *puStack_40;
  undefined1 auStack_38 [32];
  
  uVar9 = 0xfffffffe;
  iVar2 = *param_2;
  if (*param_1 < *param_2) {
    iVar2 = *param_1;
  }
  uVar6 = iVar2 >> 1;
  iVar2 = FUN_18000f260(auStack_c8,uVar6);
  if (iVar2 == 0) {
    iVar2 = FUN_18000f260(aiStack_68,*param_1 - uVar6);
    if (iVar2 == 0) {
      iVar2 = FUN_18000f260(auStack_98,uVar6);
      if (iVar2 == 0) {
        iVar2 = FUN_18000f260(aiStack_50,*param_2 - uVar6);
        if (iVar2 == 0) {
          iVar2 = uVar6 * 2;
          iVar3 = FUN_18000f260(auStack_b0,iVar2);
          if (iVar3 == 0) {
            iVar3 = FUN_18000f260(auStack_38,iVar2);
            if (iVar3 == 0) {
              iVar3 = FUN_18000f260(auStack_80,iVar2);
              if (iVar3 == 0) {
                puVar8 = *(undefined4 **)(param_1 + 4);
                puVar7 = *(undefined4 **)(param_2 + 4);
                aiStack_68[0] = *param_1 - uVar6;
                aiStack_50[0] = *param_2 - uVar6;
                if (0 < (int)uVar6) {
                  uVar4 = (ulonglong)uVar6;
                  do {
                    uVar1 = *puVar8;
                    puVar8 = puVar8 + 1;
                    *puStack_b8 = uVar1;
                    puStack_b8 = puStack_b8 + 1;
                    *puStack_88 = *puVar7;
                    puStack_88 = puStack_88 + 1;
                    puVar7 = puVar7 + 1;
                    uVar4 = uVar4 - 1;
                  } while (uVar4 != 0);
                }
                uVar5 = uVar6;
                if ((int)uVar6 < *param_1) {
                  do {
                    uVar1 = *puVar8;
                    uVar5 = uVar5 + 1;
                    puVar8 = puVar8 + 1;
                    *puStack_58 = uVar1;
                    puStack_58 = puStack_58 + 1;
                  } while ((int)uVar5 < *param_1);
                }
                uVar5 = uVar6;
                if ((int)uVar6 < *param_2) {
                  do {
                    uVar1 = *puVar7;
                    uVar5 = uVar5 + 1;
                    puVar7 = puVar7 + 1;
                    *puStack_40 = uVar1;
                    puStack_40 = puStack_40 + 1;
                  } while ((int)uVar5 < *param_2);
                }
                auStack_c8[0] = uVar6;
                auStack_98[0] = uVar6;
                func_0x00018000db28(auStack_c8);
                func_0x00018000db28(auStack_98);
                iVar3 = FUN_180010134(auStack_c8,auStack_98,auStack_38);
                if (iVar3 == 0) {
                  iVar3 = FUN_180010134(aiStack_68,aiStack_50,auStack_80);
                  if (iVar3 == 0) {
                    iVar3 = FUN_180012064(aiStack_68,auStack_c8,auStack_b0);
                    if (iVar3 == 0) {
                      iVar3 = FUN_180012064(aiStack_50,auStack_98,auStack_c8);
                      if (iVar3 == 0) {
                        iVar3 = FUN_180010134(auStack_b0,auStack_c8,auStack_b0);
                        if (iVar3 == 0) {
                          iVar3 = FUN_18000d988(auStack_38,auStack_80,auStack_c8);
                          if (iVar3 == 0) {
                            iVar3 = FUN_180012a44(auStack_b0,auStack_c8,auStack_b0);
                            if (iVar3 == 0) {
                              iVar3 = FUN_18000fcd8(auStack_b0,uVar6);
                              if (iVar3 == 0) {
                                iVar2 = FUN_18000fcd8(auStack_80,iVar2);
                                if (iVar2 == 0) {
                                  iVar2 = FUN_18000d988(auStack_38,auStack_b0,auStack_b0);
                                  if (iVar2 == 0) {
                                    iVar2 = FUN_18000d988(auStack_b0,auStack_80,param_3);
                                    uVar9 = -(uint)(iVar2 != 0) & 0xfffffffe;
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
                FUN_18000db54(auStack_80);
              }
              FUN_18000db54(auStack_38);
            }
            FUN_18000db54(auStack_b0);
          }
          FUN_18000db54(aiStack_50);
        }
        FUN_18000db54(auStack_98);
      }
      FUN_18000db54(aiStack_68);
    }
    FUN_18000db54(auStack_c8);
  }
  return uVar9;
}

