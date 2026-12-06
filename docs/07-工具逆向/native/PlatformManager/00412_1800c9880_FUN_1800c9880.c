
void FUN_1800c9880(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong *puVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  ulonglong uVar5;
  ulonglong uVar6;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  undefined8 unaff_R14;
  undefined1 auStackX_8 [32];
  
  uVar5 = func_0x0001800d8900();
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar5;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  *(undefined1 **)(unaff_RBP + 0x15) = auStackX_8;
  auVar2._8_8_ = 0;
  auVar2._0_8_ = SUB168(auVar3 * auVar4,8);
  LOCK();
  puVar1 = (ulonglong *)((param_4 | 0x7dba) + 0x19);
  uVar5 = *puVar1;
  *puVar1 = ~param_3;
  UNLOCK();
  *(longlong *)(param_1 + 0x11) =
       *(longlong *)(param_1 + 0x11) + SUB168((auVar3 * auVar4) / auVar2,0);
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
  do {
    uVar6 = (ulonglong)*(uint *)(unaff_RBP + 0x2f0);
    *(ulonglong *)(unaff_RBP + 0x2c8) = uVar6;
    *(uint *)(unaff_RBP + 0x2c4) = *(uint *)(unaff_RBP + 0x2f0);
    *(ulonglong *)(unaff_RBP + 0x2b8) = uVar6 - 0x3e;
  } while (0x3d < uVar6 && uVar6 - 0x3e != 0);
                    /* WARNING: Could not recover jumptable at 0x0001800c9983. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1800cbf20 + *(int *)(&UNK_1800cbf20 + *(longlong *)(unaff_RBP + 0x2c8) * 4)))
            (*(longlong *)(unaff_RBP + 0x2c8),
             &UNK_1800cbf20 + *(int *)(&UNK_1800cbf20 + *(longlong *)(unaff_RBP + 0x2c8) * 4),uVar5,
             unaff_R14);
  return;
}

