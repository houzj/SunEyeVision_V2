
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001804efa49) overlaps instruction at (ram,0x0001804efa46)
    */
/* WARNING: Type propagation algorithm not settling */

void FUN_1804ef970(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  byte *pbVar1;
  byte bVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  uint uVar9;
  longlong lVar10;
  ulonglong uVar11;
  ulonglong unaff_RBX;
  char **ppcVar12;
  ulonglong unaff_RBP;
  ulonglong uVar13;
  longlong unaff_RSI;
  ulonglong uVar14;
  longlong in_R10;
  longlong in_R11;
  undefined1 auStackX_10 [8];
  char *apcStackX_18 [2];
  
  lVar10 = func_0x000180544aa2();
  LOCK();
  uVar14 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  uVar13 = unaff_RBP & 0x6076;
  uVar11 = *(ulonglong *)(unaff_RBX + 0x13);
  if (uVar13 == 0) {
    pbVar1 = (byte *)(lVar10 + -0x75);
    bVar2 = *pbVar1;
    *pbVar1 = *pbVar1 + 0x12;
    uVar9 = (int)unaff_RBX + *(int *)(unaff_RBX & 0xffffffff) + (uint)(0xed < bVar2);
    *(char *)(ulonglong)uVar9 = *(char *)(ulonglong)uVar9 + (char)uVar9;
    ppcVar12 = (char **)register0x00000020;
  }
  else {
    *(BADSPACEBASE **)(uVar13 + 0x15) = register0x00000020;
    pcRam0000000000000023 = pcRam0000000000000023 + lVar10;
    uVar14 = ~uVar14;
    auVar3._8_8_ = 0;
    auVar3._0_8_ = uVar11;
    auVar6._8_8_ = uVar11;
    auVar6._0_8_ = lVar10;
    uVar11 = SUB168(auVar6 % auVar3,0);
    auVar4._8_8_ = 0;
    auVar4._0_8_ = uVar11;
    auVar7._8_8_ = uVar11;
    auVar7._0_8_ = SUB168(auVar6 / auVar3,0);
    uVar11 = SUB168(auVar7 % auVar4,0);
    if (in_R10 != *(longlong *)(in_R11 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    auVar5._8_8_ = 0;
    auVar5._0_8_ = uVar11;
    auVar8._8_8_ = uVar11;
    auVar8._0_8_ = SUB168(auVar7 / auVar4,0);
    *(undefined1 **)(uVar13 + 0x15) = auStackX_10;
    apcStackX_18[0] = (char *)(SUB168(auVar8 / auVar5,0) * unaff_RSI);
    uVar11 = *(ulonglong *)(unaff_RBX + 0x13);
    pcRam0000000000000023 = pcRam0000000000000023 + (longlong)apcStackX_18[0];
    ppcVar12 = apcStackX_18;
    if (pcRam0000000000000023 == (char *)0x0) {
      *apcStackX_18[0] = *apcStackX_18[0] + (char)apcStackX_18[0];
      if (*apcStackX_18[0] != '\0') {
        *(undefined1 **)(uVar13 + 0x15) = auStackX_10;
        pcRam0000000000000023 = pcRam0000000000000023 + (longlong)apcStackX_18[0];
                    /* WARNING: Bad instruction - Truncating control flow here */
        halt_baddata();
      }
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
  }
                    /* WARNING: Call to offcut address within same function */
  *(undefined **)((longlong)ppcVar12 + -8) = &UNK_1804efa38;
  func_0x0001804ef9b8(0x12,uVar11,uVar14);
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

