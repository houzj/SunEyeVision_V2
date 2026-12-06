
/* WARNING: Instruction at (ram,0x0001803d41f5) overlaps instruction at (ram,0x0001803d41f1)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x0001803d42bb) */
/* WARNING: Removing unreachable block (ram,0x0001803d4119) */

void FUN_1803d4100(undefined8 param_1,ulonglong param_2,ulonglong param_3,longlong param_4)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined8 uVar6;
  longlong lVar7;
  int *piVar8;
  longlong lVar9;
  int *piVar10;
  int *piVar11;
  longlong unaff_RBX;
  undefined1 *puVar12;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  undefined8 unaff_R12;
  longlong unaff_R13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined1 in_ZF;
  bool bVar13;
  ulonglong auStack_30 [5];
  
  uVar6 = func_0x0001803e26f0();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar4._8_8_ = param_2;
  auVar4._0_8_ = uVar6;
  if ((bool)in_ZF) {
    **(undefined4 **)(unaff_RBP + 0x120) = (int)param_3;
    *(int *)(unaff_RBP + 0x170) = *(int *)(unaff_RBP + 0x14c) + SUB164(auVar4 / auVar2,0) + -0xd;
    goto code_r0x0001803d41f5;
  }
  LOCK();
  uVar1 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = ~param_3;
  UNLOCK();
  LOCK();
  *(ulonglong *)(param_4 + 0x19) = uVar1;
  UNLOCK();
  lVar7 = func_0x0001803d3ff4();
  uVar1 = *(ulonglong *)(unaff_R15 + 0x1f);
  lVar9 = 0x40f2;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar5._8_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar5._0_8_ = lVar7 * unaff_RSI;
  lVar7 = SUB168(auVar5 / auVar3,0);
  lRam0000000000004103 = lRam0000000000004103 + lVar7;
  piVar8 = (int *)(lVar7 * unaff_RSI);
  puVar12 = &stack0xfffffffffffffff8;
  if (unaff_R13 != -0x425c) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  while( true ) {
    *(ulonglong *)(puVar12 + -8) = unaff_R14 ^ uVar1;
    *(undefined8 *)(puVar12 + -0x10) = unaff_R12;
    *(int **)(puVar12 + -0x18) = piVar8;
    lVar9 = lVar9 + -1;
    bVar13 = true;
                    /* WARNING: Call to offcut address within same function */
    *(undefined **)(puVar12 + -0x20) = &UNK_1803d41bb;
    piVar8 = (int *)func_0x0001803d417b();
    if (!bVar13) break;
    *(char *)piVar8 = (char)*piVar8 + (char)piVar8;
    puVar12 = puVar12 + -0x10;
  }
  piVar10 = (int *)(lVar9 + -1);
  *(longlong *)(puVar12 + -0x18) = unaff_R15;
  *(undefined1 **)(unaff_RBP + 0x15) = puVar12 + -0x18;
  if (piVar10 == (int *)0x0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  unaff_RBP = unaff_RBP & 0x142;
  *piVar8 = *piVar8 + (int)piVar8;
  *(char *)(lVar9 + 0x48c889c0) = *(char *)(lVar9 + 0x48c889c0) + (char)piVar10;
  piVar11 = (int *)((ulonglong)piVar10 & 0xffffffff);
  while( true ) {
    *(int **)(unaff_RBP + 0x150) = piVar10;
    *(int *)(unaff_RBP + 0x14c) = (int)piVar8;
    *(char **)(unaff_RBP + 0x140) = (char *)((longlong)piVar11 + -0x22);
    if (piVar11 < (int *)0x22 || (char *)((longlong)piVar11 + -0x22) == (char *)0x0) break;
code_r0x0001803d41f5:
    piVar8 = (int *)(ulonglong)*(uint *)(unaff_RBP + 0x170);
    piVar10 = piVar8;
    piVar11 = piVar8;
  }
                    /* WARNING: Could not recover jumptable at 0x0001803d4235. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803d55d0 + *(int *)(&UNK_1803d55d0 + *(longlong *)(unaff_RBP + 0x150) * 4)))
            (*(longlong *)(unaff_RBP + 0x150),
             &UNK_1803d55d0 + *(int *)(&UNK_1803d55d0 + *(longlong *)(unaff_RBP + 0x150) * 4));
  return;
}

