
/* WARNING: Instruction at (ram,0x000180450a35) overlaps instruction at (ram,0x000180450a34)
    */
/* WARNING: Control flow encountered bad instruction data */

void FUN_1804509d0(longlong param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  uint uVar1;
  longlong lVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  uint *puVar6;
  char *pcVar7;
  undefined8 *puVar8;
  undefined1 *puVar9;
  ulonglong unaff_RBP;
  undefined4 *unaff_RSI;
  longlong unaff_RDI;
  ulonglong uVar10;
  longlong in_R10;
  longlong in_R11;
  undefined8 unaff_R15;
  byte in_ZF;
  undefined1 uVar11;
  bool bVar12;
  
  uVar11 = (in_ZF & 1) != 0;
  func_0x0001804c7b74();
                    /* WARNING: Call to offcut address within same function */
  puVar6 = (uint *)func_0x000180450b87();
  if ((bool)uVar11) {
    bVar12 = false;
    puVar9 = &stack0xfffffffffffffff8;
    if (unaff_RDI != 0) {
      while( true ) {
        if (bVar12) break;
        LOCK();
        uVar10 = *(ulonglong *)(param_4 + 0x19);
        *(ulonglong *)(param_4 + 0x19) = param_3;
        UNLOCK();
        LOCK();
        param_3 = *(ulonglong *)(param_4 + 0x19);
        *(ulonglong *)(param_4 + 0x19) = uVar10;
        UNLOCK();
        unaff_RBP = unaff_RBP & 0x2b6;
        *(undefined1 **)(unaff_RBP + 0x15) = puVar9 + 8;
        uVar1 = *puVar6;
        puVar6 = (uint *)(ulonglong)uVar1;
        *(char *)puVar6 = (char)*puVar6 + (char)uVar1;
        bVar12 = (char)*puVar6 == '\0';
        puVar9 = puVar9 + 8;
      }
      *(char *)((longlong)puVar6 + -0x75) = *(char *)((longlong)puVar6 + -0x75) + (char)param_1;
      goto code_r0x000180450b91;
    }
    uRam0000000000000000 = *unaff_RSI;
    *(char *)puVar6 = (char)*puVar6 + (char)puVar6;
    pcVar7 = (char *)((longlong)puVar6 + -9);
    *pcVar7 = *pcVar7 + (char)param_1;
    bVar12 = *pcVar7 == '\0';
    uVar10 = func_0x000180450c0d();
    auVar4._8_8_ = 0;
    auVar4._0_8_ = uVar10;
    auVar5._8_8_ = 0;
    auVar5._0_8_ = unaff_RSI + 1;
    auVar4 = auVar4 * auVar5;
    if (bVar12) {
      LOCK();
      *(ulonglong *)(param_4 + 0x19) = param_3;
      UNLOCK();
      auVar3._8_8_ = 0;
      auVar3._0_8_ = auVar4._8_8_;
      pcVar7 = SUB168(auVar4 / auVar3,0);
      unaff_RBP = unaff_RBP & 0xffffffff8bc361b6;
      *pcVar7 = *pcVar7 + SUB161(auVar4 / auVar3,0);
    }
    else {
      *(short *)(unaff_RBP + 0x546) = (short)param_1 + 0xb8;
      *(undefined4 *)(unaff_RBP + 0x550) = *(undefined4 *)(unaff_RBP + 0x4dc);
      *(undefined8 *)(unaff_RBP + 0x4c8) = *(undefined8 *)(*(longlong *)(unaff_RBP + 0x4d0) + 0x1a8)
      ;
      if (*(short *)(unaff_RBP + 0x546) < auVar4._0_2_) {
        *(undefined8 *)(*(longlong *)(unaff_RBP + 0x4c8) + -0x1d69) =
             *(undefined8 *)(unaff_RBP + 0x250);
      }
      else {
        *(ulonglong *)(unaff_RBP + 0x230) = unaff_RBP + 0x560;
        if (*(short *)(unaff_RBP + 0x546) < 0xff9) {
          lVar2 = *(longlong *)(*(longlong *)(unaff_RBP + 0x230) + 0x1e8);
          *(int *)(unaff_RBP + 0x550) = *(int *)(unaff_RBP + 0x514) + -5;
          *(longlong *)(*(longlong *)(unaff_RBP + 0x648) + -0x7b91) = lVar2 + -0x1cf6;
        }
        else {
          *(undefined2 *)(unaff_RBP + 0x53e) = 0x6c66;
          *(undefined4 *)(unaff_RBP + 0x550) = 6;
        }
      }
    }
  }
  else if (unaff_RSI == *(undefined4 **)(unaff_RDI + 0x17)) {
    param_4 = param_4 | 0x27ba;
    if (in_R10 - *(longlong *)(in_R11 + 0x1b) == *(longlong *)(in_R11 + 0x1b)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
      halt_baddata();
    }
    do {
      uVar10 = ~param_3;
      *(longlong *)(param_1 + 0x11) =
           *(longlong *)(param_1 + 0x11) + (longlong)puVar6 * (longlong)unaff_RSI;
      LOCK();
      param_3 = *(ulonglong *)(param_4 + 0x19);
      *(ulonglong *)(param_4 + 0x19) = uVar10;
      UNLOCK();
      *(undefined8 *)((longlong)register0x00000020 + -8) = unaff_R15;
      puVar8 = (undefined8 *)((longlong)register0x00000020 + -0x10);
      register0x00000020 = (BADSPACEBASE *)((longlong)register0x00000020 + -0x10);
      *puVar8 = unaff_R15;
      param_4 = param_4 | 0x5fba;
    } while( true );
  }
  do {
    uVar10 = (ulonglong)*(uint *)(unaff_RBP + 0x550);
    *(ulonglong *)(unaff_RBP + 0x518) = uVar10;
    *(uint *)(unaff_RBP + 0x514) = *(uint *)(unaff_RBP + 0x550);
    *(ulonglong *)(unaff_RBP + 0x508) = uVar10 - 0x54;
  } while (0x53 < uVar10 && uVar10 - 0x54 != 0);
code_r0x000180450b91:
                    /* WARNING: Could not recover jumptable at 0x000180450ba6. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_180454814 + *(int *)(&UNK_180454814 + *(longlong *)(unaff_RBP + 0x518) * 4)))
            (*(longlong *)(unaff_RBP + 0x518),
             &UNK_180454814 + *(int *)(&UNK_180454814 + *(longlong *)(unaff_RBP + 0x518) * 4));
  return;
}

