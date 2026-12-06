
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180652e70(longlong *param_1,undefined8 *param_2,undefined4 param_3)

{
  undefined1 auStack_48 [32];
  undefined4 auStack_28 [2];
  undefined8 uStack_20;
  undefined8 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uStack_20 = 0;
  uStack_18 = 0;
  _snprintf(&uStack_20,0xf,&UNK_1807c90b0,param_3);
  auStack_28[0] = 0;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_28,&uStack_20);
  auStack_28[0] = 1;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_28,*param_2);
  auStack_28[0] = 2;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_28,param_2[1]);
  auStack_28[0] = 3;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_28,param_2[2]);
  auStack_28[0] = 4;
  (**(code **)(*param_1 + 0x70))(param_1,auStack_28,param_2[3]);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}

