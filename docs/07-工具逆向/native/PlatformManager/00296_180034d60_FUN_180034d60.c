
/* WARNING: Instruction at (ram,0x000180034e3e) overlaps instruction at (ram,0x000180034e3b)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180034da5) */
/* WARNING: Removing unreachable block (ram,0x000180034d56) */

void FUN_180034d60(longlong param_1)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined8 uVar9;
  char *pcVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  ulonglong uVar14;
  ulonglong unaff_R12;
  longlong unaff_R13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  bool bVar15;
  
  func_0x00018005fcb4();
  uVar13 = *(ulonglong *)(unaff_R15 + 0x1f);
  uVar9 = func_0x000180034efe();
  uVar11 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  auVar1._8_8_ = 0;
  auVar1._0_8_ = uVar11;
  auVar5._8_8_ = uVar11;
  auVar5._0_8_ = uVar9;
  uVar12 = SUB168(auVar5 % auVar1,0);
  uVar14 = unaff_RBP & 0x5e56;
  uVar9 = func_0x000180034c32();
  uVar11 = param_1 - 1;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar12;
  auVar6._8_8_ = uVar12;
  auVar6._0_8_ = uVar9;
  uVar12 = SUB168(auVar6 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar12;
  auVar7._8_8_ = uVar12;
  auVar7._0_8_ = SUB168(auVar6 / auVar2,0);
  pcVar10 = SUB168(auVar7 / auVar3,0);
  uVar12 = SUB168(auVar7 % auVar3,0);
  bVar15 = true;
  if ((unaff_R14 ^ uVar13) != *(ulonglong *)(unaff_R15 + 0x1f)) {
    uVar11 = 0x2391;
    bVar15 = (*(ulonglong *)(unaff_R13 + 0xfb37) & unaff_R12) == 0;
    auVar4._8_8_ = 0;
    auVar4._0_8_ = uVar12;
    auVar8._8_8_ = uVar12;
    auVar8._0_8_ = pcVar10;
    pcVar10 = SUB168(auVar8 / auVar4,0);
  }
  if (bVar15) {
    uVar12 = CONCAT71((int7)((ulonglong)pcVar10 >> 8),(char)pcVar10 + *pcVar10);
    *(char *)(uVar11 + 0x48c889c1) = *(char *)(uVar11 + 0x48c889c1) + (char)uVar11;
    uVar13 = uVar11 & 0xffffffff;
    while( true ) {
      *(ulonglong *)(uVar14 + 0x1f8) = uVar11;
      *(int *)(uVar14 + 500) = (int)uVar12;
      *(ulonglong *)(uVar14 + 0x1e8) = uVar13 - 0x26;
      if (uVar13 < 0x26 || uVar13 - 0x26 == 0) break;
      uVar12 = (ulonglong)*(uint *)(uVar14 + 0x210);
      uVar11 = uVar12;
      uVar13 = uVar12;
    }
                    /* WARNING: Could not recover jumptable at 0x000180034e7e. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_180036838 + *(int *)(&UNK_180036838 + *(longlong *)(uVar14 + 0x1f8) * 4)))
              (*(longlong *)(uVar14 + 0x1f8),
               &UNK_180036838 + *(int *)(&UNK_180036838 + *(longlong *)(uVar14 + 0x1f8) * 4));
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

