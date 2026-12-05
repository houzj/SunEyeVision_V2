
/* WARNING: Instruction at (ram,0x00018002ab03) overlaps instruction at (ram,0x00018002aafe)
    */
/* WARNING: Removing unreachable block (ram,0x00018002acb6) */

void FUN_18002aab0(ulonglong param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong unaff_RBP;
  
  uVar3 = func_0x00018004c4a6();
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  uVar4 = SUB168(auVar2 / auVar1,0);
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(byte *)(param_1 + 0x48c889c1) = *(byte *)(param_1 + 0x48c889c1) & (byte)param_1;
  uVar5 = param_1 & 0xffffffff;
  while( true ) {
    *(ulonglong *)(unaff_RBP + 0x18) = param_1;
    *(int *)(unaff_RBP + 0x14) = (int)uVar4;
    *(ulonglong *)(unaff_RBP + 8) = uVar5 - 0xb;
    if (uVar5 < 0xb || uVar5 - 0xb == 0) break;
    uVar4 = (ulonglong)*(uint *)(unaff_RBP + 0x20);
    param_1 = uVar4;
    uVar5 = uVar4;
  }
                    /* WARNING: Could not recover jumptable at 0x00018002ab34. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18002b148 + *(int *)(&UNK_18002b148 + *(longlong *)(unaff_RBP + 0x18) * 4)))
            (*(longlong *)(unaff_RBP + 0x18),
             &UNK_18002b148 + *(int *)(&UNK_18002b148 + *(longlong *)(unaff_RBP + 0x18) * 4));
  return;
}

