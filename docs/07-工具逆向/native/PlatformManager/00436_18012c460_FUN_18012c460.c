
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018012c388) */
/* WARNING: Removing unreachable block (ram,0x00018012c123) */
/* WARNING: Removing unreachable block (ram,0x00018012be78) */
/* WARNING: Removing unreachable block (ram,0x00018012c08b) */
/* WARNING: Removing unreachable block (ram,0x00018012c1fa) */
/* WARNING: Removing unreachable block (ram,0x00018012c0b5) */
/* WARNING: Removing unreachable block (ram,0x00018012c110) */
/* WARNING: Removing unreachable block (ram,0x00018012be66) */
/* WARNING: Removing unreachable block (ram,0x00018012bf3e) */
/* WARNING: Removing unreachable block (ram,0x00018012c414) */
/* WARNING: Removing unreachable block (ram,0x00018012c298) */
/* WARNING: Removing unreachable block (ram,0x00018012be98) */
/* WARNING: Removing unreachable block (ram,0x00018012c2b8) */
/* WARNING: Removing unreachable block (ram,0x00018012c2dd) */
/* WARNING: Removing unreachable block (ram,0x00018012bf50) */
/* WARNING: Removing unreachable block (ram,0x00018012bec9) */
/* WARNING: Removing unreachable block (ram,0x00018012bee4) */
/* WARNING: Removing unreachable block (ram,0x00018012bdfa) */
/* WARNING: Removing unreachable block (ram,0x00018012be19) */
/* WARNING: Removing unreachable block (ram,0x00018012be2d) */

undefined8 FUN_18012c460(longlong param_1,ulonglong param_2)

{
  longlong lVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  ulonglong uVar5;
  longlong unaff_RBP;
  longlong unaff_RSI;
  longlong in_R10;
  undefined1 in_register_00000099;
  undefined6 in_register_0000009a;
  
  uVar4 = func_0x00018013a32d();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = param_2;
  auVar3._8_8_ = param_2;
  auVar3._0_8_ = uVar4;
  lVar1 = *(longlong *)
           ((ulonglong)CONCAT61(in_register_0000009a,in_register_00000099) * 0x100 + 0x1b);
  if (in_R10 == lVar1) {
    *(char *)(unaff_RSI + -0x39) = *(char *)(unaff_RSI + -0x39) + SUB161(auVar3 / auVar2,1);
    do {
      uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x90);
      *(ulonglong *)(unaff_RBP + 0x80) = uVar5;
      *(uint *)(unaff_RBP + 0x7c) = *(uint *)(unaff_RBP + 0x90);
      *(ulonglong *)(unaff_RBP + 0x70) = uVar5 - 0x15;
    } while (0x14 < uVar5 && uVar5 - 0x15 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018012c510. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    uVar4 = (*(code *)(&UNK_18012d0fc +
                      *(int *)(&UNK_18012d0fc + *(longlong *)(unaff_RBP + 0x80) * 4)))
                      (*(longlong *)(unaff_RBP + 0x80),
                       &UNK_18012d0fc +
                       *(int *)(&UNK_18012d0fc + *(longlong *)(unaff_RBP + 0x80) * 4));
    return uVar4;
  }
  *(longlong *)(param_1 + 0xf) = *(longlong *)(param_1 + 0xf) + SUB168(auVar3 / auVar2,0);
  if (in_R10 - lVar1 ==
      *(longlong *)((ulonglong)CONCAT61(in_register_0000009a,in_register_00000099) * 0x100 + 0x1b))
  {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

