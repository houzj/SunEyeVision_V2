
void FUN_1804cce90(longlong param_1,ulonglong param_2,ulonglong param_3)

{
  longlong lVar1;
  code *pcVar2;
  ulonglong uVar3;
  undefined1 uVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong *unaff_RBP;
  ulonglong unaff_RDI;
  ulonglong unaff_R14;
  byte bVar8;
  byte in_CF;
  byte in_AF;
  byte in_TF;
  byte in_IF;
  byte in_NT;
  byte in_AC;
  byte in_VIF;
  byte in_VIP;
  byte in_ID;
  
  uVar5 = func_0x0001805197c3();
  uVar6 = param_1 - 1;
  uVar4 = in((short)param_2);
  unaff_RBP[1] = CONCAT71((int7)((ulonglong)uVar5 >> 8),uVar4);
  *unaff_RBP = param_2;
  uVar7 = *unaff_RBP;
  lVar1 = unaff_RBP[1];
  *unaff_RBP = unaff_RDI;
  uVar3 = *unaff_RBP;
  *unaff_RBP = (ulonglong)(in_NT & 1) * 0x4000 | (ulonglong)SBORROW8(param_1,1) * 0x800 |
               (ulonglong)(in_IF & 1) * 0x200 | (ulonglong)(in_TF & 1) * 0x100 |
               (ulonglong)((longlong)uVar6 < 0) * 0x80 | (ulonglong)(uVar6 == 0) * 0x40 |
               (ulonglong)(in_AF & 1) * 0x10 | (ulonglong)((POPCOUNT(uVar6 & 0xff) & 1U) == 0) * 4 |
               (ulonglong)(in_CF & 1) | (ulonglong)(in_ID & 1) * 0x200000 |
               (ulonglong)(in_VIP & 1) * 0x100000 | (ulonglong)(in_VIF & 1) * 0x80000 |
               (ulonglong)(in_AC & 1) * 0x40000;
  bVar8 = (*unaff_RBP & 1) != 0;
  *unaff_RBP = ~*unaff_RBP;
  *unaff_RBP = ~*unaff_RBP;
  *unaff_RBP = unaff_R14;
  unaff_RBP[-1] = uVar6;
  uVar5 = unaff_RBP[-1];
  unaff_RBP[-1] = uVar3;
  unaff_RBP[-1] = unaff_RBP[-1];
  unaff_RBP[-1] = (ulonglong)&UNK_1804cce87;
  func_0x0001804ccc9b(uVar5,uVar7,~param_3);
  *(int *)(lVar1 + -0x34) = (*(int *)(lVar1 + -0x34) - (int)uVar7) - (uint)bVar8;
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

