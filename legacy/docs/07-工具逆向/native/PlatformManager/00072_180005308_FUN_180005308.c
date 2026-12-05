
undefined8 FUN_180005308(int *param_1,undefined8 param_2,undefined1 *param_3,uint *param_4)

{
  undefined1 uVar1;
  uint uVar2;
  undefined8 uVar3;
  ulonglong uVar4;
  byte bVar5;
  int iVar6;
  ulonglong uVar7;
  uint *puVar8;
  uint uVar9;
  undefined1 *puVar10;
  byte bVar11;
  uint uVar12;
  ulonglong uVar13;
  uint uVar14;
  uint uVar15;
  int *piVar16;
  uint auStack_48 [4];
  
  uVar3 = FUN_18000681c(param_1,param_2,auStack_48);
  if ((int)uVar3 == 0) {
    if (*param_4 < auStack_48[0]) {
      *param_4 = auStack_48[0];
      uVar3 = 6;
    }
    else {
      uVar9 = 0;
      uVar15 = 1;
      iVar6 = param_1[1] + *param_1 * 0x28;
      uVar14 = (uint)param_2;
      if (1 < uVar14) {
        piVar16 = param_1 + 2;
        do {
          uVar2 = func_0x00018000680c(iVar6);
          uVar9 = uVar9 + (uint)(iVar6 == 0) + (uint)(uVar2 != (uVar2 / 7) * 7) + uVar2 / 7;
          if (uVar15 < uVar14 - 1) {
            iVar6 = *piVar16;
          }
          uVar15 = uVar15 + 1;
          piVar16 = piVar16 + 1;
        } while (uVar15 < uVar14);
      }
      *param_3 = 6;
      auStack_48[0] = 1;
      uVar4 = 1;
      if (0x7f < uVar9) {
        if (uVar9 < 0x100) {
          param_3[1] = 0x81;
        }
        else {
          if (0xffff < uVar9) {
            return 0x10;
          }
          param_3[1] = 0x82;
          auStack_48[0] = 2;
          param_3[2] = (char)(uVar9 >> 8);
        }
        auStack_48[0] = auStack_48[0] + 1;
        uVar4 = (ulonglong)auStack_48[0];
      }
      param_3[uVar4] = (char)uVar9;
      auStack_48[0] = auStack_48[0] + 1;
      uVar4 = (ulonglong)auStack_48[0];
      uVar15 = 1;
      uVar9 = param_1[1] + *param_1 * 0x28;
      if (1 < uVar14) {
        puVar8 = (uint *)(param_1 + 2);
        do {
          uVar7 = (ulonglong)uVar9;
          if (uVar9 == 0) {
            param_3[uVar4] = 0;
            uVar4 = (ulonglong)(auStack_48[0] + 1);
            uVar2 = auStack_48[0] + 1;
          }
          else {
            uVar12 = (uint)uVar4;
            uVar13 = (ulonglong)(int)uVar12;
            bVar11 = 0;
            uVar2 = auStack_48[0];
            do {
              auStack_48[0] = uVar2;
              bVar5 = (byte)uVar7;
              uVar7 = uVar7 >> 7;
              bVar5 = bVar5 & 0x7f | bVar11;
              bVar11 = 0x80;
              param_3[uVar4] = bVar5;
              uVar2 = auStack_48[0] + 1;
              uVar4 = (ulonglong)uVar2;
            } while ((int)uVar7 != 0);
            if (uVar12 < auStack_48[0]) {
              puVar10 = param_3 + uVar13;
              do {
                uVar1 = *puVar10;
                uVar12 = (int)uVar13 + 1;
                uVar13 = (ulonglong)uVar12;
                *puVar10 = param_3[auStack_48[0]];
                param_3[auStack_48[0]] = uVar1;
                auStack_48[0] = auStack_48[0] - 1;
                puVar10 = puVar10 + 1;
              } while (uVar12 < auStack_48[0]);
            }
          }
          auStack_48[0] = uVar2;
          if (uVar15 < uVar14 - 1) {
            uVar9 = *puVar8;
          }
          uVar15 = uVar15 + 1;
          puVar8 = puVar8 + 1;
        } while (uVar15 < uVar14);
      }
      *param_4 = (uint)uVar4;
      uVar3 = 0;
    }
  }
  return uVar3;
}

