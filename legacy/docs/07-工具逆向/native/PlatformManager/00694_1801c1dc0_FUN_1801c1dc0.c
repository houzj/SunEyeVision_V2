
void FUN_1801c1dc0(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  undefined1 auVar3 [16];
  ulonglong uVar4;
  ulonglong unaff_RSI;
  undefined8 unaff_R15;
  
  uVar4 = func_0x00018020ba10();
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar4;
  auVar3._8_8_ = 0;
  auVar3._0_8_ = unaff_RSI;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = SUB168(auVar2 * auVar3,8);
  func_0x0001801c1d83(param_1,SUB168((auVar2 * auVar3) % auVar1,0),~param_3,unaff_R15);
  do {
                    /* WARNING: Do nothing block with infinite loop */
  } while( true );
}

