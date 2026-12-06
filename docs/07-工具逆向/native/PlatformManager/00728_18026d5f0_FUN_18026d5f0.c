
void FUN_18026d5f0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  longlong lVar3;
  longlong lVar4;
  longlong unaff_RBP;
  undefined4 *unaff_RSI;
  
  func_0x00018032afca();
  param_3 = ~param_3;
  lVar1 = func_0x00018026d642();
  lVar4 = 0x9e7467bc;
  out(*unaff_RSI,0x67bc);
  lVar3 = 0x858b4c78;
  *(undefined1 *)(lVar1 * (longlong)unaff_RSI) = *(undefined1 *)(lVar1 * (longlong)unaff_RSI);
  cRam00000000858b4c79 = cRam00000000858b4c79 + 'x';
  bRam00000000858b4bf9 = bRam00000000858b4bf9 >> 1 | bRam00000000858b4bf9 << 7;
  func_0x0001802703d3();
  *(int *)(unaff_RBP + 0x100) = *(int *)(unaff_RBP + 0xdc) + -3;
  lVar1 = *(longlong *)(param_3 - lVar4);
  *(undefined1 *)(unaff_RBP + 0x198) = 0;
  *(bool *)(unaff_RBP + 0x198) = lVar1 == *(longlong *)(unaff_RBP + 0x188) + lVar3 + -0x3674;
  do {
    uVar2 = (ulonglong)*(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xe0) = uVar2;
    *(uint *)(unaff_RBP + 0xdc) = *(uint *)(unaff_RBP + 0x100);
    *(ulonglong *)(unaff_RBP + 0xd0) = uVar2 - 0x1f;
  } while (0x1e < uVar2 && uVar2 - 0x1f != 0);
                    /* WARNING: Could not recover jumptable at 0x00018026d6d1. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18026e748 + *(int *)(&UNK_18026e748 + *(longlong *)(unaff_RBP + 0xe0) * 4)))
            (*(longlong *)(unaff_RBP + 0xe0),
             &UNK_18026e748 + *(int *)(&UNK_18026e748 + *(longlong *)(unaff_RBP + 0xe0) * 4));
  return;
}

