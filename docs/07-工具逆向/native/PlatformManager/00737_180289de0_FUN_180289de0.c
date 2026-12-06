
/* WARNING: Instruction at (ram,0x000180289de2) overlaps instruction at (ram,0x000180289de0)
    */

void FUN_180289de0(undefined8 param_1,undefined8 param_2)

{
  char *pcVar1;
  ulonglong uVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined8 uVar7;
  longlong lVar8;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  longlong unaff_RBP;
  ulonglong unaff_RSI;
  
  do {
    uVar7 = func_0x000180352223(param_1,param_2);
    *(BADSPACEBASE **)(unaff_RBP + 0x15) = register0x00000020;
    uVar2 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
    auVar3._8_8_ = 0;
    auVar3._0_8_ = uVar2;
    auVar4._8_8_ = uVar2;
    auVar4._0_8_ = uVar7;
    auVar5._8_8_ = 0;
    auVar5._0_8_ = SUB168(auVar4 / auVar3,0);
    auVar6._8_8_ = 0;
    auVar6._0_8_ = unaff_RSI;
    param_2 = SUB168(auVar5 * auVar6,8);
    lVar8 = SUB168(auVar5 * auVar6,0);
    lRam0000000000002fc3 = lRam0000000000002fc3 + lVar8;
    param_1 = 0x2fb1;
    pcVar1 = (char *)(lVar8 + -9);
    *pcVar1 = *pcVar1 + -0x4f;
  } while( true );
}

