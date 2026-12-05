
/* WARNING: Instruction at (ram,0x0001804d522d) overlaps instruction at (ram,0x0001804d5228)
    */
/* WARNING: Control flow encountered bad instruction data */

void FUN_1804d5190(longlong param_1,ulonglong param_2,ulonglong param_3,ulonglong param_4)

{
  char *pcVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  char *pcVar5;
  ulonglong uVar6;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  ulonglong uVar7;
  longlong unaff_RSI;
  undefined1 in_ZF;
  
  func_0x000180528d68();
  if ((bool)in_ZF) {
    return;
  }
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe0;
  func_0x0001804d4fe4();
  param_1 = param_1 + -1;
  uVar6 = param_3;
                    /* WARNING: Call to offcut address within same function */
  uVar4 = func_0x0001804d51fb(param_1);
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar4;
  uVar7 = unaff_RBP & 0x56;
  if (param_3 != 0xffffffffffffffe8) {
    pcVar5 = (char *)func_0x0001804d5048(param_1 + -1,SUB168(auVar3 % auVar2,0),~uVar6,
                                         param_4 | 0x74fa);
    pcVar1 = *(char **)(CONCAT71(unaff_00000019,unaff_BL) + -0x7a743ced);
    *pcVar1 = *pcVar1 + (char)pcVar5;
    *pcVar5 = *pcVar5 + (char)pcVar5;
    while( true ) {
      uVar6 = (ulonglong)pcVar5 & 0xffffffff;
      *(ulonglong *)(uVar7 + 0x1e0) = uVar6;
      *(int *)(uVar7 + 0x1dc) = (int)pcVar5;
      *(ulonglong *)(uVar7 + 0x1d0) = uVar6 - 0x2f;
      if (uVar6 < 0x2f || uVar6 - 0x2f == 0) break;
      pcVar5 = (char *)(ulonglong)*(uint *)(uVar7 + 0x200);
    }
                    /* WARNING: Could not emulate address calculation at 0x0001804d525f */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_1804d6f34 + *(int *)(&UNK_1804d6f34 + *(longlong *)(uVar7 + 0x1e0) * 4)))
              (*(longlong *)(uVar7 + 0x1e0),
               &UNK_1804d6f34 + *(int *)(&UNK_1804d6f34 + *(longlong *)(uVar7 + 0x1e0) * 4));
    return;
  }
  *(char *)(unaff_RSI + -0x7f) = *(char *)(unaff_RSI + -0x7f) + SUB161(auVar3 / auVar2,1);
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

