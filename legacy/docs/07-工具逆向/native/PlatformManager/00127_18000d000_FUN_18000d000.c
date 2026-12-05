
ulonglong FUN_18000d000(longlong param_1,int *param_2,longlong param_3)

{
  undefined4 uVar1;
  uint uVar2;
  int iVar3;
  ulonglong uVar4;
  int *piVar5;
  int *piVar6;
  int *piVar7;
  bool bVar8;
  int aiStack_98 [2];
  int iStack_90;
  byte *pbStack_88;
  int aiStack_80 [4];
  byte *pbStack_70;
  int aiStack_68 [4];
  byte *pbStack_58;
  int aiStack_50 [4];
  byte *pbStack_40;
  undefined1 auStack_38 [24];
  undefined1 auStack_20 [24];
  
  if ((0 < *param_2) && ((**(byte **)(param_2 + 4) & 1) == 0)) {
    return 0xfffffffd;
  }
  uVar4 = FUN_18000f1e8(auStack_38,auStack_20,aiStack_80,aiStack_68,aiStack_50,aiStack_98,0);
  if ((int)uVar4 != 0) {
    return uVar4;
  }
  uVar2 = FUN_18000dce4(param_2,auStack_38);
  uVar4 = (ulonglong)uVar2;
  if (uVar2 == 0) {
    uVar2 = FUN_18000fd60(param_1,param_2,auStack_20);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      uVar2 = FUN_18000dce4(auStack_38,aiStack_80);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 == 0) {
        uVar2 = FUN_18000dce4(auStack_20,aiStack_68);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 == 0) {
          FUN_180010e6c(aiStack_98,1);
          do {
            bVar8 = aiStack_80[0] == 0;
            while ((bVar8 || aiStack_80[0] < 0 || ((*pbStack_70 & 1) != 0))) {
              while ((0 < aiStack_68[0] && ((*pbStack_58 & 1) == 0))) {
                uVar2 = FUN_18000e264(aiStack_68,aiStack_68);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x00018000d26a;
                if ((0 < aiStack_98[0]) && ((*pbStack_88 & 1) != 0)) {
                  uVar2 = FUN_180010fc4(aiStack_98,auStack_38,aiStack_98);
                  uVar4 = (ulonglong)uVar2;
                  if (uVar2 != 0) goto code_r0x00018000d26a;
                }
                uVar2 = FUN_18000e264(aiStack_98,aiStack_98);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x00018000d26a;
              }
              iVar3 = func_0x00018000dbdc(aiStack_80,aiStack_68);
              if (iVar3 == -1) {
                uVar2 = FUN_180010fc4(aiStack_68,aiStack_80,aiStack_68);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x00018000d26a;
                piVar7 = aiStack_98;
                piVar6 = aiStack_50;
                piVar5 = aiStack_98;
              }
              else {
                uVar2 = FUN_180010fc4(aiStack_80,aiStack_68,aiStack_80);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x00018000d26a;
                piVar7 = aiStack_50;
                piVar6 = aiStack_98;
                piVar5 = aiStack_50;
              }
              uVar2 = FUN_180010fc4(piVar5,piVar6,piVar7);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 != 0) goto code_r0x00018000d26a;
              bVar8 = false;
              if (aiStack_80[0] == 0) {
                iVar3 = func_0x00018000dc08(aiStack_68,1);
                if (iVar3 != 0) {
                  uVar4 = 0xfffffffd;
                  goto code_r0x00018000d26a;
                }
                uVar1 = *(undefined4 *)(param_1 + 8);
                goto code_r0x00018000d251;
              }
            }
            uVar2 = FUN_18000e264(aiStack_80,aiStack_80);
            uVar4 = (ulonglong)uVar2;
            if (uVar2 != 0) break;
            if ((0 < aiStack_50[0]) && ((*pbStack_40 & 1) != 0)) {
              uVar2 = FUN_180010fc4(aiStack_50,auStack_38,aiStack_50);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 != 0) break;
            }
            uVar2 = FUN_18000e264(aiStack_50,aiStack_50);
            uVar4 = (ulonglong)uVar2;
          } while (uVar2 == 0);
        }
      }
    }
  }
  goto code_r0x00018000d26a;
  while( true ) {
    uVar2 = FUN_18000d988(aiStack_98,param_2,aiStack_98);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 != 0) break;
code_r0x00018000d251:
    if (iStack_90 != 1) {
      func_0x00018000e82c(aiStack_98,param_3);
      *(undefined4 *)(param_3 + 8) = uVar1;
      uVar4 = 0;
      break;
    }
  }
code_r0x00018000d26a:
  FUN_18000dba0(auStack_38,auStack_20,aiStack_80,aiStack_68,aiStack_50,aiStack_98,0);
  return uVar4;
}

