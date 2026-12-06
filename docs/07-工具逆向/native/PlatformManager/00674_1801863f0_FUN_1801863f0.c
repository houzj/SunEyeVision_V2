
/* WARNING: Instruction at (ram,0x00018018649c) overlaps instruction at (ram,0x00018018649a)
    */
/* WARNING: Removing unreachable block (ram,0x00018018649d) */

void FUN_1801863f0(void)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong *unaff_RBP;
  longlong unaff_RDI;
  
  lVar1 = func_0x0001801931a8();
  if (unaff_RDI != 0) {
    unaff_RBP[-2] = lVar1;
    unaff_RBP[-3] = 0x10;
    unaff_RBP[-4] = 0x7751;
    lVar1 = FUN_180746640();
    lVar1 = -lVar1;
    unaff_RBP[0xe] = (longlong)(&stack0x0000362f + lVar1);
    unaff_RBP[-5] = (longlong)&stack0x00000000 + lVar1;
    *(undefined **)(&stack0xfffffffffffffff8 + lVar1) = &UNK_1801864c9;
    lVar2 = FUN_180746640();
    unaff_RBP[10] = (longlong)(&stack0x000031c5 + (lVar1 - lVar2));
  }
  *(longlong *)unaff_RBP[-5] = unaff_RBP[-4];
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 4);
    unaff_RBP[2] = uVar3;
    *(uint *)((longlong)unaff_RBP + 0xc) = *(uint *)(unaff_RBP + 4);
    *unaff_RBP = uVar3 - 10;
  } while (9 < uVar3 && uVar3 - 10 != 0);
                    /* WARNING: Could not recover jumptable at 0x000180186464. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18018694c + *(int *)(&UNK_18018694c + unaff_RBP[2] * 4)))
            (unaff_RBP[2],&UNK_18018694c + *(int *)(&UNK_18018694c + unaff_RBP[2] * 4));
  return;
}

