
/* WARNING: Control flow encountered bad instruction data */
/* WARNING: Possible PIC construction at 0x000180042e5f: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x000180042e64) */

void FUN_180042e50(char param_1,ulonglong param_2)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined8 uVar5;
  char *pcVar6;
  ulonglong unaff_RSI;
  
  uVar5 = func_0x0001800728f9();
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_2;
  auVar2._8_8_ = param_2;
  auVar2._0_8_ = uVar5;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = SUB168(auVar2 / auVar1,0);
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  pcVar6 = SUB168(auVar3 * auVar4,0);
  *pcVar6 = *pcVar6 + SUB161(auVar3 * auVar4,0);
  pcVar6[-0x77] = pcVar6[-0x77] + param_1 + -2;
                    /* WARNING: Bad instruction - Truncating control flow here */
  halt_baddata();
}

