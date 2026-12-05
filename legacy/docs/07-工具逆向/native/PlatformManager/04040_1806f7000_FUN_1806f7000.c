
undefined8 FUN_1806f7000(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lStackX_8;
  undefined8 uVar2;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined4 uStack_38;
  undefined2 uStack_34;
  undefined8 uStack_30;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  undefined8 uStack_10;
  
  uVar2 = 0xfffffffffffffffe;
  uStack_58 = 0;
  uStack_50 = 0;
  uStack_40 = 0;
  uStack_38 = 0;
  uStack_34 = 0;
  uStack_30 = 0x7fffffff;
  uStack_28 = 0x4000000;
  uStack_24 = 0x2000000;
  uStack_20 = uRam0000000180852068;
  uStack_1c = uRam0000000180852068;
  uStack_18 = 0;
  uStack_10 = 0;
  uStack_48 = param_2;
  FUN_1806f8580(&uStack_58);
  if (*param_1 != 0) {
    FUN_1806f69a0(param_1);
  }
  lStackX_8 = 0;
  cVar1 = FUN_1806f4430(&uStack_58,&lStackX_8,param_3,param_4,uVar2);
  if ((cVar1 == '\0') || ((char)uStack_34 == '\0')) {
    if (lStackX_8 != 0) {
      FUN_1806f69a0(&lStackX_8);
    }
  }
  else {
    FUN_1806f6e50(param_1,&lStackX_8);
    if (lStackX_8 != 0) {
      FUN_1806f69a0(&lStackX_8);
    }
    if ((char)uStack_34 != '\0') {
      uVar2 = 1;
      goto code_r0x0001806f70cc;
    }
  }
  uVar2 = 0;
code_r0x0001806f70cc:
  FUN_1806f7480(&uStack_58);
  return uVar2;
}

