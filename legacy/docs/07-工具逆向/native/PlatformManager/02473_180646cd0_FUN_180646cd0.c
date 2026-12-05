
undefined8 *
FUN_180646cd0(undefined8 *param_1,undefined8 param_2,undefined4 *param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auStack_60 [16];
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined1 auStack_40 [16];
  undefined8 uStack_30;
  undefined8 uStack_28;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  lVar1 = __2_YAPEAX_K_Z(0x90);
  if (lVar1 != 0) {
    uStack_48 = 0xf;
    uStack_50 = 0;
    auStack_60[0] = 0;
    FUN_180577f30(auStack_60,param_4,0,0xffffffffffffffff,uVar3,uVar4,auStack_60);
    uStack_28 = 0xf;
    uStack_30 = 0;
    auStack_40[0] = 0;
    FUN_180577f30(auStack_40,param_2,0,0xffffffffffffffff);
    uVar2 = FUN_18063f0a0(lVar1,auStack_40,*param_3,auStack_60);
  }
  *param_1 = uVar2;
  return param_1;
}

