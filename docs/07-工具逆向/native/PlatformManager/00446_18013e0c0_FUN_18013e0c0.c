
/* WARNING: Instruction at (ram,0x00018013e15c) overlaps instruction at (ram,0x00018013e159)
    */
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x00018013e15f: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018013e164) */
/* WARNING: Removing unreachable block (ram,0x00018013e1c8) */
/* WARNING: Removing unreachable block (ram,0x00018013e1e4) */
/* WARNING: Removing unreachable block (ram,0x00018013e226) */
/* WARNING: Removing unreachable block (ram,0x00018013e22b) */
/* WARNING: Removing unreachable block (ram,0x00018013e20f) */
/* WARNING: Removing unreachable block (ram,0x00018013e154) */
/* WARNING: Removing unreachable block (ram,0x00018013e15c) */

void FUN_18013e0c0(undefined8 param_1,undefined8 param_2,ulonglong param_3,ulonglong param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined8 unaff_R12;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined1 auStackX_10 [24];
  
  lVar2 = func_0x000180145c02();
  uVar1 = *(ulonglong *)(unaff_R15 + 0x1f);
  puVar4 = auStackX_10;
  do {
    param_4 = param_4 | 0x1c7a;
    *(ulonglong *)(puVar4 + -8) = unaff_R14 ^ uVar1;
    lVar3 = 0x60f2;
    LOCK();
    uVar7 = *(ulonglong *)(param_4 + 0x19);
    *(ulonglong *)(param_4 + 0x19) = param_3;
    UNLOCK();
    puVar5 = puVar4 + -8;
    while( true ) {
      *(longlong *)(puVar5 + -8) = lVar2;
      LOCK();
      uVar6 = *(ulonglong *)(param_4 + 0x19);
      *(ulonglong *)(param_4 + 0x19) = uVar7;
      UNLOCK();
      *(longlong *)(lVar3 + 0x11) = *(longlong *)(lVar3 + 0x11) + lVar2;
      *(longlong *)(puVar5 + -0x10) = lVar2;
      param_4 = param_4 | 0x6ffa;
                    /* WARNING: Call to offcut address within same function */
      *(undefined **)(puVar5 + -0x18) = &UNK_18013e142;
      lVar2 = func_0x00018013e102();
      *(undefined8 *)(puVar5 + -0x18) = unaff_R12;
      uVar7 = ~uVar6;
      if (lVar3 != 1) break;
      lVar3 = 0;
      puVar5 = puVar5 + -0x18;
    }
    puVar4 = puVar5 + -0x18;
    *(undefined **)(puVar5 + -0x18) = &UNK_18013e164;
    param_3 = uVar7;
  } while( true );
}

