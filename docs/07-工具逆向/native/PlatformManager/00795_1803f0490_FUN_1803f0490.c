
/* WARNING: Control flow encountered bad instruction data */

void FUN_1803f0490(undefined8 param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  undefined4 uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined8 uVar4;
  ulonglong uVar5;
  longlong unaff_RBX;
  longlong unaff_RBP;
  undefined4 *unaff_RDI;
  ulonglong unaff_R12;
  longlong unaff_R13;
  longlong unaff_R14;
  longlong unaff_R15;
  undefined *puStack_8;
  
  puStack_8 = &UNK_1803f049f;
  func_0x000180466207();
  func_0x0001803f02d0();
  *(undefined ***)(unaff_RBP + 0x15) = &puStack_8;
  LOCK();
  uVar5 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  puStack_8 = &UNK_1803f04cf;
  uVar4 = func_0x0001803f030f();
  if (unaff_R14 == *(longlong *)(unaff_R15 + 0x1f)) {
    uVar4 = *(undefined8 *)(unaff_RBX + 0x13);
    LOCK();
    *(ulonglong *)((unaff_R13 + 0x3fdeU | 0x5c7a) + 0x19) = ~uVar5;
    UNLOCK();
    uVar1 = in((short)uVar4);
    *unaff_RDI = uVar1;
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar2._8_8_ = 0;
  auVar2._0_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar3._8_8_ = *(ulonglong *)(unaff_RBX + 0x13);
  auVar3._0_8_ = uVar4;
  if ((*(ulonglong *)(unaff_R13 + 0x3ffb) & unaff_R12) != 0) {
    puStack_8 = &UNK_1803f03d6;
    (**(code **)(SUB168(auVar3 % auVar2,0) + -3))();
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  do {
    uVar5 = (ulonglong)*(uint *)(unaff_RBP + 0x490);
    *(ulonglong *)(unaff_RBP + 0x460) = uVar5;
    *(uint *)(unaff_RBP + 0x45c) = *(uint *)(unaff_RBP + 0x490);
    *(ulonglong *)(unaff_RBP + 0x450) = uVar5 - 0x50;
  } while (0x4f < uVar5 && uVar5 - 0x50 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001803f05f0. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1803f41a0 + *(int *)(&UNK_1803f41a0 + *(longlong *)(unaff_RBP + 0x460) * 4)))
            (*(longlong *)(unaff_RBP + 0x460),
             &UNK_1803f41a0 + *(int *)(&UNK_1803f41a0 + *(longlong *)(unaff_RBP + 0x460) * 4));
  return;
}

