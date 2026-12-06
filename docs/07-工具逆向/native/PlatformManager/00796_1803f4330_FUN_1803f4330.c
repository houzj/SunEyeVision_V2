
/* WARNING: Instruction at (ram,0x0001803f44a5) overlaps instruction at (ram,0x0001803f44a1)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x0001803f4437: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001803f443c) */
/* WARNING: Removing unreachable block (ram,0x0001803f44a4) */
/* WARNING: Removing unreachable block (ram,0x0001803f44a1) */
/* WARNING: Removing unreachable block (ram,0x0001803f44e7) */
/* WARNING: Removing unreachable block (ram,0x0001803f44ec) */
/* WARNING: Removing unreachable block (ram,0x0001803f44a5) */
/* WARNING: Removing unreachable block (ram,0x0001803f44d0) */

void FUN_1803f4330(longlong param_1,ulonglong param_2,undefined8 param_3)

{
  byte *pbVar1;
  byte bVar2;
  undefined8 uVar3;
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined1 auVar7 [16];
  undefined1 auVar8 [16];
  undefined8 uVar9;
  uint uVar10;
  char *pcVar11;
  int *piVar12;
  ulonglong uVar13;
  int iVar14;
  uint *unaff_RBX;
  ulonglong *puVar15;
  ulonglong *puVar16;
  longlong unaff_RBP;
  ulonglong uVar17;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  undefined8 unaff_R12;
  longlong unaff_R13;
  undefined8 unaff_R15;
  bool bVar18;
  ulonglong auStackX_8 [4];
  
  uVar17 = unaff_RBP + 0x53;
  do {
    uVar17 = uVar17 - 0x53;
    *(undefined **)((longlong)register0x00000020 + -8) = &UNK_1803f433f;
    pcVar11 = (char *)func_0x00018046abbd();
    param_1 = param_1 + -1;
    bVar18 = param_1 == 0;
    while (!bVar18) {
      unaff_RDI = -unaff_RDI;
      bVar18 = unaff_RDI == 0;
      puVar15 = (ulonglong *)((longlong)register0x00000020 + 0x10);
      auVar4._8_8_ = 0;
      auVar4._0_8_ = param_2;
      auVar5._8_8_ = param_2;
      auVar5._0_8_ = pcVar11;
      auVar8._8_8_ = SUB168(auVar5 % auVar4,0);
      auVar8._0_8_ = SUB168(auVar5 / auVar4,0);
      while( true ) {
        param_2 = auVar8._8_8_;
        uVar13 = auVar8._0_8_;
        register0x00000020 = (BADSPACEBASE *)(puVar15 + 1);
        if (!bVar18) break;
        *puVar15 = uVar13;
        *puVar15 = uVar13;
        if (bVar18) {
                    /* WARNING: Bad instruction - Truncating control flow here */
          halt_baddata();
        }
        unaff_R13 = unaff_R13 + 0x449e;
        puVar15[-1] = unaff_R13;
        lRam0000000000003623 = lRam0000000000003623 + uVar13;
        param_1 = 0x3611;
        uVar9 = puVar15[1];
        uVar3 = *(undefined8 *)((longlong)unaff_RBX + 0x13);
        puVar15[1] = unaff_R15;
                    /* WARNING: Call to offcut address within same function */
        *puVar15 = (ulonglong)&UNK_1803f4425;
        uVar13 = func_0x0001803f43e5(0x3611,uVar3,param_3,uVar9);
        auVar6._8_8_ = 0;
        auVar6._0_8_ = uVar13;
        auVar7._8_8_ = 0;
        auVar7._0_8_ = unaff_RSI;
        auVar8 = auVar6 * auVar7;
        *puVar15 = unaff_R12;
        if ((uVar17 & 0x43d6) != 0) {
                    /* WARNING: Could not recover jumptable at 0x0001803f42f3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
          (*(code *)(ulonglong)*unaff_RBX)();
          return;
        }
        puVar16 = puVar15 + -1;
        puVar15 = puVar15 + -1;
        *puVar16 = (ulonglong)&UNK_1803f443c;
        uVar17 = 0;
        bVar18 = true;
      }
      *(undefined4 *)(param_2 + 0x41) = *(undefined4 *)(param_2 + 0x41);
      pbVar1 = (byte *)(uVar13 - 0x75);
      bVar2 = *pbVar1;
      *pbVar1 = *pbVar1 + (byte)param_1;
      iVar14 = (int)unaff_RBX;
      piVar12 = (int *)((ulonglong)unaff_RBX & 0xffffffff);
      unaff_RBX = (uint *)(uVar13 & 0xffffffff);
      uVar10 = iVar14 + *piVar12 + (uint)CARRY1(bVar2,(byte)param_1);
      pcVar11 = (char *)(ulonglong)uVar10;
      *pcVar11 = *pcVar11 + (char)uVar10;
      bVar18 = *pcVar11 == '\0';
    }
    pcVar11[param_1 * 2 + -0x62ac3a7d] = pcVar11[param_1 * 2 + -0x62ac3a7d] + (char)unaff_RBX;
  } while( true );
}

