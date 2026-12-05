
undefined8 * FUN_180649c30(undefined8 *param_1,undefined8 param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auStack_58 [16];
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined1 auStack_38 [16];
  undefined8 uStack_28;
  undefined8 uStack_20;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  lVar1 = __2_YAPEAX_K_Z(0x90);
  if (lVar1 != 0) {
    uStack_40 = 0xf;
    uStack_48 = 0;
    auStack_58[0] = 0;
    FUN_180577de0(auStack_58,&UNK_1807c913c,-(UNK_1807c913c != '\0') & 2);
    uStack_20 = 0xf;
    uStack_28 = 0;
    auStack_38[0] = 0;
    FUN_180577f30(auStack_38,param_2,0,0xffffffffffffffff,uVar3,uVar4);
    uVar2 = FUN_18063f0a0(lVar1,auStack_38,0,auStack_58);
  }
  *param_1 = uVar2;
  return param_1;
}

