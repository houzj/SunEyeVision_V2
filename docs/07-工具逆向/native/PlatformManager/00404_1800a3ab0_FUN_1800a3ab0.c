
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001800a3cd8) overlaps instruction at (ram,0x0001800a3cd5)
    */
/* WARNING: Removing unreachable block (ram,0x0001800a391e) */
/* WARNING: Removing unreachable block (ram,0x0001800a20f0) */
/* WARNING: Removing unreachable block (ram,0x0001800a2e6b) */
/* WARNING: Removing unreachable block (ram,0x0001800a0ad1) */
/* WARNING: Removing unreachable block (ram,0x0001800a0afc) */
/* WARNING: Removing unreachable block (ram,0x0001800a0b13) */

void FUN_1800a3ab0(char *param_1,undefined8 param_2,ulonglong param_3)

{
  byte *pbVar1;
  byte bVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  char cVar6;
  uint uVar7;
  ulonglong uVar8;
  longlong lVar9;
  ulonglong uVar11;
  longlong unaff_RBX;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  longlong in_R10;
  uint7 in_register_00000099;
  char *pcVar10;
  
  uVar8 = func_0x0001800bbe0b();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar8;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  if (in_R10 != *(longlong *)((ulonglong)in_register_00000099 * 0x100 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  uVar8 = unaff_RBP & 0x17b6;
  *(undefined1 **)(uVar8 + 0x15) = &stack0xffffffffffffffe8;
  if (uVar8 != 0) {
    auVar3._8_8_ = 0;
    auVar3._0_8_ = SUB168(auVar4 * auVar5,8);
    auVar3 = (auVar4 * auVar5) / auVar3;
    lVar9 = auVar3._0_8_;
    *(undefined1 **)(uVar8 + 0x15) = &stack0xffffffffffffffe8;
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar9;
    uVar7 = auVar3._0_4_ | *(uint *)(lVar9 + -0x376a74b8);
    cVar6 = (char)uVar7 + *(char *)(ulonglong)uVar7;
    pcVar10 = (char *)(ulonglong)CONCAT31((int3)(uVar7 >> 8),cVar6);
    pbVar1 = (byte *)(unaff_RBX + -0x7e + (longlong)param_1 * 4);
    bVar2 = *pbVar1;
    *pbVar1 = *pbVar1 + (byte)param_1;
    *param_1 = (*param_1 - cVar6) - CARRY1(bVar2,(byte)param_1);
    *pcVar10 = *pcVar10 + cVar6;
    *(int *)(uVar8 + 0x300) = *(int *)(uVar8 + 0x2e4) + 5;
    *(ulonglong *)(*(longlong *)(uVar8 + 0x4b0) + -0x6245) = ~param_3 - 0x7a8b;
    do {
      uVar11 = (ulonglong)*(uint *)(uVar8 + 0x300);
      *(ulonglong *)(uVar8 + 0x2e8) = uVar11;
      *(uint *)(uVar8 + 0x2e4) = *(uint *)(uVar8 + 0x300);
      *(ulonglong *)(uVar8 + 0x2d8) = uVar11 - 0x31;
    } while (0x30 < uVar11 && uVar11 - 0x31 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800a3c34. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1800a5df4 + *(int *)(&UNK_1800a5df4 + *(longlong *)(uVar8 + 0x2e8) * 4)))
              (*(longlong *)(uVar8 + 0x2e8),
               &UNK_1800a5df4 + *(int *)(&UNK_1800a5df4 + *(longlong *)(uVar8 + 0x2e8) * 4));
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

