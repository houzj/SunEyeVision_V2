
undefined8 FUN_1800ec8f0(longlong param_1,longlong param_2,uint param_3)

{
  undefined8 uVar1;
  ulonglong uVar2;
  undefined1 local_30 [24];
  
  uVar2 = (ulonglong)param_3;
  if ((int)param_3 < 1) {
    uVar1 = 0xe0000001;
  }
  else {
    FUN_1801e5810(param_1 + 0x18);
    FUN_180070280(param_1 + 8);
    *(undefined1 *)(param_1 + 2) = 1;
    if (0 < (int)param_3) {
      do {
        FUN_180071bb0(param_1 + 8,local_30,0,param_2,DAT_1802b2205);
        param_2 = param_2 + 8;
        uVar2 = uVar2 - 1;
      } while (uVar2 != 0);
    }
    FUN_1801e5770(param_1 + 0x18);
    uVar1 = 0;
  }
  return uVar1;
}

