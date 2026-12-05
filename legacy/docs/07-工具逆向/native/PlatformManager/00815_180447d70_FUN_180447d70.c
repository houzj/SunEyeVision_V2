
/* WARNING: Instruction at (ram,0x000180447e79) overlaps instruction at (ram,0x000180447e77)
    */
/* WARNING: Removing unreachable block (ram,0x000180447e79) */

void FUN_180447d70(undefined8 param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  char *pcVar1;
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  ulonglong uVar6;
  char *pcVar7;
  char cVar8;
  undefined7 uVar9;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  ulonglong unaff_RSI;
  
  uVar9 = (undefined7)((ulonglong)param_1 >> 8);
  cVar8 = (char)param_1;
  uVar6 = func_0x0001804bc5c2();
  auVar4._8_8_ = 0;
  auVar4._0_8_ = uVar6;
  auVar5._8_8_ = 0;
  auVar5._0_8_ = unaff_RSI;
  pcVar7 = SUB168(auVar4 * auVar5,0);
  if ((param_4 | 0x191a) != 0) {
                    /* WARNING: Could not recover jumptable at 0x000180447d4b. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    (*(code *)CONCAT71(unaff_00000019,unaff_BL))();
    return;
  }
  uVar6 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
  do {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = uVar6;
    auVar3._8_8_ = uVar6;
    auVar3._0_8_ = pcVar7;
    pcVar7 = SUB168(auVar3 / auVar2,0);
    uVar6 = SUB168(auVar3 % auVar2,0);
    *pcVar7 = *pcVar7 + SUB161(auVar3 / auVar2,0);
    pcVar1 = (char *)(CONCAT71(uVar9,cVar8) + 0x5b);
    *pcVar1 = *pcVar1 + cVar8;
  } while( true );
}

