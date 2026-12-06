
/* WARNING: Instruction at (ram,0x0001802b8608) overlaps instruction at (ram,0x0001802b8607)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x0001802b84dc: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001802b84e1) */
/* WARNING: Removing unreachable block (ram,0x0001802b8567) */
/* WARNING: Removing unreachable block (ram,0x0001802b86b6) */
/* WARNING: Removing unreachable block (ram,0x0001802b85b3) */
/* WARNING: Removing unreachable block (ram,0x0001802b8684) */
/* WARNING: Removing unreachable block (ram,0x0001802b8608) */
/* WARNING: Removing unreachable block (ram,0x0001802b86e3) */

void FUN_1802b84c0(longlong param_1,undefined8 param_2,ulonglong param_3)

{
  ulonglong uVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RBP;
  undefined8 unaff_R12;
  longlong unaff_R15;
  
  lVar6 = func_0x00018037a0eb();
  *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + lVar6;
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
  uVar8 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  LOCK();
  uVar1 = *(ulonglong *)(unaff_R15 + 0x19);
  *(ulonglong *)(unaff_R15 + 0x19) = param_3;
  UNLOCK();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar8;
  auVar4._8_8_ = uVar8;
  auVar4._0_8_ = lVar6;
  uVar8 = SUB168(auVar4 % auVar2,0);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar8;
  auVar5._8_8_ = uVar8;
  auVar5._0_8_ = SUB168(auVar4 / auVar2,0);
  *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + SUB168(auVar5 / auVar3,0);
  *(undefined1 **)((unaff_RBP & 0x4296) + 0x15) = &stack0xffffffffffffffd8;
  uVar8 = unaff_RBP & 0x296;
  *(undefined1 **)(uVar8 + 0x15) = &stack0xffffffffffffffd0;
  do {
    uVar7 = (ulonglong)*(uint *)(uVar8 + 0x750);
    *(ulonglong *)(uVar8 + 0x708) = uVar7;
    *(uint *)(uVar8 + 0x704) = *(uint *)(uVar8 + 0x750);
    *(ulonglong *)(uVar8 + 0x6f8) = uVar7 - 0x6e;
  } while (0x6d < uVar7 && uVar7 - 0x6e != 0);
                    /* WARNING: Bad instruction - Truncating control flow here */
                    /* WARNING: Could not recover jumptable at 0x0001802b86ef. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_1802bd880 + *(int *)(&UNK_1802bd880 + *(longlong *)(uVar8 + 0x708) * 4)))
            (*(longlong *)(uVar8 + 0x708),
             &UNK_1802bd880 + *(int *)(&UNK_1802bd880 + *(longlong *)(uVar8 + 0x708) * 4),~uVar1,
             unaff_R12);
  return;
}

