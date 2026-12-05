
void FUN_1800c57e0(undefined8 param_1,undefined8 param_2,undefined8 param_3)

{
  ulonglong uVar1;
  longlong unaff_RBP;
  undefined8 unaff_R15;
  
  func_0x0001800d3e94();
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x120);
    *(ulonglong *)(unaff_RBP + 0x108) = uVar1;
    *(uint *)(unaff_RBP + 0x104) = *(uint *)(unaff_RBP + 0x120);
    *(ulonglong *)(unaff_RBP + 0xf8) = uVar1 - 0x1e;
  } while (0x1d < uVar1 && uVar1 - 0x1e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800c58a7. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800c6af8 + *(int *)(&UNK_1800c6af8 + *(longlong *)(unaff_RBP + 0x108) * 4)))
            (*(longlong *)(unaff_RBP + 0x108),
             &UNK_1800c6af8 + *(int *)(&UNK_1800c6af8 + *(longlong *)(unaff_RBP + 0x108) * 4),
             param_3,unaff_R15);
  return;
}

