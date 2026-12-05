
undefined8 FUN_180006478(ushort *param_1,uint param_2,undefined1 *param_3,uint *param_4)

{
  undefined1 uVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 uVar4;
  uint uVar5;
  ushort *puVar6;
  ulonglong uVar7;
  byte *pbVar8;
  byte *pbVar9;
  uint uVar10;
  
  uVar5 = 0;
  uVar10 = 0;
  uVar7 = (ulonglong)param_2;
  puVar6 = param_1;
  if (param_2 == 0) {
code_r0x000180006504:
    uVar10 = uVar5 + 2;
code_r0x000180006507:
    if (*param_4 < uVar10) {
      *param_4 = uVar5;
      return 6;
    }
    *param_3 = 0xc;
    uVar4 = (undefined1)uVar5;
    if (uVar5 < 0x80) {
      param_3[1] = uVar4;
      uVar5 = 2;
    }
    else if (uVar5 < 0x100) {
      param_3[1] = 0x81;
      param_3[2] = uVar4;
      uVar5 = 3;
    }
    else {
      uVar1 = (undefined1)(uVar5 >> 8);
      if (uVar5 < 0x10000) {
        param_3[1] = 0x82;
        param_3[2] = uVar1;
        param_3[3] = uVar4;
        uVar5 = 4;
      }
      else {
        if (0xffffff < uVar5) goto code_r0x0001800065e3;
        param_3[1] = 0x83;
        param_3[2] = (char)(uVar5 >> 0x10);
        param_3[3] = uVar1;
        param_3[4] = uVar4;
        uVar5 = 5;
      }
    }
    if (param_2 != 0) {
      pbVar8 = param_3 + (int)uVar5;
      do {
        iVar2 = func_0x000180006c5c(*param_1);
        if (iVar2 == 1) {
          uVar5 = uVar5 + 1;
          *pbVar8 = (byte)*param_1;
          pbVar9 = pbVar8 + 1;
        }
        else {
          pbVar9 = pbVar8;
          if (iVar2 == 2) {
            uVar5 = uVar5 + 2;
            *pbVar8 = (byte)(*param_1 >> 6) & 0x1f | 0xc0;
            pbVar9 = pbVar8 + 2;
            pbVar8[1] = (byte)*param_1 & 0x3f | 0x80;
          }
        }
        param_1 = param_1 + 1;
        uVar7 = uVar7 - 1;
        pbVar8 = pbVar9;
      } while (uVar7 != 0);
    }
    *param_4 = uVar5;
    uVar3 = 0;
  }
  else {
    do {
      if (0x1ffff < *puVar6) goto code_r0x0001800065e3;
      iVar2 = func_0x000180006c5c(*puVar6);
      uVar10 = uVar10 + 1;
      uVar5 = uVar5 + iVar2;
      puVar6 = puVar6 + 1;
    } while (uVar10 < param_2);
    if (uVar5 < 0x80) goto code_r0x000180006504;
    if (uVar5 < 0x100) {
      uVar10 = uVar5 + 3;
      goto code_r0x000180006507;
    }
    if (uVar5 < 0x10000) {
      uVar10 = uVar5 + 4;
      goto code_r0x000180006507;
    }
    if (uVar5 < 0x1000000) {
      uVar10 = uVar5 + 5;
      goto code_r0x000180006507;
    }
code_r0x0001800065e3:
    uVar3 = 0x10;
  }
  return uVar3;
}

