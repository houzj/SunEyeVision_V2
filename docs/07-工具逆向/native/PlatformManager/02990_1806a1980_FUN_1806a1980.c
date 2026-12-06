
/* WARNING: Control flow encountered bad instruction data */

void FUN_1806a1980(undefined8 param_1)

{
  undefined8 uVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined8 unaff_RBX;
  ulonglong uVar6;
  undefined8 unaff_RBP;
  undefined8 uVar7;
  uint *unaff_RSI;
  uint *unaff_RDI;
  byte in_AF;
  byte in_TF;
  byte in_IF;
  byte in_NT;
  byte in_AC;
  byte in_VIF;
  byte in_VIP;
  byte in_ID;
  
  func_0x00018099e608();
  func_0x0001809b0e20();
  uVar5 = func_0x0001809b2140();
  uVar3 = *unaff_RDI;
  uVar2 = *unaff_RSI;
  uVar4 = uVar2 - uVar3;
  uVar6 = uVar5 & 0xffffffff;
  if (-1 < (int)uVar4) {
                    /* WARNING: Bad instruction - Truncating control flow here */
    halt_baddata();
  }
  *(undefined8 *)(uVar6 - 8) = param_1;
  *(ulonglong *)(uVar6 - 8) =
       (ulonglong)(in_NT & 1) * 0x4000 | (ulonglong)SBORROW4(uVar2,uVar3) * 0x800 |
       (ulonglong)(in_IF & 1) * 0x200 | (ulonglong)(in_TF & 1) * 0x100 | 0x80 |
       (ulonglong)(uVar4 == 0) * 0x40 | (ulonglong)(in_AF & 1) * 0x10 |
       (ulonglong)((POPCOUNT(uVar4 & 0xff) & 1U) == 0) * 4 | (ulonglong)(uVar2 < uVar3) |
       (ulonglong)(in_ID & 1) * 0x200000 | (ulonglong)(in_VIP & 1) * 0x100000 |
       (ulonglong)(in_VIF & 1) * 0x80000 | (ulonglong)(in_AC & 1) * 0x40000;
  *(undefined8 *)(uVar6 - 0x10) = unaff_RBP;
  uVar7 = *(undefined8 *)(uVar6 - 0x10);
  *(undefined **)(uVar6 - 0x10) = &UNK_18099de5c;
  *(uint **)(uVar6 - 0x18) = unaff_RDI + 1;
  *(longlong *)(uVar6 - 0x10) = *(longlong *)(uVar6 - 0x10) + 0xa8df;
  LOCK();
  uVar1 = *(undefined8 *)(uVar6 - 0x10);
  *(ulonglong *)(uVar6 - 0x10) = (ulonglong)(uint)((int)uVar5 >> 0x1f);
  UNLOCK();
  *(undefined8 *)(uVar6 - 0x18) = uVar7;
  LOCK();
  uVar7 = *(undefined8 *)(uVar6 - 8);
  *(undefined8 *)(uVar6 - 8) = uVar1;
  UNLOCK();
  *(undefined8 *)(uVar6 - 0x18) = uVar7;
  LOCK();
  uVar1 = *(undefined8 *)(uVar6 - 0x10);
  *(longlong *)(uVar6 - 0x10) = *(longlong *)(uVar6 - 0x10) + 3;
  UNLOCK();
  *(undefined8 *)(uVar6 - 0x10) = uVar1;
  LOCK();
  uVar1 = *(undefined8 *)(uVar6 - 0x10);
  *(undefined8 *)(uVar6 - 0x10) = *(undefined8 *)(uVar6 - 0x18);
  UNLOCK();
  *(undefined8 *)(uVar6 - 0x10) = unaff_RBX;
  *(undefined **)(uVar6 - 0x10) = &UNK_1809a62ed;
  func_0x0001809d7118(uVar5,uVar1);
  uVar1 = uRam00000001809efb70;
  *(undefined **)(uVar6 - 0x10) = &UNK_1809a62f9;
  func_0x0001809dc668(uVar1);
  return;
}

