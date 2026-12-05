
longlong FUN_1801034f0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  
  lVar1 = FUN_180102040(param_1 + 0x18,param_2,&DAT_18022fb94,2,param_4);
  if (lVar1 == 0) {
    FUN_180104930(*(undefined8 *)(param_1 + 8),0xb,*(undefined4 *)(param_1 + 0x30),0);
  }
  return lVar1;
}

