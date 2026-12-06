
/* WARNING: Control flow encountered bad instruction data */

void FUN_18050e310(longlong param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 *puVar3;
  ulonglong *puVar4;
  ulonglong unaff_RBP;
  longlong unaff_RDI;
  ulonglong uVar5;
  longlong lVar6;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  ulonglong unaff_R14;
  ulonglong uVar7;
  longlong unaff_R15;
  
  func_0x000180568016();
  uVar7 = unaff_R14 ^ *(ulonglong *)(unaff_R15 + 0x1f) ^ *(ulonglong *)(unaff_R15 + 0x1f);
  puVar3 = &stack0xfffffffffffffff8;
  param_1 = param_1 + -1;
  while( true ) {
    LOCK();
    uVar5 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = param_3;
    UNLOCK();
    *(undefined8 *)(puVar3 + -8) = unaff_R12;
    *(undefined **)(puVar3 + -0x10) = &UNK_18050e349;
    uVar1 = func_0x00018050e4a9(param_1);
    *(undefined8 *)(puVar3 + -0x10) = unaff_R13;
    uVar7 = uVar7 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    *(undefined8 *)(puVar3 + -0x10) = uVar1;
    unaff_RBP = unaff_RBP & 0x5656;
    lVar6 = *(longlong *)(puVar3 + -0x10);
    *(undefined **)(puVar3 + -0x10) = &UNK_18050e36d;
    lVar2 = func_0x00018050e2ad();
    *(undefined1 **)(unaff_RBP + 0x15) = puVar3 + -8;
    LOCK();
    param_3 = *(ulonglong *)(lVar6 + 0x19);
    *(ulonglong *)(lVar6 + 0x19) = ~uVar5;
    UNLOCK();
    param_1 = 0xc72;
    param_4 = *(longlong *)(puVar3 + -8);
    *(longlong *)(puVar3 + -8) = unaff_R15;
    lRam0000000000000c83 = lRam0000000000000c83 + lVar2;
    *(undefined8 *)(puVar3 + -0x10) = unaff_R12;
    if (unaff_RDI != 0) break;
    puVar4 = (ulonglong *)(puVar3 + -0x18);
    puVar3 = puVar3 + -0x18;
    *puVar4 = uVar7;
    unaff_RDI = 0;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

