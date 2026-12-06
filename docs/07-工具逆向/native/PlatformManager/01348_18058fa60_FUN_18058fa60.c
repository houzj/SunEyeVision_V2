
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058fa60(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_98 [32];
  int iStack_78;
  undefined4 uStack_70;
  undefined4 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_58;
  undefined8 uStack_48;
  undefined4 uStack_40;
  undefined8 uStack_3c;
  undefined8 uStack_34;
  undefined8 uStack_2c;
  undefined8 uStack_24;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (param_1 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      iStack_78 = 0x7d3;
      FUN_18057a4b0(uVar2,4,&UNK_1807cae80,&UNK_1807cae70);
    }
  }
  else {
    uStack_48 = _time64(0);
    uStack_40 = 0;
    uStack_3c = 0;
    uStack_34 = 0;
    uStack_2c = 0;
    uStack_24 = 0;
    _localtime64_s(&uStack_40,&uStack_48);
    uStack_58 = uStack_40;
    iStack_78 = uStack_34._4_4_ + 1;
    uStack_60 = (undefined4)uStack_3c;
    uStack_68 = uStack_3c._4_4_;
    uStack_70 = (undefined4)uStack_34;
    _snprintf(param_1,0x1f,&UNK_1807cae98,(int)uStack_2c + 0x76c);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

