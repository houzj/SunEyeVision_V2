
void FUN_18002daf0(undefined8 param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  ulonglong uVar1;
  ulonglong *unaff_RBP;
  
  func_0x000180052ddf();
  *(undefined1 **)((longlong)unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
  do {
    uVar1 = (ulonglong)(uint)unaff_RBP[2];
    *unaff_RBP = uVar1;
    *(uint *)((longlong)unaff_RBP + -4) = (uint)unaff_RBP[2];
    unaff_RBP[-2] = uVar1 - 5;
  } while (4 < uVar1 && uVar1 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002db65. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002df5c + *(int *)(&UNK_18002df5c + *unaff_RBP * 4)))
            (*unaff_RBP,&UNK_18002df5c + *(int *)(&UNK_18002df5c + *unaff_RBP * 4),param_3,
             param_4 | 0xffffffffc30017ba);
  return;
}

