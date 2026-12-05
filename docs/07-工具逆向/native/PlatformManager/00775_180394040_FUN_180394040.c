
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x000180393fa9) */
/* WARNING: Removing unreachable block (ram,0x0001803932d2) */
/* WARNING: Removing unreachable block (ram,0x0001803933f6) */
/* WARNING: Removing unreachable block (ram,0x0001803930eb) */
/* WARNING: Removing unreachable block (ram,0x00018039313c) */
/* WARNING: Removing unreachable block (ram,0x000180393415) */
/* WARNING: Removing unreachable block (ram,0x0001803938ea) */
/* WARNING: Removing unreachable block (ram,0x0001803938c9) */
/* WARNING: Removing unreachable block (ram,0x0001803938e5) */
/* WARNING: Removing unreachable block (ram,0x000180393827) */
/* WARNING: Removing unreachable block (ram,0x0001803935ea) */
/* WARNING: Removing unreachable block (ram,0x000180393b3a) */
/* WARNING: Removing unreachable block (ram,0x00018039368e) */
/* WARNING: Removing unreachable block (ram,0x000180393510) */
/* WARNING: Removing unreachable block (ram,0x0001803936fd) */
/* WARNING: Removing unreachable block (ram,0x00018039315e) */
/* WARNING: Removing unreachable block (ram,0x000180393d8d) */
/* WARNING: Removing unreachable block (ram,0x000180393498) */
/* WARNING: Removing unreachable block (ram,0x000180393b79) */
/* WARNING: Removing unreachable block (ram,0x0001803935b6) */
/* WARNING: Removing unreachable block (ram,0x0001803935d3) */
/* WARNING: Removing unreachable block (ram,0x00018039395a) */
/* WARNING: Removing unreachable block (ram,0x000180393898) */
/* WARNING: Removing unreachable block (ram,0x00018039398e) */
/* WARNING: Removing unreachable block (ram,0x000180393cd1) */
/* WARNING: Removing unreachable block (ram,0x00018039322e) */
/* WARNING: Removing unreachable block (ram,0x000180393993) */
/* WARNING: Removing unreachable block (ram,0x000180393e0a) */
/* WARNING: Removing unreachable block (ram,0x000180393583) */
/* WARNING: Removing unreachable block (ram,0x000180393035) */
/* WARNING: Removing unreachable block (ram,0x000180393146) */
/* WARNING: Removing unreachable block (ram,0x0001803930e6) */
/* WARNING: Removing unreachable block (ram,0x000180393a8f) */
/* WARNING: Removing unreachable block (ram,0x000180393676) */
/* WARNING: Removing unreachable block (ram,0x000180393ad5) */
/* WARNING: Removing unreachable block (ram,0x000180393cf2) */
/* WARNING: Removing unreachable block (ram,0x00018039407f) */
/* WARNING: Removing unreachable block (ram,0x000180394029) */
/* WARNING: Removing unreachable block (ram,0x000180394165) */
/* WARNING: Removing unreachable block (ram,0x00018039417f) */
/* WARNING: Removing unreachable block (ram,0x000180394154) */

void FUN_180394040(longlong param_1,longlong param_2,ulonglong param_3)

{
  longlong *plVar1;
  uint uVar2;
  longlong lVar3;
  ulonglong uVar4;
  undefined4 unaff_EBP;
  undefined4 unaff_0000002c;
  
  lVar3 = func_0x0001803b51e6();
  plVar1 = (longlong *)(param_1 + 0x11);
  *plVar1 = *plVar1 + lVar3;
  if (*plVar1 != 0) {
    *(ulonglong *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x1e8) =
         ((param_3 ^ param_2 + -0x537f + param_1 ^ 0xffffffffffffffffU) & param_3) + 0x33cd;
    do {
      uVar2 = *(uint *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x130);
      uVar4 = (ulonglong)uVar2;
      *(ulonglong *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x110) = uVar4;
      *(uint *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x10c) = uVar2;
      *(ulonglong *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x100) = uVar4 - 0x1d;
    } while (0x1c < uVar4 && uVar4 - 0x1d != 0);
    lVar3 = *(longlong *)(CONCAT44(unaff_0000002c,unaff_EBP) + 0x110);
                    /* WARNING: Could not recover jumptable at 0x000180392f6c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_180393fc4 + *(int *)(&UNK_180393fc4 + lVar3 * 4)))
              (lVar3,&UNK_180393fc4 + *(int *)(&UNK_180393fc4 + lVar3 * 4));
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

