
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180150dec(longlong param_1,undefined4 *param_2)

{
  ushort uVar1;
  int iVar2;
  undefined4 uVar3;
  ulonglong uVar4;
  byte bVar5;
  byte bVar6;
  byte bVar7;
  byte bVar8;
  byte bVar9;
  byte bVar10;
  short *psVar11;
  byte bVar12;
  byte bVar13;
  byte bVar14;
  byte bVar15;
  undefined1 auStack_68 [32];
  undefined1 auStack_48 [8];
  ushort uStack_40;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uVar4 = (ulonglong)*(byte *)(param_1 + 0xe7);
  bVar6 = 0xff;
  psVar11 = (short *)(param_1 + 0xe8);
  bVar5 = 0xff;
  bVar13 = 7;
  bVar12 = 0;
  bVar10 = bVar12;
  bVar9 = bVar12;
  bVar8 = bVar5;
  bVar15 = bVar12;
  bVar14 = bVar5;
  bVar7 = bVar13;
  if (*(byte *)(param_1 + 0xe7) != 0) {
    do {
      bVar10 = bVar12;
      bVar9 = bVar12;
      bVar15 = bVar12;
      bVar7 = bVar13;
      if (((((*psVar11 != 0) &&
            (bVar10 = bVar5, bVar9 = 1, bVar15 = bVar14, bVar7 = bVar6, *psVar11 != 1)) &&
           (bVar9 = bVar12, bVar15 = bVar12, *psVar11 != 2)) &&
          ((bVar9 = bVar8, bVar15 = 1, *psVar11 != 5 &&
           (bVar9 = bVar12, bVar15 = bVar14, *psVar11 != 0x15)))) &&
         ((*psVar11 != 0x16 && (bVar9 = bVar8, bVar15 = bVar12, *psVar11 != 0x19)))) {
        if ((ushort)(*psVar11 - 0x1eU) < 8) {
          bVar15 = bVar14;
          bVar7 = (char)*psVar11 - 0x1e;
        }
        else {
          bVar9 = bVar12;
          bVar15 = bVar14;
          bVar7 = bVar13;
          if (*psVar11 != 0x27) {
            if ((ushort)(*psVar11 - 0x28U) < 8) {
              bVar10 = (char)*psVar11 - 0x28;
              bVar9 = bVar8;
              bVar7 = bVar6;
            }
            else {
              bVar10 = bVar12;
              bVar9 = bVar8;
              bVar15 = bVar12;
              bVar7 = bVar6;
              if (*psVar11 != 0x31) {
                if ((ushort)(*psVar11 - 0x5aU) < 8) {
                  bVar10 = bVar5;
                  bVar9 = 1;
                  bVar15 = bVar14;
                  bVar7 = (char)*psVar11 + 0xa6;
                }
                else {
                  bVar10 = bVar5;
                  bVar15 = bVar14;
                  if ((ushort)(*psVar11 - 100U) < 8) {
                    bVar10 = (char)*psVar11 + 0x9c;
                    bVar15 = 1;
                  }
                }
              }
            }
          }
        }
      }
      bVar6 = bVar7;
      bVar5 = bVar10;
      psVar11 = psVar11 + 1;
      uVar4 = uVar4 - 1;
      bVar10 = bVar5;
      bVar8 = bVar9;
      bVar14 = bVar15;
      bVar7 = bVar6;
    } while (uVar4 != 0);
  }
  if (((bVar7 != 0xff) || (bVar10 != 0xff)) || ((bVar9 != 0xff || (bVar15 != 0xff)))) {
    iVar2 = GetConsoleScreenBufferInfo(*(undefined8 *)(param_1 + 0xd8),auStack_48);
    if (iVar2 != 0) {
      if (bVar7 != 0xff) {
        uStack_40 = uStack_40 & 0xfff8;
        if ((bVar7 & 1) != 0) {
          uStack_40 = uStack_40 | 4;
        }
        if ((bVar7 & 2) != 0) {
          uStack_40 = uStack_40 | 2;
        }
        if ((bVar7 & 4) != 0) {
          uStack_40 = uStack_40 | 1;
        }
      }
      if (bVar9 != 0xff) {
        if (bVar9 == 0) {
          uStack_40 = uStack_40 & 0xfff7;
        }
        else {
          uStack_40 = uStack_40 | 8;
        }
      }
      if (bVar10 != 0xff) {
        uVar1 = uStack_40 & 0xff8f;
        if ((bVar10 & 1) != 0) {
          uVar1 = uStack_40 & 0xff8f | 0x40;
        }
        uStack_40 = uVar1;
        if ((bVar10 & 2) != 0) {
          uStack_40 = uStack_40 | 0x20;
        }
        if ((bVar10 & 4) != 0) {
          uStack_40 = uStack_40 | 0x10;
        }
      }
      if (bVar15 != 0xff) {
        if (bVar15 == 0) {
          uStack_40 = uStack_40 & 0xff7f;
        }
        else {
          uStack_40 = uStack_40 | 0x80;
        }
      }
      iVar2 = SetConsoleTextAttribute(*(undefined8 *)(param_1 + 0xd8));
      if (iVar2 != 0) goto code_r0x000180151058;
    }
    uVar3 = GetLastError();
    *param_2 = uVar3;
  }
code_r0x000180151058:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_68);
  return;
}

