
/* WARNING: Control flow encountered bad instruction data */

void FUN_180296700(undefined8 param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  uint uVar4;
  ulonglong unaff_RBP;
  longlong unaff_RSI;
  longlong unaff_R14;
  undefined1 auStack_20 [8];
  
  uVar4 = func_0x00018035c033();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff8;
  LOCK();
  puVar1 = (undefined8 *)((param_4 | 0x2dba) + 0x19);
  uVar2 = *puVar1;
  *puVar1 = param_3;
  UNLOCK();
  *(undefined1 **)((unaff_RBP & 0x7936) + 0x15) = &stack0xfffffffffffffff0;
  LOCK();
  puVar1 = (undefined8 *)((param_4 | 0x2dba) + 0x19);
  uVar3 = *puVar1;
  *puVar1 = uVar2;
  UNLOCK();
  LOCK();
  *(undefined8 *)(unaff_R14 + 0x19) = uVar3;
  UNLOCK();
  lRam0000000000006a63 = lRam0000000000006a63 + (ulonglong)~uVar4 * unaff_RSI * unaff_RSI;
  *(undefined1 **)((unaff_RBP & 0x5016) + 0x15) = auStack_20;
  if ((unaff_RBP & 0x5016) != 0) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

