
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x0001801c17ef) overlaps instruction at (ram,0x0001801c17ee)
    */

void FUN_1801c16f0(undefined4 param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  int *piVar2;
  ulonglong uVar3;
  longlong *unaff_RBP;
  longlong unaff_RSI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  
  piVar2 = (int *)func_0x000180212be1();
  if ((*(ulonglong *)(unaff_R13 + 0x1d) & unaff_R12) == 0) {
    *piVar2 = *piVar2 + (int)piVar2;
    *(char *)(piVar2 + -0x12) = (char)piVar2[-0x12] + (char)param_1;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(int *)(unaff_RSI + 0x44) = *(int *)(unaff_RSI + 0x44) << 1;
  *(undefined4 *)((longlong)unaff_RBP + 0x2e) = param_1;
  do {
    *unaff_RBP = param_3;
    if (*(short *)((longlong)unaff_RBP + 0x2e) < (short)piVar2) {
      if (*unaff_RBP + -0x2a51 == unaff_RBP[0xb] + -0x425e) {
        *(undefined2 *)(unaff_RBP + 5) = 0x6f92;
        *(undefined4 *)(unaff_RBP + 6) = 9;
      }
      else {
        *(undefined4 *)(unaff_RBP + 6) = 10;
        *(undefined2 *)((longlong)unaff_RBP + 0x2a) = 0x6166;
      }
code_r0x0001801c173c:
      do {
        uVar3 = (ulonglong)*(uint *)(unaff_RBP + 6);
        unaff_RBP[4] = uVar3;
        *(uint *)((longlong)unaff_RBP + 0x1c) = *(uint *)(unaff_RBP + 6);
        unaff_RBP[2] = uVar3 - 0xb;
      } while (10 < uVar3 && uVar3 - 0xb != 0);
                    /* WARNING: Could not recover jumptable at 0x0001801c176d. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_1801c1d90 + *(int *)(&UNK_1801c1d90 + unaff_RBP[4] * 4)))
                (unaff_RBP[4],&UNK_1801c1d90 + *(int *)(&UNK_1801c1d90 + unaff_RBP[4] * 4));
      return;
    }
    *(short *)((longlong)unaff_RBP + 0x2e) = *(short *)((longlong)unaff_RBP + 0x2e) + 0x541e;
    if (*(short *)((longlong)unaff_RBP + 0x2e) < 0x71d5) {
      lVar1 = unaff_RBP[0xe];
      *(longlong *)(lVar1 + -0x2024) = unaff_RBP[0x16] + -0x50a;
      lVar1 = *(longlong *)(lVar1 + -0x2024);
      *(int *)(unaff_RBP + 6) = *(int *)((longlong)unaff_RBP + 0x1c) + -8;
      unaff_RBP[0xd] = lVar1 + 0x2a51;
      goto code_r0x0001801c173c;
    }
    piVar2 = (int *)0x1d78;
    param_3 = unaff_RBP[0xd];
    *(short *)((longlong)unaff_RBP + 0x2e) = *(short *)((longlong)unaff_RBP + 0x2e) + 0xe58;
  } while( true );
}

