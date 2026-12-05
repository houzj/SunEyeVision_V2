
/* WARNING: Instruction at (ram,0x0001802b0368) overlaps instruction at (ram,0x0001802b0364)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x0001802b035f: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001802b0364) */
/* WARNING: Removing unreachable block (ram,0x0001802b0375) */
/* WARNING: Removing unreachable block (ram,0x0001802b03aa) */
/* WARNING: Removing unreachable block (ram,0x0001802b03af) */
/* WARNING: Removing unreachable block (ram,0x0001802b0368) */
/* WARNING: Removing unreachable block (ram,0x0001802b0393) */

void FUN_1802b02b0(longlong param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 *puVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  longlong lVar6;
  ulonglong uVar7;
  longlong lVar8;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  undefined1 *puVar9;
  ulonglong unaff_RBP;
  ulonglong unaff_RSI;
  longlong unaff_RDI;
  undefined8 uVar10;
  undefined8 uVar11;
  undefined8 unaff_R13;
  undefined8 unaff_R14;
  undefined8 unaff_R15;
  
  lVar6 = func_0x0001803708f9();
  param_4 = param_4 | 0x13da;
  uVar7 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  if (unaff_RSI != *(ulonglong *)(unaff_RDI + 0x17)) {
    *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
    auVar2._8_8_ = 0;
    auVar2._0_8_ = uVar7;
    auVar3._8_8_ = uVar7;
    auVar3._0_8_ = lVar6 * unaff_RSI;
    uVar7 = SUB168(auVar3 / auVar2,0);
    LOCK();
    uVar10 = *(undefined8 *)(param_4 + 0x19);
    *(undefined8 *)(param_4 + 0x19) = param_3;
    UNLOCK();
    lVar6 = param_1 + -1;
    puVar9 = &stack0xfffffffffffffff0;
    do {
      *(undefined1 **)(unaff_RBP + 0x15) = puVar9;
      lVar8 = lVar6 + -1;
      *(longlong *)(lVar6 + 0x10) = *(longlong *)(lVar6 + 0x10) + uVar7;
      *(undefined8 *)(puVar9 + -8) = unaff_R14;
      LOCK();
      puVar1 = (undefined8 *)((param_4 | 0x6eda) + 0x19);
      uVar11 = *puVar1;
      *puVar1 = uVar10;
      UNLOCK();
      auVar4._8_8_ = 0;
      auVar4._0_8_ = uVar7;
      auVar5._8_8_ = 0;
      auVar5._0_8_ = unaff_RSI;
      *(undefined8 *)(puVar9 + -0x10) = unaff_R15;
      unaff_RBP = unaff_RBP & 0x2b16;
      *(undefined8 *)(puVar9 + -0x18) = unaff_R13;
      *(undefined8 *)(puVar9 + -0x20) = unaff_R15;
      *(undefined1 **)(unaff_RBP + 0x15) = puVar9 + -0x18;
      *(undefined **)(puVar9 + -0x20) = &UNK_1802b0353;
      uVar7 = func_0x0001802b0513(lVar8,SUB168(auVar4 * auVar5,8));
      param_4 = *(ulonglong *)(puVar9 + -0x18);
      *(longlong *)(lVar8 + 0x11) = *(longlong *)(lVar8 + 0x11) + uVar7;
      *(undefined **)(puVar9 + -0x18) = &UNK_1802b0364;
      lVar6 = lVar8;
      puVar9 = puVar9 + -0x18;
      uVar10 = uVar11;
    } while( true );
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

