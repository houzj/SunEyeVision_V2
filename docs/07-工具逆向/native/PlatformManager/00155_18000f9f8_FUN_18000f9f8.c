
uint FUN_18000f9f8(int *param_1,undefined8 param_2)

{
  undefined4 uVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  uint uVar5;
  uint uVar6;
  undefined4 *puVar7;
  undefined1 auStack_a8 [24];
  uint auStack_90 [4];
  undefined4 *puStack_80;
  undefined1 auStack_78 [24];
  int aiStack_60 [4];
  undefined4 *puStack_50;
  undefined1 auStack_48 [24];
  undefined1 auStack_30 [24];
  
  uVar6 = *param_1 >> 1;
  uVar5 = 0xfffffffe;
  iVar2 = FUN_18000f260(auStack_90,uVar6);
  if (iVar2 == 0) {
    iVar2 = FUN_18000f260(aiStack_60,*param_1 - uVar6);
    if (iVar2 == 0) {
      iVar2 = FUN_18000f260(auStack_a8,*param_1 * 2);
      if (iVar2 == 0) {
        iVar2 = FUN_18000f260(auStack_30,*param_1 * 2);
        if (iVar2 == 0) {
          iVar2 = FUN_18000f260(auStack_48,uVar6 * 2);
          if (iVar2 == 0) {
            iVar2 = FUN_18000f260(auStack_78,(*param_1 - uVar6) * 2);
            if (iVar2 == 0) {
              puVar7 = *(undefined4 **)(param_1 + 4);
              if (0 < (int)uVar6) {
                uVar4 = (ulonglong)uVar6;
                do {
                  uVar1 = *puVar7;
                  puVar7 = puVar7 + 1;
                  *puStack_80 = uVar1;
                  puStack_80 = puStack_80 + 1;
                  uVar4 = uVar4 - 1;
                } while (uVar4 != 0);
              }
              uVar3 = uVar6;
              if ((int)uVar6 < *param_1) {
                do {
                  uVar1 = *puVar7;
                  uVar3 = uVar3 + 1;
                  puVar7 = puVar7 + 1;
                  *puStack_50 = uVar1;
                  puStack_50 = puStack_50 + 1;
                } while ((int)uVar3 < *param_1);
              }
              aiStack_60[0] = *param_1 - uVar6;
              auStack_90[0] = uVar6;
              func_0x00018000db28(auStack_90);
              iVar2 = FUN_180010f04(auStack_90,auStack_48);
              if (iVar2 == 0) {
                iVar2 = FUN_180010f04(aiStack_60,auStack_78);
                if (iVar2 == 0) {
                  iVar2 = FUN_180012064(aiStack_60,auStack_90,auStack_a8);
                  if (iVar2 == 0) {
                    iVar2 = FUN_180010f04(auStack_a8,auStack_a8);
                    if (iVar2 == 0) {
                      iVar2 = FUN_180012064(auStack_48,auStack_78,auStack_30);
                      if (iVar2 == 0) {
                        iVar2 = FUN_180012a44(auStack_a8,auStack_30,auStack_a8);
                        if (iVar2 == 0) {
                          iVar2 = FUN_18000fcd8(auStack_a8,uVar6);
                          if (iVar2 == 0) {
                            iVar2 = FUN_18000fcd8(auStack_78,uVar6 * 2);
                            if (iVar2 == 0) {
                              iVar2 = FUN_18000d988(auStack_48,auStack_a8,auStack_a8);
                              if (iVar2 == 0) {
                                iVar2 = FUN_18000d988(auStack_a8,auStack_78,param_2);
                                uVar5 = -(uint)(iVar2 != 0) & 0xfffffffe;
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
              FUN_18000db54(auStack_78);
            }
            FUN_18000db54(auStack_48);
          }
          FUN_18000db54(auStack_30);
        }
        FUN_18000db54(auStack_a8);
      }
      FUN_18000db54(aiStack_60);
    }
    FUN_18000db54(auStack_90);
  }
  return uVar5;
}

