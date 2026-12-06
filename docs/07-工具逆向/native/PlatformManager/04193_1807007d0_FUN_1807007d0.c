
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807007d0(undefined8 *param_1,undefined4 *param_2)

{
  char cVar1;
  undefined1 auStack_68 [32];
  char acStack_48 [8];
  undefined1 auStack_40 [16];
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined8 uStack_20;
  undefined8 *puStack_18;
  ulonglong uStack_10;
  
  uStack_20 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  *param_2 = 0;
  puStack_18 = param_1;
  cVar1 = FUN_180701fd0(param_1,acStack_48);
  if (cVar1 == '\0') {
    if (0xf < (ulonglong)param_1[3]) {
      func_0x000180745cac(*param_1);
    }
  }
  else {
    if (acStack_48[0] == '\0') {
      uStack_28 = 0xf;
      uStack_30 = 0;
      auStack_40[0] = 0;
      FUN_180577f30(auStack_40,param_1,0,0xffffffffffffffff);
      FUN_180700930(auStack_40,param_2);
    }
    else {
      func_0x0001807008c0(param_1,param_2);
    }
    if (0xf < (ulonglong)param_1[3]) {
      func_0x000180745cac(*param_1);
    }
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

