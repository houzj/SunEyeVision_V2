
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Removing unreachable block (ram,0x00018010293d) */
/* WARNING: Heritage AFTER dead removal. Example location: r0x00000020 : 0x000180102969 */
/* WARNING: Restarted to delay deadcode elimination for space: ram */

void FUN_1801028f0(undefined4 *param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined8 uVar3;
  ulonglong unaff_RBP;
  
  uVar3 = func_0x00018011e664();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar3;
  if ((unaff_RBP & 0x39d6) == 0) {
    uRam0000000000000020 = SUB164(auVar2 % auVar1,0) + 0xc1286fd2;
    *param_1 = uRamfffffffffffffffc;
    do {
      uRam0000000000000010 = (ulonglong)uRam0000000000000020;
      uRam000000000000000c = uRam0000000000000020;
      lRam0000000000000000 = uRam0000000000000010 - 8;
    } while (7 < uRam0000000000000010 && uRam0000000000000010 - 8 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018010299a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)(&UNK_180102e50 + *(int *)(&UNK_180102e50 + uRam0000000000000010 * 4)))
              (uRam0000000000000010,
               &UNK_180102e50 + *(int *)(&UNK_180102e50 + uRam0000000000000010 * 4));
    return;
  }
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

