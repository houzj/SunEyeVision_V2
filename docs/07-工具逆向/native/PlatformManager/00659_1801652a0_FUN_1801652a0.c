
/* WARNING: Control flow encountered bad instruction data */

void FUN_1801652a0(undefined8 param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  char cVar5;
  undefined8 uVar6;
  int *piVar7;
  ulonglong unaff_RSI;
  
  uVar6 = func_0x000180175bc4();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar6;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar2 / auVar1,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  auVar3 = auVar3 * auVar4;
  piVar7 = auVar3._0_8_;
  cVar5 = auVar3[0];
  *(char *)piVar7 = (char)*piVar7 + cVar5;
  *(char *)piVar7 = (char)*piVar7 + cVar5;
  *piVar7 = *piVar7 + auVar3._0_4_;
  *(char *)piVar7 = (char)*piVar7 + cVar5;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

