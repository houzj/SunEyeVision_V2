
void FUN_1800b7170(undefined8 param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((DAT_1802b22c0 & 1) == 0) {
    DAT_1802b22c0 = DAT_1802b22c0 | 1;
    FUN_18003fe10();
    atexit(thunk_FUN_180040190);
  }
  if (DAT_1802b22f2 == '\0') {
    FUN_1800b6840(param_1,param_2,param_3,param_4,uVar1);
  }
  return;
}

