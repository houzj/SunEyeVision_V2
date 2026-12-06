
void FUN_18050b840(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong unaff_RBP;
  longlong unaff_RSI;
  
  lVar1 = func_0x00018056369a();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(undefined8 *)((param_1 + -0x47ed) - lVar1 * unaff_RSI * unaff_RSI) = param_3;
  do {
    uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0x2c0);
    *(ulonglong *)(unaff_RBP + 0x2a0) = uVar2;
    *(uint *)(unaff_RBP + 0x29c) = *(uint *)(unaff_RBP + 0x2c0);
    *(ulonglong *)(unaff_RBP + 0x290) = uVar2 - 0x33;
  } while (0x32 < uVar2 && uVar2 - 0x33 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180509588. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18050b764 + *(int *)(&UNK_18050b764 + *(longlong *)(unaff_RBP + 0x2a0) * 4)))
            (*(longlong *)(unaff_RBP + 0x2a0),
             &UNK_18050b764 + *(int *)(&UNK_18050b764 + *(longlong *)(unaff_RBP + 0x2a0) * 4));
  return;
}

