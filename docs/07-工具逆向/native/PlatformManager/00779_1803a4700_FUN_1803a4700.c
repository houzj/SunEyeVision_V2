
/* WARNING: Control flow encountered bad instruction data */

void FUN_1803a4700(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  ulonglong uVar3;
  longlong unaff_RBP;
  undefined8 uVar4;
  undefined8 in_R11;
  uint7 uVar5;
  undefined1 uVar6;
  
  func_0x0001803bfe8a();
  func_0x0001803a4538();
  param_4 = param_4 | 0x7ffa;
  if (param_4 == 0) {
    do {
                    /* WARNING: Do nothing block with infinite loop */
    } while( true );
  }
  LOCK();
  uVar1 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  LOCK();
  uVar4 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = uVar1;
  UNLOCK();
  uVar5 = (uint7)((ulonglong)in_R11 >> 8);
  uVar6 = 1;
                    /* WARNING: Call to offcut address within same function */
  func_0x0001803a47e3();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
  lVar2 = func_0x0001803a45e5();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xffffffffffffffe8;
  if (!(bool)uVar6) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  LOCK();
  uVar1 = *(undefined8 *)(param_4 + 0x19);
  *(undefined8 *)(param_4 + 0x19) = uVar4;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar2;
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = uVar1;
  UNLOCK();
  do {
    uVar3 = (ulonglong)*(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x238) = uVar3;
    *(uint *)(unaff_RBP + 0x234) = *(uint *)(unaff_RBP + 0x270);
    *(ulonglong *)(unaff_RBP + 0x228) = uVar3 - 0x3d;
  } while (0x3c < uVar3 && uVar3 - 0x3d != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803a4811. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803a6928 + *(int *)(&UNK_1803a6928 + *(longlong *)(unaff_RBP + 0x238) * 4)))
            (*(longlong *)(unaff_RBP + 0x238),
             &UNK_1803a6928 + *(int *)(&UNK_1803a6928 + *(longlong *)(unaff_RBP + 0x238) * 4),
             (ulonglong)uVar5 << 8,param_4 | 0x74da);
  return;
}

