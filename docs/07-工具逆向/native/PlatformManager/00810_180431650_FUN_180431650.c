
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Instruction at (ram,0x000180431830) overlaps instruction at (ram,0x00018043182f)
    */
/* WARNING: Removing unreachable block (ram,0x000180431704) */
/* WARNING: Removing unreachable block (ram,0x0001804315fd) */
/* WARNING: Removing unreachable block (ram,0x000180431720) */
/* WARNING: Removing unreachable block (ram,0x000180431869) */
/* WARNING: Removing unreachable block (ram,0x000180431765) */
/* WARNING: Removing unreachable block (ram,0x0001804318cf) */
/* WARNING: Removing unreachable block (ram,0x000180435821) */
/* WARNING: Removing unreachable block (ram,0x0001804318da) */
/* WARNING: Removing unreachable block (ram,0x00018043247c) */
/* WARNING: Removing unreachable block (ram,0x00018043233d) */
/* WARNING: Removing unreachable block (ram,0x0001804346ed) */
/* WARNING: Removing unreachable block (ram,0x00018043554f) */
/* WARNING: Removing unreachable block (ram,0x0001804323c2) */
/* WARNING: Removing unreachable block (ram,0x000180433d9a) */
/* WARNING: Removing unreachable block (ram,0x000180434713) */
/* WARNING: Removing unreachable block (ram,0x000180434447) */
/* WARNING: Removing unreachable block (ram,0x00018043235c) */
/* WARNING: Removing unreachable block (ram,0x000180435cf8) */
/* WARNING: Removing unreachable block (ram,0x000180433e4d) */
/* WARNING: Removing unreachable block (ram,0x000180433b38) */
/* WARNING: Removing unreachable block (ram,0x00018043225d) */
/* WARNING: Removing unreachable block (ram,0x000180435621) */
/* WARNING: Removing unreachable block (ram,0x000180431b8c) */
/* WARNING: Removing unreachable block (ram,0x000180435e4f) */
/* WARNING: Removing unreachable block (ram,0x000180435b48) */
/* WARNING: Removing unreachable block (ram,0x000180435b64) */
/* WARNING: Removing unreachable block (ram,0x000180431ed3) */
/* WARNING: Removing unreachable block (ram,0x000180431ee4) */
/* WARNING: Removing unreachable block (ram,0x000180432361) */
/* WARNING: Removing unreachable block (ram,0x0001804341c5) */
/* WARNING: Removing unreachable block (ram,0x00018043197b) */
/* WARNING: Removing unreachable block (ram,0x000180434f0a) */
/* WARNING: Removing unreachable block (ram,0x00018043199a) */
/* WARNING: Removing unreachable block (ram,0x000180435f4b) */
/* WARNING: Removing unreachable block (ram,0x000180433c49) */
/* WARNING: Removing unreachable block (ram,0x000180431a7c) */
/* WARNING: Removing unreachable block (ram,0x000180433c4e) */
/* WARNING: Removing unreachable block (ram,0x000180435a8c) */
/* WARNING: Removing unreachable block (ram,0x00018043547b) */
/* WARNING: Removing unreachable block (ram,0x000180435ab5) */
/* WARNING: Removing unreachable block (ram,0x000180433c6d) */
/* WARNING: Removing unreachable block (ram,0x00018043427d) */
/* WARNING: Removing unreachable block (ram,0x000180433a11) */
/* WARNING: Removing unreachable block (ram,0x000180433a76) */
/* WARNING: Removing unreachable block (ram,0x000180435432) */
/* WARNING: Removing unreachable block (ram,0x000180433fba) */
/* WARNING: Removing unreachable block (ram,0x000180435f63) */
/* WARNING: Removing unreachable block (ram,0x000180433ffd) */
/* WARNING: Removing unreachable block (ram,0x00018043278c) */
/* WARNING: Removing unreachable block (ram,0x0001804324d9) */
/* WARNING: Removing unreachable block (ram,0x000180433dca) */
/* WARNING: Removing unreachable block (ram,0x000180434554) */
/* WARNING: Removing unreachable block (ram,0x000180433e06) */
/* WARNING: Removing unreachable block (ram,0x000180434ba6) */
/* WARNING: Removing unreachable block (ram,0x000180436083) */
/* WARNING: Removing unreachable block (ram,0x0001804343a1) */
/* WARNING: Removing unreachable block (ram,0x000180432560) */
/* WARNING: Removing unreachable block (ram,0x000180435d59) */
/* WARNING: Removing unreachable block (ram,0x00018043221f) */
/* WARNING: Removing unreachable block (ram,0x000180432854) */
/* WARNING: Removing unreachable block (ram,0x0001804318df) */
/* WARNING: Removing unreachable block (ram,0x0001804328a5) */
/* WARNING: Removing unreachable block (ram,0x0001804340b3) */
/* WARNING: Removing unreachable block (ram,0x000180431b50) */
/* WARNING: Removing unreachable block (ram,0x000180432565) */
/* WARNING: Removing unreachable block (ram,0x000180433d95) */
/* WARNING: Removing unreachable block (ram,0x000180432230) */
/* WARNING: Removing unreachable block (ram,0x000180431cdb) */
/* WARNING: Removing unreachable block (ram,0x000180434bb7) */
/* WARNING: Removing unreachable block (ram,0x000180434812) */
/* WARNING: Removing unreachable block (ram,0x000180431bcf) */
/* WARNING: Removing unreachable block (ram,0x00018043184f) */
/* WARNING: Removing unreachable block (ram,0x00018043187a) */
/* WARNING: Removing unreachable block (ram,0x000180431891) */
/* WARNING: Removing unreachable block (ram,0x00018043176b) */
/* WARNING: Removing unreachable block (ram,0x0001804317a8) */

void FUN_180431650(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  undefined8 uVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 unaff_BL;
  undefined1 unaff_BH;
  undefined6 unaff_0000001a;
  ulonglong unaff_RBP;
  undefined4 *unaff_RSI;
  undefined4 *unaff_RDI;
  longlong unaff_R15;
  bool bVar6;
  ulonglong unaff_retaddr;
  undefined *apuStackX_10 [3];
  
  lVar5 = func_0x0001804a5345();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar5;
  lRam0000000000002423 = lRam0000000000002423 + lVar5 * (longlong)unaff_RSI;
  LOCK();
  uVar2 = *(undefined8 *)(unaff_R15 + 0x19);
  *(undefined8 *)(unaff_R15 + 0x19) = param_3;
  UNLOCK();
  *(undefined1 **)((unaff_RBP & 0x4136) + 0x15) = &stack0xfffffffffffffff8;
  if (unaff_RSI != *(undefined4 **)((longlong)unaff_RDI + 0x17)) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  lVar4 = *(longlong *)(CONCAT62(unaff_0000001a,CONCAT11(unaff_BH,unaff_BL)) + 0x13);
  LOCK();
  *(undefined8 *)(unaff_R15 + 0x19) = uVar2;
  UNLOCK();
  piVar1 = (int *)(lVar4 + 0x4d000075);
  iVar3 = *piVar1;
  *piVar1 = *piVar1 << 5;
  *unaff_RDI = *unaff_RSI;
  apuStackX_10[0] =
       (undefined *)
       (ulonglong)(((int)(lVar5 * (longlong)unaff_RSI) + -0x49000000) - (uint)(iVar3 << 4 < 0));
  *(undefined1 **)((unaff_RBP & 0x4136) + 0x15) = &stack0xfffffffffffffff8;
  lVar5 = 0x75b2;
  func_0x000180431970(0x75b2);
  *(undefined1 **)((unaff_RBP & 0x4116) + 0x15) = &stack0x00000008;
                    /* WARNING: Call to offcut address within same function */
  func_0x0001804316e8();
  bVar6 = (unaff_retaddr | 0x4f7a) == 0;
                    /* WARNING: Call to offcut address within same function */
  func_0x000180431984();
  if (!bVar6) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
                    /* WARNING: Call to offcut address within same function */
  apuStackX_10[0] = &UNK_180431834;
  func_0x000180431754(lVar5 + -1);
  *(undefined ***)((unaff_RBP & 0x4116) + 0x15) = apuStackX_10;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

