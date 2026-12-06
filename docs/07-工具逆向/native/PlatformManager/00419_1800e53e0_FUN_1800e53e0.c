
/* WARNING: Instruction at (ram,0x0001800e53f1) overlaps instruction at (ram,0x0001800e53ed)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x0001800e54e0: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001800e54e5) */
/* WARNING: Removing unreachable block (ram,0x0001800e5456) */
/* WARNING: Removing unreachable block (ram,0x0001800e53f1) */
/* WARNING: Removing unreachable block (ram,0x0001800e5494) */
/* WARNING: Removing unreachable block (ram,0x0001800e55a3) */

void FUN_1800e53e0(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  undefined1 *puVar4;
  undefined8 *puVar5;
  longlong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_RDI;
  undefined8 unaff_R15;
  undefined1 in_ZF;
  undefined *puStack_18;
  undefined *puStack_8;
  
  puStack_8 = &UNK_1800e53ed;
  uVar3 = func_0x000180114761();
  if ((bool)in_ZF) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  puVar4 = &stack0xfffffffffffffff0;
  if (unaff_RSI == *(longlong *)(unaff_RDI + 0x17)) {
    do {
      *(undefined8 *)(puVar4 + -8) = unaff_R15;
      *(longlong *)(puVar4 + -8) = SUB168(auVar2 / auVar1,0);
      *(undefined1 **)(unaff_RBP + 0x15) = puVar4 + -8;
      puVar5 = (undefined8 *)(puVar4 + -8);
      puVar4 = puVar4 + -8;
      *puVar5 = &UNK_1800e54e5;
    } while( true );
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

