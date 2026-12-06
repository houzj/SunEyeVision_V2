
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063ab00(ulonglong param_1,undefined8 param_2,undefined8 param_3,int *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  uint uVar9;
  int iVar10;
  int iVar11;
  longlong lVar12;
  longlong lVar13;
  int iVar14;
  ulonglong uVar15;
  int iVar16;
  double dVar17;
  longlong lStack_38;
  int iStack_30;
  undefined4 uStack_2c;
  longlong lStack_28;
  int iStack_20;
  
  uVar15 = param_1 & 0xfffffffffffff;
  uVar9 = (uint)(param_1 >> 0x34) & 0x7ff;
  if (uVar9 == 0) {
    iVar16 = -0x432;
  }
  else {
    uVar15 = uVar15 + 0x10000000000000;
    iVar16 = uVar9 - 0x433;
  }
  iVar10 = iVar16 + -1;
  iVar14 = iVar10;
  for (uVar1 = uVar15 * 2 + 1; (uVar1 & 0x20000000000000) == 0; uVar1 = uVar1 * 2) {
    iVar14 = iVar14 + -1;
  }
  if (uVar15 == 0x10000000000000) {
    lStack_38 = 0x3fffffffffffff;
    iVar10 = iVar16 + -2;
  }
  else {
    lStack_38 = uVar15 * 2 + -1;
  }
  dVar17 = (double)(-0x3d - (iVar14 + -10)) * _UNK_1807ee838 + _UNK_1807ee848;
  iVar11 = (int)dVar17;
  if (0.0 < dVar17 - (double)iVar11) {
    iVar11 = iVar11 + 1;
  }
  uVar9 = (iVar11 >> 3) + 1;
  *param_4 = uVar9 * -8 + 0x15c;
  uVar2 = *(ulonglong *)(&UNK_1807d45f0 + (ulonglong)uVar9 * 8);
  lVar12 = 0x3f;
  if (uVar15 != 0) {
    for (; uVar15 >> lVar12 == 0; lVar12 = lVar12 + -1) {
    }
  }
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar2;
  auVar6._8_8_ = 0;
  auVar6._0_8_ = uVar15 << (0x3fU - (char)lVar12 & 0x3f);
  lStack_28 = SUB168(auVar3 * auVar6,8);
  if ((SUB168(auVar3 * auVar6,0) & 0x8000000000000000) != 0) {
    lStack_28 = lStack_28 + 1;
  }
  iStack_20 = (int)*(short *)(&UNK_1807d4510 + (ulonglong)uVar9 * 2) + (int)lVar12 + 1 + iVar16;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar2;
  auVar7._8_8_ = 0;
  auVar7._0_8_ = uVar1 << 10;
  lVar12 = SUB168(auVar4 * auVar7,8);
  if ((SUB168(auVar4 * auVar7,0) & 0x8000000000000000) != 0) {
    lVar12 = lVar12 + 1;
  }
  auVar5._8_8_ = 0;
  auVar5._0_8_ = uVar2;
  auVar8._8_8_ = 0;
  auVar8._0_8_ = lStack_38 << ((char)iVar10 - (char)(iVar14 + -10) & 0x3fU);
  lVar13 = SUB168(auVar5 * auVar8,8);
  _iStack_30 = CONCAT44(uStack_2c,
                        iVar14 + 0x36 + (int)*(short *)(&UNK_1807d4510 + (ulonglong)uVar9 * 2));
  if ((SUB168(auVar5 * auVar8,0) & 0x8000000000000000) != 0) {
    lVar13 = lVar13 + 1;
  }
  lStack_38 = lVar12 + -1;
  FUN_18063a780(&lStack_28,&lStack_38,(lStack_38 - lVar13) + -1,param_2,param_3,param_4);
  return;
}

