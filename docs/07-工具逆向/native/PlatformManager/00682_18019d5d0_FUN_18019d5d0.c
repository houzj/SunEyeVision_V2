
void FUN_18019d5d0(int param_1,undefined8 param_2,ulonglong param_3)

{
  undefined8 uVar1;
  undefined8 uVar2;
  int iVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  longlong unaff_RBP;
  undefined4 unaff_ESI;
  undefined8 *unaff_retaddr;
  
  puVar4 = (undefined8 *)func_0x0001801a630e();
  *(int *)(unaff_RBP + 0x1d0) = param_1 + -0x51628878;
  uVar1 = *unaff_retaddr;
  uVar2 = *puVar4;
  *(int *)(unaff_RBP + -0x6c) = *(int *)(unaff_RBP + 0x2b8) + -0x177b;
  *(longlong *)(unaff_RBP + -0x78) = *(longlong *)(unaff_RBP + 0x270) + -0x2277;
  *(ulonglong *)(unaff_RBP + -0x80) = ~param_3;
  iVar3 = FUN_1800eb490(uVar2,uVar1,unaff_ESI,*(undefined8 *)(unaff_RBP + -0x80),
                        *(undefined4 *)(unaff_RBP + -0x6c),*(undefined8 *)(unaff_RBP + -0x78),
                        *(int *)(unaff_RBP + 0x374) + -0xabd);
  *(int *)(unaff_RBP + 0x238) = iVar3 + 0x222;
  do {
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x1d0);
    *(ulonglong *)(unaff_RBP + 0x1b8) = uVar5;
    *(uint *)(unaff_RBP + 0x1b4) = *(uint *)(unaff_RBP + 0x1d0);
    *(ulonglong *)(unaff_RBP + 0x1a8) = uVar5 - 0x2a;
  } while (0x29 < uVar5 && uVar5 - 0x2a != 0);
                    /* WARNING: Could not recover jumptable at 0x00018019b9f4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18019d518 + *(int *)(&UNK_18019d518 + *(longlong *)(unaff_RBP + 0x1b8) * 4)))
            (*(longlong *)(unaff_RBP + 0x1b8),
             &UNK_18019d518 + *(int *)(&UNK_18019d518 + *(longlong *)(unaff_RBP + 0x1b8) * 4));
  return;
}

