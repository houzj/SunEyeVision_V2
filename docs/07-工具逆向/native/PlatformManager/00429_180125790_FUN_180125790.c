
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x000180125816) overlaps instruction at (ram,0x000180125813)
    */
/* WARNING: Removing unreachable block (ram,0x0001801256f4) */

void FUN_180125790(longlong param_1,undefined8 param_2,int param_3,longlong param_4)

{
  longlong *plVar1;
  char *pcVar2;
  uint uVar3;
  longlong lVar4;
  ulonglong uVar5;
  longlong unaff_RBX;
  longlong unaff_RBP;
  byte in_ZF;
  bool bVar6;
  
  bVar6 = (in_ZF & 1) != 0;
  lVar4 = func_0x000180134313();
  if (!bVar6) {
    plVar1 = (longlong *)(param_1 + 0x11);
    *plVar1 = *plVar1 + lVar4;
    if (*plVar1 != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    pcVar2 = (char *)(unaff_RBX + 10 + param_1 * 4);
    *pcVar2 = *pcVar2 + (char)param_1;
    *(int *)(unaff_RBP + 0x3a0) = *(int *)(unaff_RBP + 900) + param_3 + -0x26;
    *(longlong *)(unaff_RBP + 0x598) = param_4 - (param_1 + -0x25c0);
    do {
      uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x3a0);
      *(ulonglong *)(unaff_RBP + 0x388) = uVar5;
      *(uint *)(unaff_RBP + 900) = *(uint *)(unaff_RBP + 0x3a0);
      *(ulonglong *)(unaff_RBP + 0x378) = uVar5 - 0x4f;
    } while (0x4e < uVar5 && uVar5 - 0x4f != 0);
                    /* WARNING: Could not recover jumptable at 0x000180125828. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_180128e7c + *(int *)(&UNK_180128e7c + *(longlong *)(unaff_RBP + 0x388) * 4)))
              (*(longlong *)(unaff_RBP + 0x388),
               &UNK_180128e7c + *(int *)(&UNK_180128e7c + *(longlong *)(unaff_RBP + 0x388) * 4));
    return;
  }
  *(short *)(unaff_RBP + 0x17e) = (short)*(undefined4 *)(unaff_RBP + 0x17e) + 0x2d02;
  *(longlong *)(unaff_RBP + 0x118) = param_1 + 0x110;
  if (*(short *)(unaff_RBP + 0x17e) < (short)lVar4) {
    *(longlong *)(unaff_RBP + 0x1e8) =
         -(-0x2a - *(longlong *)(**(longlong **)(unaff_RBP + 0x118) + -0x2f30));
    *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x16c) + -7;
  }
  else {
code_r0x000180124233:
    do {
      *(undefined8 *)(unaff_RBP + 0x110) = *(undefined8 *)(unaff_RBP + 0x248);
      if (0x1e95 < *(short *)(unaff_RBP + 0x17e)) {
        *(int *)(unaff_RBP + 0x180) = -(-0xb - *(int *)(unaff_RBP + 0x16c));
        *(longlong *)(unaff_RBP + -0x38) = unaff_RBP + 400;
        *(longlong *)(unaff_RBP + -0x40) = *(longlong *)(unaff_RBP + 0x110) + -0x5cfb;
        if (*(short *)(unaff_RBP + 0x17e) < 0x681e) {
          *(undefined8 *)(unaff_RBP + -0x70) =
               *(undefined8 *)(*(longlong *)(unaff_RBP + -0x38) + 0x110);
          if (0xec < *(short *)(unaff_RBP + 0x17e)) {
            *(undefined8 *)(*(longlong *)(unaff_RBP + -0x70) + -0x2f30) =
                 *(undefined8 *)(unaff_RBP + -0x40);
            goto code_r0x000180123ff9;
          }
          goto code_r0x000180124233;
        }
      }
      *(undefined8 *)(unaff_RBP + 0x70) = *(undefined8 *)(unaff_RBP + 600);
    } while (0x19f8 < *(short *)(unaff_RBP + 0x17e));
    *(longlong *)(unaff_RBP + 0x68) = *(longlong *)(unaff_RBP + 0x2a0) + -0x2f30;
    uVar3 = func_0x000180014760(*(longlong *)(unaff_RBP + 0x70) + -0x2281);
    lVar4 = **(longlong **)(unaff_RBP + 0x68);
    *(int *)(unaff_RBP + 0x180) = *(int *)(unaff_RBP + 0x16c) + -0xe;
    *(longlong *)(unaff_RBP + 0x278) = lVar4 + 0x40fb;
    *(ulonglong *)(unaff_RBP + 0x218) = (ulonglong)uVar3 + 0x2e6d;
  }
code_r0x000180123ff9:
  do {
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x170) = uVar5;
    *(uint *)(unaff_RBP + 0x16c) = *(uint *)(unaff_RBP + 0x180);
    *(ulonglong *)(unaff_RBP + 0x160) = uVar5 - 0x21;
  } while (0x20 < uVar5 && uVar5 - 0x21 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180124039. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180125704 + *(int *)(&UNK_180125704 + *(longlong *)(unaff_RBP + 0x170) * 4)))
            (*(longlong *)(unaff_RBP + 0x170),
             &UNK_180125704 + *(int *)(&UNK_180125704 + *(longlong *)(unaff_RBP + 0x170) * 4));
  return;
}

